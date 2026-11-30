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

- **`SkipProperty`** (byte and char, same shape) skips exactly one JSON value and returns the remaining input starting at the `,` or `}` that ends it, throwing `InvalidJsonException` at end of input as before. The outer loop handles depth 0: a range test skips `-`..`Z` (digits, `.`, `:`, upper case), then one `switch` on `" { [ } ,`. A string is skipped by a tight loop in which a backslash skips the next unit. `[` or `{` enters a nested-container loop (depth > 0) that skips `,`..`Z` with one range test and reacts only to `"`, `[`, `{`, `]`, `}` (`[]` and `{}` share one depth counter; mismatched brackets are invalid JSON). There is no vector path any more: the previous Vector128 walk for UTF-8 was not faster than master in the generated deserializers (see History).
- **`ReadToQuote`** (byte and char) returns the name up to the first quote that is *not* preceded by an odd run of backslashes. The hot path is master's loop plus one check of the unit before the found quote; only when that is a backslash does an out-of-line helper count the run. A name that contains escapes simply matches no known property and is skipped as unknown. The returned span still ends right before the closing quote, so the caller's `Slice(propertyName.Length + 1)` lands after it.
- Only these two methods (and their private helpers) changed. The generated `JsonConverter.cs` is byte-identical to master's (UnitTests emit, SHA-256 `9FE6BD8B892EA650C7B17F0C1B729E890790BBEB4B05073765039057D0206190` on both), and serialization code is untouched.

### Still open (out of scope here)

- Escaped property names are not unescaped: `"R\u006fle"` never matches `Role` (System.Text.Json would bind it). That is stricter, not a smuggling path, and unchanged from master.
- The generated object loop skips any character between properties until the next `"` or `}` (`JsonSrcGen/FromJsonGenerator.cs`), so some invalid JSON (missing commas, stray tokens between properties) is accepted. It is unchanged, and valid JSON cannot use it to smuggle a property.
- Duplicate keys: the last one wins, as in System.Text.Json.
- Only unknown-value skipping and property-name reading were audited. The readers for *known* property values (e.g. a known string property given an array) were not part of this review.

## Correctness evidence

- `UnitTests/SkipPropertyTests.cs`: the value repro shapes and more (arrays with commas, nested arrays/objects, escaped quotes and backslashes, structural characters inside strings, known property names inside skipped values) for string and UTF-8 input.
- `UnitTests/SkipPropertyEdgeCaseTests.cs`: escapes at every offset from 0 to 130, scalars of every length, deep nesting, arrays of objects at every offset, unterminated values throw, and `RandomInputs_MatchByteByByteReference`, a 20,000-case randomized differential against a byte-by-byte reference implementation (fixed seed).
- `UnitTests/PropertyNameEscapeTests.cs` (new): the name-smuggling body above and the array body, for string and UTF-8 (asserts `Name == "bob"`, `Role == null`); odd backslash runs (1, 3, 5) before a quote at every offset 0..40; even runs (2, 4) that do end the name; names with `\\`, `\"` and `\u` escapes; and `ReadToQuote` directly (runs 0..6 at offsets 0..40, non-ASCII names, no unescaped quote throws).
- With master's two Inputs files checked out and UnitTests rebuilt (`--no-incremental`), 40 of the 70 SkipProperty/property-name tests fail (all value and name smuggling tests, the `ReadToQuote` tests that involve escapes); with this branch's files all 70 pass. The tests that pass on master are the regression pins (even backslash runs, escaped names that must stay unknown).
- Full runs (Release): UnitTests 818 tests, 814 passed; the 4 failures are the pre-existing `ToJson_Local_CorrectJson` time-zone bug of the test (`offset.Duration()` drops the sign), unrelated to this change. JsonSrcGen.Inputs.Tests 306/306, CustomConverterTests 6/6, RealJsonTests 30/30.
- `Benchmarks/SkipProperty -- --verify` (all unknown-value shapes x Small/Large x UTF-8/string): master has WRONG rows, the branch is all OK (`results/verify-master.txt`, `results/verify-branch.txt`).
- No vector code remains, so there is no separate hardware-intrinsics path to test (a CI leg with `DOTNET_EnableHWIntrinsic=0` would run the same code).

## Performance

Measured on x64 only (i9-13905H, Windows 11, .NET 10.0.15, BenchmarkDotNet 0.15.8). **ARM64 was not measured.**

### Why a correct skip does not inherently cost more

The previous version of this document called the int-array cost "inherent" because master stops at the first comma inside an unknown array while a correct skip reads all of it. That was wrong. After master's premature stop, the generated object loop (`JsonSrcGen/FromJsonGenerator.cs`, the `default: continue` loop that looks for the next `"` or `}`) reads the rest of the array anyway, one character at a time. Master and a correct skip read the same characters; the only difference is the cost per character of the loop that reads them. The nested-container loop above passes over `,` digits and letters with a single range test, which is as cheap as master's object loop, so there is nothing structural left to pay for on the rows master gets right.

### Method

- **BenchmarkDotNet process pairs** (the requested measurement): `Benchmarks/SkipProperty`, `CoreDeserialize` (Utf8 and String, every Extra x Small_1/Large_1000), MediumRun (2 launches x 15 iterations). Master and branch generators were selected with `-p:JsonSrcGenProjectPath` (output deleted before every run, see Reproducing) and run as 3 interleaved pairs (master, branch, master, branch, master, branch), each process pinned to the performance cores (`--affinity 4095`). Before each run the runner waited for a quiet machine (no other build, test host or benchmark process above 5% CPU) and sampled foreign CPU every 30 s during the run; apart from a browser (15-50% of one core) and one short Discord sample, the only other busy processes seen were the run's own compiler server during the build step and benchmark child processes that started inside a sampling window. Log: `results/runlog.txt`.
- **Paired in-process A/B** (`Benchmarks/SkipProperty/Paired`, new): one process loads the deserializers generated by master (A), by this branch (B) and by master again in a separate assembly (C), and times short batches of each in shuffled order; per-round ratios cancel machine drift. C/A is the A/A noise floor. 5 processes (seeds 1-5) x 31 rounds, pinned to the performance cores.

Why both: without pinning, identical code moved by up to 2x between BenchmarkDotNet processes on this laptop (hybrid P/E cores, turbo states); pinned and quiet, the spread between the three master processes of the same row was still 0.4-7% (16% and 45% on two outlier rows). A ratio from one process pair is therefore only good to a few percent. The paired harness removes drift between processes but not code-placement effects inside one process, which is what its A/A row measures.

### Results: BenchmarkDotNet, 3 interleaved process pairs

branch / master; < 1 is faster. "min..max" is across the three pairs. Bold rows are the ones master gets right.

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

Noise floor: the control rows never call `SkipProperty` (they do call the changed `ReadToQuote`): 0.993 / 1.012 (UTF-8 Small / Large) and 1.015 / 0.989 (string), with per-pair values from 0.939 to 1.052. The three master runs of the same row differ by 0.4-7% (median 3.4%; 16% and 45% on two outlier rows).

### Results: paired in-process A/B, 5 processes

B/A = branch / master, C/A = master / master (A/A floor), medians of the per-process medians, min..max across the 5 processes.

| Input | Size | Unknown value | master ns/op | B/A median | B/A min..max | C/A (A/A floor) median | C/A min..max |
|---|---|---|---:|---:|---|---:|---|
| UTF-8 | Small_1 | none (control) | 58.2 | **1.022** | 0.999..1.089 | 1.014 | 0.932..1.053 |
| UTF-8 | Small_1 | scalar | 68.2 | **1.008** | 0.993..1.092 | 1.003 | 0.888..1.030 |
| UTF-8 | Small_1 | int array | 74.8 | **0.979** | 0.961..1.063 | 0.999 | 0.915..1.010 |
| UTF-8 | Small_1 | nested object | 86.2 | **0.978** | 0.939..1.051 | 1.029 | 0.929..1.122 |
| UTF-8 | Small_1 | escaped string (master wrong) | 77.0 | 0.988 | 0.978..1.151 | 1.003 | 0.913..1.034 |
| UTF-8 | Small_1 | array of 2 objects (master wrong) | 54.1 | 1.554 | 1.482..1.628 | 0.970 | 0.891..0.997 |
| UTF-8 | Large_1000 | none (control) | 84.2 µs | **1.005** | 0.999..1.016 | 0.999 | 0.989..1.005 |
| UTF-8 | Large_1000 | scalar | 99.0 µs | **0.991** | 0.987..0.993 | 1.000 | 0.992..1.002 |
| UTF-8 | Large_1000 | int array | 103.2 µs | **0.982** | 0.975..0.995 | 0.997 | 0.988..1.003 |
| UTF-8 | Large_1000 | nested object | 111.9 µs | **0.989** | 0.979..0.995 | 1.000 | 0.997..1.005 |
| UTF-8 | Large_1000 | escaped string (master wrong) | 102.7 µs | 1.034 | 1.027..1.050 | 0.998 | 0.997..1.002 |
| UTF-8 | Large_1000 | array of 2 objects (master wrong) | 101.6 | 1123x | 1066x..1133x | 0.992 | 0.978..1.008 |
| string | Small_1 | none (control) | 59.6 | **0.973** | 0.919..1.044 | 0.985 | 0.934..1.087 |
| string | Small_1 | scalar | 69.5 | **0.981** | 0.968..1.006 | 0.973 | 0.971..1.080 |
| string | Small_1 | int array | 71.3 | **0.977** | 0.957..1.037 | 1.012 | 0.967..1.091 |
| string | Small_1 | nested object | 86.0 | **1.000** | 0.948..1.050 | 1.074 | 0.906..1.168 |
| string | Small_1 | escaped string (master wrong) | 76.3 | 1.037 | 1.006..1.042 | 1.017 | 0.983..1.176 |
| string | Small_1 | array of 2 objects (master wrong) | 53.4 | 1.691 | 1.622..1.776 | 1.025 | 0.989..1.114 |
| string | Large_1000 | none (control) | 70.6 µs | **0.971** | 0.944..1.050 | 0.998 | 0.948..1.030 |
| string | Large_1000 | scalar | 79.2 µs | **0.980** | 0.917..1.079 | 1.016 | 0.937..1.078 |
| string | Large_1000 | int array | 83.1 µs | **0.966** | 0.924..1.059 | 1.009 | 0.958..1.065 |
| string | Large_1000 | nested object | 94.8 µs | **0.960** | 0.930..1.008 | 1.077 | 0.932..1.120 |
| string | Large_1000 | escaped string (master wrong) | 89.0 µs | 0.990 | 0.923..1.096 | 1.000 | 0.982..1.123 |
| string | Large_1000 | array of 2 objects (master wrong) | 95.3 | 1015x | 949x..1063x | 0.984 | 0.959..1.008 |

### Reading the results

- **UTF-8 (every correct row):** equal or faster in the paired A/B (B/A 0.978-1.022, comparable to the A/A floor C/A 0.997-1.029). BenchmarkDotNet agrees on scalar and nested object Small (0.955, 0.968) and Large scalar (0.984), and reads 1.019-1.063 on int array Small/Large and nested object Large, against 1.012 on the Large control.
- **String (every correct row):** equal or faster in the paired A/B (B/A 0.960-1.000). BenchmarkDotNet agrees on Large (0.952-1.001) and Small int array (0.965), but reads **1.092 on Small scalar and 1.163 on Small nested object**, consistently in all three pairs.
- The two BenchmarkDotNet Small string rows conflict with the Large rows of the same benchmark, which run the identical skip 1000 times per operation: per skip (after subtracting the control difference) the branch costs +5.0 ns (scalar) and +11.2 ns (nested) in Small but +1.3 ns and -4.9 ns in Large, and the paired A/B does not reproduce them. That pattern points at code placement in the tiny Small microbenchmark (each BenchmarkDotNet process of a variant gets the same layout, so the pairs agree with each other) rather than at per-character cost. This is an interpretation, not a proof.
- `ReadToQuote`: in development runs the variant without the name fix measured about 1% faster than this one on UTF-8 controls; final control rows read 0.989-1.015 (BenchmarkDotNet) and 0.971-1.022 (paired), i.e. within the floor. A vectorized `IndexOf` scan for the quote was clearly slower (+5% UTF-8, +14% string) and was dropped.
- Escaped string and array of objects: master returns wrong data there, so these are not like-for-like. Master also allocates less on them because it parsed less (Large ObjectArray stops after 1 of 1000 objects, hence ~1500x).

### Owner sign-off needed

The goal was "equal to or faster than master on every row master gets right". The paired in-process A/B is within its A/A floor on every such row in both encodings (B/A 0.960-1.022). BenchmarkDotNet process pairs do not on these rows (median of 3 pairs, min..max):

- string, Small_1, scalar: **1.092** (1.086..1.112), about +6 ns per deserialization
- string, Small_1, nested object: **1.163** (1.093..1.168), about +12 ns
- UTF-8, Small_1, int array: **1.063** (1.002..1.069), about +3 ns
- UTF-8, Large_1000, int array: **1.029** (1.015..1.036) and nested object: **1.019** (0.985..1.025), against 1.012 on the UTF-8 Large control
- CuriousBenchmarks (known properties only, below): string N=100 **1.056** (1.019..1.087)

They may be code-generation and placement variance (see above and below), but that is not proven, so the security fix comes with these possible costs and needs the owner's decision.

### CuriousBenchmarks (known properties only)

The CuriousBenchmarks `DeserializationBenchmark.JsonSrcGen*` rows deserialize arrays of a 3-property model whose properties are all known, so they exercise the changed `ReadToQuote` (3 names per object) but never `SkipProperty`. JsonSrcGen was packed from master (`1.1.1-baseline`) and from this branch (`1.1.1-pr77a`); MediumRun, net10.0, 3 interleaved pairs (baseline, pr77a, ...), not pinned. Each run compiled the benchmark from scratch (output folders deleted first). For every run after the first pair the runner checked that the built assembly contains this branch's `SkipContainer` exactly for pr77a; for the first pair that check ran too late (BenchmarkDotNet had cleaned up), and its pr77a run was checked by hand during the run (`results/runlog.txt`).

| Benchmark | baseline (median of 3) | pr77a (median of 3) | pr77a/baseline per pair | median ratio | min..max | baseline run spread (max/min) | Allocated |
|---|---:|---:|---|---:|---|---:|---|
| JsonSrcGenByte N=1 | 110.9 ns | 110.9 ns | 1.007, 1.023, 0.999 | 1.007 | 0.999..1.023 | 1.011 | 104 B (all runs) |
| JsonSrcGenByte N=100 | 11.02 µs | 11.19 µs | 0.996, 1.044, 1.011 | 1.011 | 0.996..1.044 | 1.020 | 9144 B (all runs) |
| JsonSrcGenByte N=1000 | 122.01 µs | 120.26 µs | 1.024, 1.004, 0.986 | 1.004 | 0.986..1.024 | 1.033 | 92048 B (all runs) |
| JsonSrcGenString N=1 | 119.2 ns | 118.8 ns | 1.016, 0.991, 1.044 | 1.016 | 0.991..1.044 | 1.027 | 104 B (all runs) |
| JsonSrcGenString N=100 | 11.44 µs | 12.08 µs | 1.056, 1.087, 1.019 | 1.056 | 1.019..1.087 | 1.010 | 9144 B (all runs) |
| JsonSrcGenString N=1000 | 125.56 µs | 127.56 µs | 0.988, 1.018, 1.016 | 1.016 | 0.988..1.018 | 1.024 | 92048 B (all runs) |

**Detection limit, stated honestly:** with three pairs, a difference smaller than about 2-4% cannot be told apart from run-to-run drift here (the baseline runs of the same row differ by 1.0-3.3%, single pairs range up to 4.4% on rows whose median is ~1.0). UTF-8 rows are within that limit (1.004-1.011). String N=1 and N=1000 read 1.016. **String N=100 reads 1.056 (1.019..1.087), slower in all three pairs**, while N=1000 does exactly the same per-item work at 1.016; the earlier review round of this PR saw verdicts of "slower 6.0-9.7%" on these rows with code that did not touch `ReadToQuote` at all. So "no difference" cannot be claimed for known-properties-only workloads: the honest statement is that UTF-8 is within ~1% and string within ~2% except one row at ~5.6%, which may be code-generation variance (see below) or a real cost of the name check, and needs sign-off.

Code-generation variance is real here: in one paired-harness process, the Tier-1 code of master's generated string `FromJson` was 816 lines in assembly A and 1063 lines in assembly C (identical source), because dynamic PGO inlined the `double` reader into one copy and not the other. Differences of a few percent on individual rows can come from such decisions rather than from the changed lines.

Serialization sanity check (serialization code is untouched; one run per variant): ratios 0.974-1.015, identical allocations.

| Benchmark | baseline | pr77a | pr77a/baseline | Allocated |
|---|---:|---:|---:|---|
| Serialization JsonSrcGenByte N=1 | 85.1 ns | 84.7 ns | 0.996 | 96 B (both) |
| Serialization JsonSrcGenByte N=100 | 6730.8 ns | 6744.4 ns | 1.002 | 6888 B (both) |
| Serialization JsonSrcGenByte N=1000 | 83.94 µs | 84.74 µs | 1.010 | 69064 B (both) |
| Serialization JsonSrcGenString N=1 | 64.0 ns | 63.6 ns | 0.994 | 152 B (both) |
| Serialization JsonSrcGenString N=100 | 6050.0 ns | 6143.4 ns | 1.015 | 13744 B (both) |
| Serialization JsonSrcGenString N=1000 | 212.53 µs | 206.92 µs | 0.974 | 138148 B (both) |

### History

Earlier rounds of this PR used a different `SkipProperty`: a first scalar version (+3-22% on several rows), then a Vector128 walk for UTF-8 plus a scalar "S8" loop for chars. An independent review measured the vector walk at 1.07-1.12x master on Large scalar, int array and nested rows; it was replaced by the scalar loops above. The reports of those rounds were removed from `results/`; the final tables above are backed only by the reports that remain there.

## Reproducing

```
# correctness table (branch generator, then master's)
dotnet run -c Release --project Benchmarks/SkipProperty -- --verify
dotnet run -c Release --project Benchmarks/SkipProperty -p:JsonSrcGenProjectPath=<master>\JsonSrcGen\JsonSrcGen.csproj -- --verify

# BenchmarkDotNet, one process per variant; alternate master and branch runs
dotnet run -c Release --project Benchmarks/SkipProperty -p:JsonSrcGenProjectPath=<master>\JsonSrcGen\JsonSrcGen.csproj -- --filter *CoreDeserialize* --affinity 4095
dotnet run -c Release --project Benchmarks/SkipProperty -- --filter *CoreDeserialize* --affinity 4095

# paired in-process A/B (A = master, B = this tree, C = master again for the A/A floor); repeat with several seeds
dotnet run -c Release --project Benchmarks/SkipProperty/Paired -p:JsonSrcGenA=<master>\JsonSrcGen\JsonSrcGen.csproj -- --rounds 31 --seed 1 --affinity 4095
```

The generator path is not an input of the incremental build: delete `Benchmarks/SkipProperty/obj` and `bin` (or build with `--no-incremental`) when switching `JsonSrcGenProjectPath`, otherwise the previous generator's output is reused silently. `JsonSrcGenProjectPath` can also be set as an environment variable (BenchmarkDotNet rebuilds from source and the variable flows through). `--affinity 4095` keeps the benchmark on the first 12 logical processors, the performance cores of the i9-13905H used here; adjust or drop it on other machines.
