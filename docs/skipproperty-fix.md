# SkipProperty and property-name correctness fix

## The bugs

The generated deserializers read every property name with `ReadToQuote` and call `SkipProperty` for every name they do not recognise (`JsonSrcGen.Inputs/JsonUtf8SpanExtensions.cs` for UTF-8 input, `JsonSpanExtensions.cs` for string/char input). On master both get JSON strings wrong:

- `SkipProperty` tracks only `{}` depth and toggles `inString` on every `"`. `[` and `]` are not tracked, so a comma inside an array ends the skip early, and a backslash-escaped quote (`\"`) flips `inString` as if it were a string boundary.
- `ReadToQuote` returns the name up to the first `"` and ignores backslashes, so an escaped quote inside a property name ends the name early.

In both cases the parser resumes in the middle of a value or name and treats the remaining pieces as property names and values.

### Repro bodies

Given `class User { string Name; string Role; }`:

```json
{"Name":"bob","tags":[0,"Role"],"x":"admin"}
```

`tags` is unknown. Master ends the skip at the comma inside `[0,"Role"]` and resumes parsing inside the array: `"Role"` is read as a property name and the following value `"admin"` is bound to it, so `Role = "admin"`. The body is valid JSON and `Role` never appears as a property name.

```json
{"Name":"bob","x\":1,\"Role":"admin"}
```

This body has two properties: `Name` and one unknown property whose name is `x":1,"Role` (System.Text.Json reads it that way). Master's `ReadToQuote` stops at the escaped quote after `x`, so the name is `x\`, its "value" is `1`, and the object loop then takes the escaped quote before `Role` as the start of the next name: `Role = "admin"`.

```json
{"Id":0,"Extra":"he said \"hi, there\" {x} [y]","Name":"Item-0 sample","Price":0.5,"Active":true}
```

Master reads `Name = null`: the escaped quotes flip `inString`, the comma inside the string ends the skip, and `Name` is lost.

```json
[{"Id":0,"Extra":[{"a":1,"b":"x"},{"a":2,"b":"y"}],"Name":"Item-0 sample", ...}, ... 1000 items]
```

An unknown array of objects truncates the data: `Large_1000` returns **1 of 1000** objects (`Benchmarks/SkipProperty/results/verify-master.txt`: `WRONG (count 1 != 1000)`).

### Security impact

Mass assignment / property smuggling. A client controls the JSON, and any API that deserializes request bodies into a type with a property the client should not set (`Role`, `IsAdmin`, ...) is exposed: a client can hide `"Role"` inside the *value* of an unknown property (an array element or a string with escaped quotes) or inside an unknown property *name* with escaped quotes, and have it bound as a property. Validators that look at the raw JSON (WAFs, schema checks, logging, System.Text.Json-based checks) do not see a `Role` property, while JsonSrcGen binds it. Silent data loss (the truncated list above) is the second consequence.


## The fix

- **`SkipProperty`** (byte and char, same shape) skips exactly one JSON value and returns the remaining input starting at the `,` or `}` that ends it, throwing `InvalidJsonException` at end of input as before. The outer loop handles depth 0: a range test skips `-`..`Z` (digits, `.`, `:`, upper case), then one `switch` on `" { [ } , ]` (a `]` at depth 0 closes nothing the value opened and throws). A string is skipped by a tight loop in which a backslash skips the next unit. `[` or `{` enters a nested-container loop (`SkipContainer`) that skips `,`..`Z` with one range test and reacts only to `"`, `[`, `{`, `]`, `}`.
- **Container kinds are tracked** (new in this revision): the kinds of the open containers are a bit stack in a `ulong` (bit 0 = innermost, 1 for `[`; bit 5 of the bracket character tells `[]` from `{}`). An open shifts its kind in, a close must match bit 0 and shifts it out; a close that does not match throws `InvalidJsonException` ("Mismatched ']'" / "Mismatched '}'", via a non-inlined helper like `EndOfPropertyNotFound`). The cost is off the per-character path: one shift/or (plus the existing depth increment and a `depth == 64` compare) per open, one xor/test (plus the existing decrement) per close. The word holds 64 levels; an open at depth 64 hands the rest of the value to the out-of-line `SkipDeepContainer`, which allocates a list of kinds only then, so the hot loop carries no spill state. The previous revision shared one depth counter between `[]` and `{}`, so invalid JSON such as `{"Name":"bob","x":[1},"Role":"admin"]}` or `{"x":{"a":1],"Role":"admin"}}` ended the skip early and bound `Role = "admin"` (master: `null`); both now throw.
- **`ReadToQuote`** (byte and char) returns everything up to the first quote that is *not* preceded by an odd run of backslashes, as raw text (escapes are not decoded). The loop is master's loop; only when the quote it finds is preceded by a backslash (one compare, executed once per name) does the out-of-line `ReadToUnescapedQuote` count the run and continue. The returned span still ends right before the closing quote, so the caller's `Slice(propertyName.Length + 1)` lands after it. The generated code matches names in this raw form against the declared names, so a name written with escapes (`\"`, `\u006f`, ...) is not decoded into a known name and is skipped as unknown (but see "Still open" for declared names that need escaping).
- **`ReadToQuote` is public API**: custom converters call it to read string values (`CustomConverterTests/CustomStringConverterTests.cs`). For a value with an escaped quote it now returns the whole raw content (`A\"B`) where master truncated it at the escaped quote (`A\`) and left the parser inside the string. This is a behaviour change, an improvement; `FromJson_EscapedQuote_ReadToQuoteReturnsWholeRawString` pins it.
- The generator project (`JsonSrcGen/`) is unchanged (`git diff 2a6a74c -- JsonSrcGen/` is empty); only the two runtime files in `JsonSrcGen.Inputs/` changed, and serialization code is untouched. Master's UnitTests (`git archive 2a6a74c UnitTests`) compiled against this branch's generator and Inputs (`obj/variants/mut`, Release, `-p:EmitCompilerGeneratedFiles=true`) emit `JsonConverter.cs` with SHA-256 `9FE6BD8B892EA650C7B17F0C1B729E890790BBEB4B05073765039057D0206190`, the same as on master (checked with `Get-FileHash -Algorithm SHA256` on `obj/Release/net10.0/generated/JsonSrcGen/JsonSrcGen.JsonGenerator/JsonConverter.cs`). The branch's own UnitTests emit a different file (`C6FA46AA...E353`, 22,017 vs 21,786 lines) only because of the new test type `PropertyNameEscapeUser`: its converter methods are added and the numbered locals of the generated code after it (`property732Value`, ...) shift.

### Still open (out of scope here)

- **Empty property name throws `DivideByZeroException`** (pre-existing on master, generator code): for a type whose generated name switch indexes a column, `{"":1,"Name":"bob"}` evaluates `propertyName[<Column> % propertyName.Length]` with `Length == 0` (`JsonSrcGen/PropertyHashing/PropertyHash.cs:33`, `GenerateHashCode`). Valid JSON, so this should be a known-name miss and a skip; the fix belongs in the generator.
- **Declared names that need escaping never deserialize** (pre-existing on master and on this branch): for `[JsonName("a\"b")]` the generated code compares the raw name against the escaped form (`FromJsonGenerator.cs`, `AppendEscaped`/`AppendDoubleEscaped`) but switches on a hash of the unescaped declared name, so the matching case is never reached and the property is skipped. That is why "a name with escapes matches no known property" holds for every declared name, by design for plain names and only by accident for names with special characters.
- Escaped property names are not unescaped: `"R\u006fle"` never matches `Role` (System.Text.Json would bind it). That is stricter, not a smuggling path, and unchanged from master.
- The generated object loop skips any character between properties until the next `"` or `}` (`JsonSrcGen/FromJsonGenerator.cs`), so some invalid JSON (missing commas, stray tokens between properties) is accepted. It is unchanged, and valid JSON cannot use it to smuggle a property.
- Duplicate keys: the last one wins, as in System.Text.Json.
- Only unknown-value skipping and property-name reading were audited. The readers for *known* property values (e.g. a known string property given an array) were not part of this review.

## Correctness evidence

- `UnitTests/SkipPropertyTests.cs`: the value repro shapes and more (arrays with commas, nested arrays/objects, escaped quotes and backslashes, structural characters inside strings, known property names inside skipped values) for string and UTF-8 input.
- `UnitTests/SkipPropertyEdgeCaseTests.cs`: escapes at every offset from 0 to 130, scalars of every length, deep nesting, arrays of objects at every offset, unterminated values throw; new in this revision: `MixedNesting_AnyDepth_SkipsToTerminator` (valid mixed `[]`/`{}` nesting at depths 1..1000 including 63/64/65/127-130/257, alternating and single-kind stacks), `MismatchedClose_AtDepth1_Throws` (including a `]` at depth 0) and `MismatchedClose_AtEveryDepthAndLevel_Throws` (a wrong close at levels 1, 2, 32, 63, 64, 65, 66, 100, 128-130, 200, 256, 257 and the innermost two, for depths up to 1000: inside the 64-level word, in the out-of-line deep path, and after it); `RandomInputs_MatchByteByByteReference`, a 20,000-case randomized differential against a byte-by-byte reference that now models container kinds with a stack (fixed seed).
- `UnitTests/PropertyNameEscapeTests.cs`: the name-smuggling body and the array body, for string and UTF-8 (asserts `Name == "bob"`, `Role == null`); new: `MismatchedBracketInUnknownValue_Throws_DoesNotBindKnownProperty` with both review repro bodies and `{"Name":"bob","x":1],"Role":"admin"}` (throws, `Role` stays `null`); odd backslash runs (1, 3, 5) before a quote at every offset 0..40; even runs (2, 4) that do end the name; names with `\\`, `\"` and `\u` escapes; and `ReadToQuote` directly (runs 0..6 at offsets 0..40, non-ASCII names, no unescaped quote throws).
- `CustomConverterTests/CustomStringConverterTests.cs`: new `FromJson_EscapedQuote_ReadToQuoteReturnsWholeRawString` (string and UTF-8).
- **New tests against the old code.** With master's two Inputs files (`obj/variants/mfail`: this branch's tests and generator, master's `JsonSpanExtensions.cs`/`JsonUtf8SpanExtensions.cs`), 49 of the 79 SkipProperty/property-name tests fail (53 UnitTests failures minus the 4 pre-existing), including every test new in this revision (the 6 mismatched-bracket converter cases, `MixedNesting_AnyDepth_SkipsToTerminator`, both `MismatchedClose_*` tests, the updated randomized differential), and the new CustomConverterTests case fails. With the previous head's Inputs files (81ca18a, `obj/variants/hfail`), exactly the S1 tests fail (the 6 converter cases, `MismatchedClose_AtDepth1_Throws`, `MismatchedClose_AtEveryDepthAndLevel_Throws`, `RandomInputs_MatchByteByByteReference`; 9 failures besides the 4 pre-existing), while valid deep nesting and the custom converter case already passed there. With this branch's files all of them pass.
- Full runs (Release, SDK 10.0.301): UnitTests 827 tests, 823 passed; the 4 failures are the pre-existing `ToJson_Local_CorrectJson` time-zone bug of the test (`offset.Duration()` drops the sign), unrelated to this change. JsonSrcGen.Inputs.Tests 306/306, CustomConverterTests 7/7, RealJsonTests 30/30.
- `Benchmarks/SkipProperty -- --verify` (all unknown-value shapes x Small/Large x UTF-8/string): master has WRONG rows, the branch is all OK (`results/verify-master.txt`, `results/verify-branch.txt`).
- No vector code remains, so there is no separate hardware-intrinsics path to test.

## Performance

Measured on x64 only (i9-13905H, Windows 11 26200). **ARM64 was not measured.** Toolchains: build and test with SDK 10.0.301 (`%USERPROFILE%\.dotnet`); the BenchmarkDotNet runs of the previous revision used SDK 11.0.100 with runtime 10.0.15 (`C:\repos\.local\dotnet`, BenchmarkDotNet 0.15.8); the paired harness and the `ReadToQuote` microbenchmark of this revision were built with SDK 10.0.301 and run on runtime 10.0.15 (`C:\repos\.local\dotnet\dotnet.exe <dll>`).

### Why a correct skip does not inherently cost more

After master's premature stop inside an unknown array, the generated object loop (`JsonSrcGen/FromJsonGenerator.cs`, the `default: continue` loop that looks for the next `"` or `}`) reads the rest of the array anyway, one character at a time. Master and a correct skip read the same characters; the difference is the cost per character of the loop that reads them, plus (new in this revision) a few operations per container open/close for the kind check.

### This revision: paired in-process A/B against the previous head and against master

`Benchmarks/SkipProperty/Paired`: one process loads the deserializers generated by a baseline generator (A), by this tree (B) and by the baseline again in a separate assembly (C), and times short batches of each in shuffled order; per-round ratios cancel machine drift, C/A is the A/A floor. Two configurations, each built once from a clean `bin`/`obj` and copied aside: A = C = the previous head (81ca18a, a `git archive` copy of `JsonSrcGen` + `JsonSrcGen.Inputs` in `obj/variants/head`), and A = C = master (2a6a74c, `obj/variants/master`). The built libraries were checked by name: B contains `SkipDeepContainer`, head's A/C contain `IsEscapedQuote` and not `SkipDeepContainer`, master's contain neither `SkipContainer` nor `IsEscapedQuote`. 5 seeds x 31 rounds per configuration, the two configurations interleaved per seed, pinned to the performance cores (`--affinity 4095`). Before every process the runner waited until no other BenchmarkDotNet, test host or build process used more than 5% CPU (polled once a minute, up to 45 min; log: `results/rev2/runlog.txt`). Another worker's BenchmarkDotNet suite ran on the machine until about 06:45. It starts a new child process every minute or so, so the gate only opened between two of them, and the seed 1-2 processes (06:19-06:45) and the development runs probably overlapped with them. For seeds 3-5 (06:45-06:54) the gate reported a quiet machine every time. Raw output: `results/rev2/paired/`.

Medians of the 5 per-process medians, min..max across the processes. < 1 is faster.

| Input | Size | Unknown value | vs head 81ca18a: B/A median | B/A min..max | C/A (A/A) median | C/A min..max | vs master: B/A median | B/A min..max | C/A (A/A) median | C/A min..max |
|---|---|---|---:|---|---:|---|---:|---|---:|---|
| UTF-8 | Small_1 | none (control) | 0.965 | 0.956..1.095 | 1.016 | 0.936..1.113 | 1.045 | 0.984..1.070 | 0.977 | 0.951..1.075 |
| UTF-8 | Small_1 | scalar | 0.976 | 0.957..1.028 | 1.006 | 0.989..1.078 | 1.003 | 0.975..1.114 | 0.999 | 0.966..1.040 |
| UTF-8 | Small_1 | escaped string (master wrong) | 0.997 | 0.986..1.045 | 1.002 | 0.992..1.059 | 1.078 | 1.007..1.112 | 0.996 | 0.980..1.030 |
| UTF-8 | Small_1 | int array | 1.002 | 0.969..1.042 | 1.048 | 0.952..1.107 | 1.054 | 0.985..1.085 | 1.000 | 0.934..1.042 |
| UTF-8 | Small_1 | array of 2 objects (master wrong) | 0.999 | 0.970..1.114 | 1.034 | 0.944..1.120 | 1.692 | 1.612..1.714 | 0.991 | 0.945..1.022 |
| UTF-8 | Small_1 | nested object | 1.002 | 0.980..1.116 | 1.036 | 0.946..1.137 | 1.022 | 0.963..1.107 | 1.026 | 0.899..1.095 |
| UTF-8 | Large_1000 | none (control) | 1.001 | 0.988..1.045 | 1.002 | 0.989..1.004 | 1.006 | 1.004..1.008 | 1.000 | 0.993..1.001 |
| UTF-8 | Large_1000 | scalar | 1.013 | 0.994..1.057 | 0.999 | 0.987..1.007 | 1.003 | 0.993..1.019 | 1.000 | 0.988..1.004 |
| UTF-8 | Large_1000 | escaped string (master wrong) | 1.003 | 1.000..1.052 | 1.002 | 0.997..1.011 | 1.044 | 1.035..1.070 | 0.997 | 0.981..1.013 |
| UTF-8 | Large_1000 | int array | 1.012 | 1.001..1.076 | 0.996 | 0.993..1.005 | 1.001 | 0.989..1.003 | 1.000 | 0.994..1.008 |
| UTF-8 | Large_1000 | array of 2 objects (master wrong) | 1.022 | 1.007..1.084 | 0.997 | 0.985..1.021 | 1156x | 1131x..1162x | 1.000 | 0.991..1.016 |
| UTF-8 | Large_1000 | nested object | 1.022 | 1.012..1.091 | 0.998 | 0.986..1.014 | 1.009 | 0.998..1.032 | 1.002 | 1.001..1.010 |
| string | Small_1 | none (control) | 1.008 | 0.938..1.123 | 1.044 | 1.011..1.078 | 1.057 | 0.961..1.094 | 1.072 | 0.974..1.091 |
| string | Small_1 | scalar | 1.011 | 0.915..1.077 | 1.030 | 0.998..1.048 | 1.047 | 0.985..1.079 | 1.052 | 1.007..1.087 |
| string | Small_1 | escaped string (master wrong) | 0.990 | 0.948..1.155 | 1.011 | 0.994..1.067 | 1.043 | 0.981..1.150 | 1.003 | 0.957..1.148 |
| string | Small_1 | int array | 0.995 | 0.928..1.102 | 1.022 | 0.997..1.074 | 1.061 | 0.982..1.115 | 1.073 | 1.018..1.090 |
| string | Small_1 | array of 2 objects (master wrong) | 0.994 | 0.943..1.093 | 1.009 | 0.965..1.046 | 1.722 | 1.611..1.813 | 1.006 | 0.971..1.040 |
| string | Small_1 | nested object | 1.001 | 0.923..1.088 | 1.036 | 0.988..1.072 | 1.013 | 0.916..1.096 | 0.995 | 0.972..1.111 |
| string | Large_1000 | none (control) | 1.016 | 0.959..1.051 | 1.048 | 1.029..1.054 | 1.013 | 0.959..1.076 | 1.060 | 1.029..1.070 |
| string | Large_1000 | scalar | 1.037 | 0.952..1.080 | 1.034 | 1.012..1.062 | 0.955 | 0.948..1.047 | 1.023 | 0.979..1.093 |
| string | Large_1000 | escaped string (master wrong) | 1.026 | 0.990..1.115 | 1.026 | 1.010..1.057 | 1.000 | 0.984..1.085 | 1.053 | 0.959..1.121 |
| string | Large_1000 | int array | 1.020 | 0.949..1.089 | 1.040 | 1.007..1.081 | 0.994 | 0.943..1.062 | 1.042 | 1.005..1.065 |
| string | Large_1000 | array of 2 objects (master wrong) | 1.012 | 0.928..1.070 | 1.017 | 0.982..1.084 | 1034x | 990x..1078x | 0.984 | 0.968..0.984 |
| string | Large_1000 | nested object | 1.011 | 0.950..1.079 | 1.039 | 0.994..1.109 | 1.003 | 0.901..1.100 | 0.989 | 0.939..1.135 |

**Detection limit (S4).** The A/A rows show how far identical code moves between two assemblies in one process: the C/A medians deviate from 1 by up to 0.4% on UTF-8 Large_1000, 4.8% on UTF-8 Small_1, 7.3% on string Small_1 and 6.0% on string Large_1000 (single processes: up to 2%, 14%, 15%, 14%). Adding that to the largest B/A median of the rows master gets right, this harness **rules out regressions greater than ~1% on UTF-8 Large_1000, ~10% on UTF-8 Small_1, ~13% on string Small_1 and ~7% on string Large_1000**. It cannot resolve the BenchmarkDotNet Small string deltas of the previous revision (+9%, +16%, below), and on string input it resolves nothing below ~7%. The same holds for the previous revision's paired data (A/A floor C/A 0.86-1.18 per process, medians 0.97-1.08).

**Reading it.**

- **Container-kind tracking (S1), against the previous head:** the only resolvable rows are UTF-8 Large_1000, where the floor is ±0.4%: int array 1.012, array of objects 1.022, nested object 1.022, against 1.001 on the control and 1.013 on the scalar row (the scalar row never enters `SkipContainer`, so ~1% of that is process-to-process variance; seed 4 read 1.045-1.091 on every row including the control). So the kind check costs about 1-2% on the Large nested-object and array-of-objects rows, about 2 ns per object (each skipped value opens 3 containers). All other rows are within their floor.
- **Against master:** UTF-8 Large_1000 control 1.006, scalar 1.003, int array 1.001, nested object 1.009 (0.998..1.032): within ~1% on every row master gets right. UTF-8 Small_1 control 1.045, int array 1.054, nested 1.022, scalar 1.003, and all string rows (0.955-1.061), are within their floors (5-7%) and can neither confirm nor rule out a few percent.
- **Development note:** a first version of the kind check kept the spill state (an array and a `depth >= 64` test on every open and close) inside `SkipContainer`. It measured 1.031 and 1.025 against head on UTF-8 Large array of objects and nested object (`results/rev2/paired-dev-inloop-spill/`, runs that overlapped with the other benchmark suite). The final version, with everything beyond 64 levels moved to `SkipDeepContainer`, measures 1.022 and 1.022. That difference is under 1% and not clearly resolved.

### `ReadToQuote` in isolation (S3)

`Benchmarks/SkipProperty/ReadToQuote` (new, not in the sln): each variant is inlined into a driver that reads the five names of the benchmark object (`Id`, `Extra`, `Name`, `Price`, `Active`) 64 times. Code placement alone moves one copy of such a tiny loop by ±25%, so every variant has 4 separately compiled copies and its time is the mean of the copies; batches of all 24 copies run in shuffled order per round, ratios to master per round; `MasterCopy` is master's code in 4 more copies (A/A). 4 processes (seeds 1-4) x 31 rounds, pinned, started after the quiet gate (05:39-05:41; the other suite was active minutes before). Per-process medians (`results/rev2/readtoquote/readtoquote-raw.txt`):

| Variant | string ratio to master (4 processes) | UTF-8 ratio to master (4 processes) | UTF-8 ns per name |
|---|---|---|---|
| master copy (A/A) | 0.941, 0.904, 0.925, 1.101 | 0.990, 1.000, 0.981, 1.007 | 2.53-2.65 (master 2.56-2.66) |
| previous head (81ca18a) | 1.103, 0.981, 1.100, 1.174 | 1.149, 1.213, 1.212, 1.324 | 2.95-3.41 |
| **this revision** (`Cand1`: master's loop, test of the unit before the found quote, out-of-line slow path) | 0.852, 0.848, 0.856, 0.851 | 1.022, 1.069, 1.105, 1.019 | 2.63-2.94 |
| `Cand2` (test after the loop, `(uint)(index - 1) < (uint)Length`) | 0.987, 0.941, 1.018, 1.019 | 1.103, 1.219, 1.065, 1.043 | |
| `Cand3` (slice first, test its last unit) | 0.954, 0.960, 1.000, 0.991 | 1.209, 1.203, 1.185, 1.200 | |

The previous head's version cost UTF-8 +0.4-0.9 ns per name (x1.15-1.32), consistent with the review's +0.3-0.7 ns (x1.24-1.41). Its condition kept the backslash test and the out-of-line call inside the loop condition, and the call returned into the loop. This revision leaves the loop on every quote and returns the slow path's result directly. It costs **UTF-8 +0.05-0.28 ns per name (x1.02-1.11)**; on string input it measured 0.85 in all four processes, outside the A/A spread 0.90-1.10, so no cost is detectable there (the faster reading is presumably code layout and is not claimed as a gain).

### Previous revision (81ca18a): BenchmarkDotNet process pairs

These runs measured the previous revision of this PR (shared depth counter, previous `ReadToQuote`); they were not repeated for this revision. Method: `Benchmarks/SkipProperty`, `CoreDeserialize` (Utf8 and String, every Extra x Small_1/Large_1000), MediumRun, 3 interleaved master/branch process pairs, each process pinned to the performance cores (`--affinity 4095`), quiet machine (`results/runlog.txt`).

The master and branch columns are independent medians of the three runs of each variant; the ratio column is the median of the three per-pair ratios, so it is not the quotient of the two columns. Bold rows are the ones master gets right.

| Input | Size | Unknown value | master | branch | median ratio | min..max (3 pairs) | master correct? |
|---|---|---|---:|---:|---:|---|---|
| UTF-8 | Small_1 | none (control) | 57.0 ns | 56.6 ns | **0.993** | 0.939..1.001 | yes |
| UTF-8 | Small_1 | scalar `12345` | 66.6 ns | 63.6 ns | **0.955** | 0.924..0.979 | yes |
| UTF-8 | Small_1 | int array `[1,2,3,4,5]` | 67.4 ns | 70.8 ns | **1.063** | 1.002..1.069 | yes |
| UTF-8 | Small_1 | nested object | 80.3 ns | 77.7 ns | **0.968** | 0.942..1.024 | yes |
| UTF-8 | Small_1 | escaped string | 66.8 ns | 79.4 ns | 1.176 | 1.149..1.191 | no (WRONG data) |
| UTF-8 | Small_1 | array of 2 objects | 41.3 ns | 88.3 ns | 2.139 | 2.089..2.258 | no (WRONG data) |
| UTF-8 | Large_1000 | none (control) | 73.7 µs | 74.8 µs | **1.012** | 1.010..1.015 | yes |
| UTF-8 | Large_1000 | scalar `12345` | 84.3 µs | 83.0 µs | **0.984** | 0.975..1.027 | yes |
| UTF-8 | Large_1000 | int array `[1,2,3,4,5]` | 84.7 µs | 87.0 µs | **1.029** | 1.015..1.036 | yes |
| UTF-8 | Large_1000 | nested object | 95.1 µs | 97.3 µs | **1.019** | 0.985..1.025 | yes |
| UTF-8 | Large_1000 | escaped string | 83.1 µs | 97.7 µs | 1.176 | 1.163..1.186 | no (WRONG data) |
| UTF-8 | Large_1000 | array of 2 objects | 63.3 ns | 101.5 µs | 1604x | 1564x..1658x | no (WRONG data) |
| string | Small_1 | none (control) | 56.2 ns | 57.0 ns | **1.015** | 0.984..1.052 | yes |
| string | Small_1 | scalar `12345` | 64.2 ns | 70.0 ns | **1.092** | 1.086..1.112 | yes |
| string | Small_1 | int array `[1,2,3,4,5]` | 69.8 ns | 71.1 ns | **0.965** | 0.959..1.099 | yes |
| string | Small_1 | nested object | 73.4 ns | 85.4 ns | **1.163** | 1.093..1.168 | yes |
| string | Small_1 | escaped string | 71.9 ns | 85.0 ns | 1.177 | 1.118..1.185 | no (WRONG data) |
| string | Small_1 | array of 2 objects | 42.3 ns | 81.4 ns | 1.946 | 1.914..1.960 | no (WRONG data) |
| string | Large_1000 | none (control) | 69.1 µs | 68.3 µs | **0.989** | 0.981..0.998 | yes |
| string | Large_1000 | scalar `12345` | 80.4 µs | 80.9 µs | **0.981** | 0.708..1.007 | yes |
| string | Large_1000 | int array `[1,2,3,4,5]` | 80.0 µs | 81.7 µs | **1.001** | 0.986..1.048 | yes |
| string | Large_1000 | nested object | 97.5 µs | 91.8 µs | **0.952** | 0.929..0.969 | yes |
| string | Large_1000 | escaped string | 85.9 µs | 93.9 µs | 1.094 | 1.021..1.131 | no (WRONG data) |
| string | Large_1000 | array of 2 objects | 66.8 ns | 97.9 µs | 1476x | 1436x..1486x | no (WRONG data) |

The control rows never call `SkipProperty` but they do exercise the changed `ReadToQuote` (5 names per object), so they are **not** a noise floor. The noise floor of this method is the spread of the three master runs of the same row: 0.4-7% (median 3.4%; 16% and 45% on two outlier rows).

Unexplained (N3): string Small_1 scalar **1.092** (1.086..1.112) and nested object **1.163** (1.093..1.168), consistent in all three pairs. The Large rows of the same benchmark run the identical skip 1000 times per operation and read +1.3 ns (scalar) and -4.9 ns (nested) per skip, against +5.0 and +11.2 ns in Small, and the paired harness cannot resolve deltas of this size on string input (floor ~7%, above). Code placement in the tiny Small benchmark is a possible explanation, not a demonstrated one. A `DOTNET_TieredPGO=0` comparison was not run.

### Previous revision (81ca18a): CuriousBenchmarks (known properties only)

The CuriousBenchmarks `DeserializationBenchmark.JsonSrcGen*` rows deserialize arrays of a 3-property model whose properties are all known, so they exercise `ReadToQuote` (3 names per object) but never `SkipProperty`. Reproduction: repository https://github.com/antomys/CuriousBenchmarks at commit 75b9bce (a detached worktree), project `src/main/Benchmarks.Serializers.Json`, a local NuGet feed with `1.1.1-baseline` (packed from master 2a6a74c) and `1.1.1-pr77a` (packed from this branch at 81ca18a), each packed with `dotnet pack JsonSrcGen/JsonSrcGen.csproj -c Release -p:PackageVersion=<v> -o <feed>` (SDK 10.0.404). MediumRun, net10.0, 3 interleaved pairs, not pinned; output folders deleted before every run; the pr77a builds were checked to contain this branch's `SkipContainer` (`results/runlog.txt`). Not repeated for this revision, whose `ReadToQuote` is cheaper than the one measured here (above).

| Benchmark | baseline (median of 3) | pr77a (median of 3) | pr77a/baseline per pair | median ratio | min..max | baseline run spread (max/min) | Allocated |
|---|---:|---:|---|---:|---|---:|---|
| JsonSrcGenByte N=1 | 110.9 ns | 110.9 ns | 1.007, 1.023, 0.999 | 1.007 | 0.999..1.023 | 1.011 | 104 B (all runs) |
| JsonSrcGenByte N=100 | 11.02 µs | 11.19 µs | 0.996, 1.044, 1.011 | 1.011 | 0.996..1.044 | 1.020 | 9144 B (all runs) |
| JsonSrcGenByte N=1000 | 122.01 µs | 120.26 µs | 1.024, 1.004, 0.986 | 1.004 | 0.986..1.024 | 1.033 | 92048 B (all runs) |
| JsonSrcGenString N=1 | 119.2 ns | 118.8 ns | 1.016, 0.991, 1.044 | 1.016 | 0.991..1.044 | 1.027 | 104 B (all runs) |
| JsonSrcGenString N=100 | 11.44 µs | 12.08 µs | 1.056, 1.087, 1.019 | 1.056 | 1.019..1.087 | 1.010 | 9144 B (all runs) |
| JsonSrcGenString N=1000 | 125.56 µs | 127.56 µs | 0.988, 1.018, 1.016 | 1.016 | 0.988..1.018 | 1.024 | 92048 B (all runs) |

With three pairs a difference below about 2-4% cannot be told from run-to-run drift (the baseline runs of a row differ by 1.0-3.3%). String N=100 read 1.056 (1.019..1.087) while N=1000, the same per-item work, read 1.016.

Serialization sanity check (serialization code is untouched; one run per variant): ratios 0.974-1.015, identical allocations.

| Benchmark | baseline | pr77a | pr77a/baseline | Allocated |
|---|---:|---:|---:|---|
| Serialization JsonSrcGenByte N=1 | 85.1 ns | 84.7 ns | 0.996 | 96 B (both) |
| Serialization JsonSrcGenByte N=100 | 6730.8 ns | 6744.4 ns | 1.002 | 6888 B (both) |
| Serialization JsonSrcGenByte N=1000 | 83.94 µs | 84.74 µs | 1.010 | 69064 B (both) |
| Serialization JsonSrcGenString N=1 | 64.0 ns | 63.6 ns | 0.994 | 152 B (both) |
| Serialization JsonSrcGenString N=100 | 6050.0 ns | 6143.4 ns | 1.015 | 13744 B (both) |
| Serialization JsonSrcGenString N=1000 | 212.53 µs | 206.92 µs | 0.974 | 138148 B (both) |

### Owner sign-off needed

The goal was "equal to or faster than master on every row master gets right". What remains, stated as measured:

- **`ReadToQuote` (every deserialized property name):** isolated cost UTF-8 +0.05-0.28 ns per name (x1.02-1.11 on short names); string input none detectable. For the 5-name benchmark object (~60 ns) that is at most ~1.5 ns, about 2%, on UTF-8; below the resolution of the end-to-end benchmarks.
- **Container-kind check (S1):** about +1-2% against the previous head on UTF-8 Large_1000 nested object and array of objects (~2 ns per object with 3 containers); against master the UTF-8 Large rows are within ~1% (nested object 1.009, int array 1.001).
- **Not resolvable with the paired harness:** UTF-8 Small_1 and all string rows (floors 5-7%): it rules out regressions above ~10% (UTF-8 Small), ~13% (string Small) and ~7% (string Large), no less.
- **Previous revision's BenchmarkDotNet results, not re-measured:** string Small_1 scalar 1.092 and nested object 1.163, UTF-8 Small_1 int array 1.063, UTF-8 Large_1000 int array 1.029 and nested object 1.019; CuriousBenchmarks string N=100 1.056. Unexplained (see above).

### History

Earlier rounds used a first scalar version (+3-22% on several rows), then a Vector128 walk for UTF-8 plus a scalar loop for chars (1.07-1.12x master on Large scalar, int array and nested rows in an independent review), then the scalar loops of 81ca18a with one shared depth counter. The reports of the first two rounds were removed from `results/`; `results/` (top level) holds the 81ca18a measurements, `results/rev2/` those of this revision.

## Reproducing

```
# correctness table (branch generator, then master's)
dotnet run -c Release --project Benchmarks/SkipProperty -- --verify
dotnet run -c Release --project Benchmarks/SkipProperty -p:JsonSrcGenProjectPath=<master>\JsonSrcGen\JsonSrcGen.csproj -- --verify

# baselines as copies inside the worktree (obj/ is git-ignored)
git archive 2a6a74c JsonSrcGen JsonSrcGen.Inputs | tar -x -C obj/variants/master
git archive 81ca18a JsonSrcGen JsonSrcGen.Inputs | tar -x -C obj/variants/head

# paired in-process A/B (A = C = baseline, B = this tree); delete bin/obj of Paired and LibA/B/C first, repeat with several seeds
dotnet build -c Release Benchmarks/SkipProperty/Paired -p:JsonSrcGenA=<root>\obj\variants\head\JsonSrcGen\JsonSrcGen.csproj
dotnet Benchmarks/SkipProperty/Paired/bin/Release/net10.0/Paired.dll --rounds 31 --seed 1 --affinity 4095

# ReadToQuote in isolation
dotnet build -c Release Benchmarks/SkipProperty/ReadToQuote
dotnet Benchmarks/SkipProperty/ReadToQuote/bin/Release/net10.0/ReadToQuote.dll --rounds 31 --seed 1 --affinity 4095

# BenchmarkDotNet, one process per variant; alternate master and branch runs
dotnet run -c Release --project Benchmarks/SkipProperty -p:JsonSrcGenProjectPath=<master>\JsonSrcGen\JsonSrcGen.csproj -- --filter *CoreDeserialize* --affinity 4095
dotnet run -c Release --project Benchmarks/SkipProperty -- --filter *CoreDeserialize* --affinity 4095
```

The generator path is not an input of the incremental build: delete `bin` and `obj` of the consuming projects (or build with `--no-incremental`) when switching `JsonSrcGenProjectPath` / `JsonSrcGenA`, otherwise the previous generator's output is reused silently. `JsonSrcGenProjectPath` can also be set as an environment variable (BenchmarkDotNet rebuilds from source and the variable flows through). `--affinity 4095` keeps the benchmark on the first 12 logical processors, the performance cores of the i9-13905H used here; adjust or drop it on other machines.
