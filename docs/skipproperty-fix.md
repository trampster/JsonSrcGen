# SkipProperty correctness fix

## The bug

The generated deserializers call `SkipProperty` (`JsonSrcGen.Inputs/JsonUtf8SpanExtensions.cs` for UTF-8 input, `JsonSpanExtensions.cs` for string/char input) for every property name they do not recognise. On master it tracks only `{}` depth and toggles `inString` on every `"`:

- `[` and `]` are not tracked, so a comma inside an array of an unknown property ends the skip early.
- A backslash-escaped quote (`\"`) flips `inString` as if it were a string boundary.

When the skip ends in the wrong place, the parser resumes in the middle of the unknown value and treats the remaining pieces as property names and values.

### Repro bodies

Given `class User { string Name; string Role; }`:

```json
{"Name":"bob","tags":[0,"Role"],"x":"admin"}
```

`tags` is unknown. Master ends the skip at the comma inside `[0,"Role"]` and resumes parsing inside the array: `"Role"` is read as a property name and the following value `"admin"` is bound to it, so `Role = "admin"`. The body is valid JSON and `Role` never appears as a property name.

```json
{"Id":0,"Extra":"he said \"hi, there\" {x} [y]","Name":"Item-0 sample","Price":0.5,"Active":true}
```

Master reads `Name = null`: the escaped quotes flip `inString`, the comma inside the string ends the skip, and `Name` is lost.

```json
[{"Id":0,"Extra":[{"a":1,"b":"x"},{"a":2,"b":"y"}],"Name":"Item-0 sample", ...}, ... 1000 items]
```

An unknown array of objects truncates the data: `Large_1000` returns **1 of 1000** objects (`Benchmarks/SkipProperty/results/verify-master.txt`: `WRONG (count 1 != 1000)`).

### Security impact

Mass assignment / property smuggling. A client controls the JSON, and any API that deserializes request bodies into a type with a property the client should not set (`Role`, `IsAdmin`, ...) is exposed: a client can hide `"Role"` as a *value inside an unknown property* and have it bound as a *property name*. Validators that look at the raw JSON (WAFs, schema checks, logging) see `Role` only as a string value inside an array, while JsonSrcGen binds it. Escaped quotes allow the same trick with string values. Silent data loss (the truncated list above) is the second consequence.

## The fix

`SkipProperty` skips exactly one JSON value and returns the remaining input starting at the `,` or `}` that ends it at depth 0. It tracks `{}` **and** `[]` depth, honours backslash escapes inside strings, and throws `InvalidJsonException` at end of input as before.

- **UTF-8 (`byte`) variant:** under `#if NET7_0_OR_GREATER`, when `Vector128.IsHardwareAccelerated` and at least 16 bytes remain, a Vector128 walk classifies 16 bytes into bit masks (quotes, backslashes, commas, `[ \ ] { | }`) and visits only bytes that can change state. A backslash at the last position of a block carries across blocks. The tail (<16 bytes), short input, hardware without vector support and net5.0/net6.0 consumers use the scalar loop. Only fully qualified .NET 7+ APIs are used inside the `#if`.
- **String (`char`) variant ("S8"):** a scalar loop with master's shape: one `switch` per char outside strings, a tight inner loop over each string (a backslash skips the next char), and a range test in front of the switch that skips `-`..`Z` (digits, `.`, `:`, upper-case), which can never end or nest a value. A vectorized char walk was measured and is slower here (see "Why not vectorize chars").
- Only `SkipProperty` changed. The generated `JsonConverter.cs` is byte-identical to master's (see below), and known-property parsing never calls `SkipProperty`.

## Correctness evidence

- `UnitTests/SkipPropertyTests.cs`: the repro shapes and more (arrays with commas, nested arrays/objects, escaped quotes and backslashes, structural characters inside strings, known property names inside skipped values) for both string and UTF-8 input.
- `UnitTests/SkipPropertyEdgeCaseTests.cs`: escapes at every offset (so every 16-byte block boundary of the vector path), scalars of every length, deep nesting, arrays of objects at every offset, unterminated values throw, and `RandomInputs_MatchByteByByteReference`, a **20,000-case randomized differential** against a byte-by-byte reference implementation (fixed seed).
- Full UnitTests run: 786 tests, 782 passed. The 4 failures are the pre-existing `ToJson_Local_CorrectJson` time-zone bug of the test (`offset.Duration()` drops the sign), unrelated to this change. JsonSrcGen.Inputs.Tests 306/306, CustomConverterTests 6/6, RealJsonTests 30/30.
- Benchmarks/SkipProperty `--verify` (all unknown-value shapes x Small/Large x UTF-8/string): master has WRONG rows, the branch is all OK (`Benchmarks/SkipProperty/results/verify-master.txt`, `verify-branch.txt`).
- Emitted UnitTests `JsonConverter.cs` SHA-256 is `9FE6BD8B892EA650C7B17F0C1B729E890790BBEB4B05073765039057D0206190` on both master (`2a6a74c`) and this branch.
- Earlier measurement rounds checked the candidates against each other on 2,366,858 randomized and truncated inputs.

## Performance

The fix cannot be free. It runs only when the converter meets an **unknown** property; known-property parsing and all serialization are untouched (the generated code is identical and `SkipProperty` is not on those paths; the control rows below show no measurable difference).

Benchmark: `Benchmarks/SkipProperty` (`CoreDeserialize`, BenchmarkDotNet 0.15.8, MediumRun, .NET 10.0.15, i9-13905H, Windows 11). Master and branch generators were built from the same source with `-p:JsonSrcGenProjectPath=...` and run interleaved (master, branch, master, branch). Ratios are branch / master (< 1 faster); "no measurable difference" means the interval includes 1.0 or the movement is within the control's drift.

| Input | Unknown value | Size | branch / master | notes |
|---|---|---|---|---|
| string (S8) | none (control) | Small / Large | 1.046 ± 0.061 / 1.026 ± 0.052 | no measurable difference; `SkipProperty` is not called |
| string (S8) | scalar `12345` | Small / Large | 0.934 ± 0.107 / 1.003 ± 0.037 | no measurable difference |
| string (S8) | nested object | Small / Large | 0.973 ± 0.067 / 0.964 ± 0.045 | no measurable difference |
| string (S8) | **int array `[1,2,3,4,5]`** | Large | **1.080 ± 0.020** (control-normalized 1.053 ± 0.057) | **~5–8% slower**, see below |
| string (S8) | int array | Small | 1.196 ± 0.112 | disturbed run (R6); R10 alone, control-normalized: ~0.97 |
| string (S8) | escaped string (master wrong) | Small / Large | 1.096 ± 0.094 / 1.127 ± 0.022 | not like-for-like |
| string (S8) | array of objects (master wrong) | Small / Large | 2.39x / ~1650x | master stops after 1 of 1000 objects |
| UTF-8 (vector) | none (control) | Small / Large | 0.974 ± 0.041 / 1.000 ± 0.041 | |
| UTF-8 (vector) | scalar | Small / Large | 0.937 ± 0.037 / 0.958 ± 0.035 | |
| UTF-8 (vector) | int array | Small / Large | 0.948 ± 0.044 / 0.960 ± 0.080 | noisy run, see caveats |
| UTF-8 (vector) | nested object | Small / Large | 0.915 ± 0.038 / 1.023 ± 0.057 | |
| UTF-8 (vector) | escaped string (master wrong) | Small / Large | 1.028 ± 0.038 / 0.878 ± 0.107 | not like-for-like |
| UTF-8 (vector) | array of objects (master wrong) | Small / Large | 2.11x / ~1500x | master stops after 1 of 1000 objects |

### The remaining cost: unknown int arrays, string input

Large unknown int arrays on string input are **~5–8% slower** than master (1.080 ± 0.020; control-normalized 1.053 ± 0.057). The vector variant measured the same there (1.086 ± 0.018). This is inherent: master does not track `[`, so it stops at the *first comma inside the array*; the parser then continues from there "by luck" (and that is exactly the bug, but on all-int arrays the leftover tokens happen to parse harmlessly). A correct skip must read the whole array, so it does more work. Every correct implementation measured has to pay it. For unknown scalars, nested objects and the UTF-8 path the cost is within noise.

### Rows where master is wrong

EscapedString and ObjectArray rows are not like-for-like: master returns wrong data (and allocates less, because it parsed less: 0 B vs 48 B / 56,600 B vs 112,520 B). The branch's higher time includes the correct work. ObjectArray on Large is ~1500x only because master stops after 1 of 1000 objects.

### Why not vectorize chars

On string input the vector walk was *slower* than master on unknown scalars (+5%) and nested objects (+8–9% Large) on a quiet-machine rerun: the vector walk's end position is a data dependency (load, narrow, compare, movemask, tzcnt) whereas master's loop ends on predicted branches, so the parser runs ahead of the skip. A latency-bound microbenchmark (5-digit scalar): vector 12.8 µs per 1000 skips, master 5.5 µs, scalar S8 5.0 µs. Costs of S8: long strings (~490 chars) are as slow as master (320.8 vs 313 µs per 1000 skips) while the vector walk takes 95 µs; a 20-object array is ~1.4x slower than the vector walk. Hybrids that dispatch to the vector walk for long values lost the short-value parity (reports in `results/round6b/micro-*.md`).

### Measurement caveats (read before quoting numbers)

- **Round 5 and round 6 were measured on a noisy machine.** Other agents' MSBuild nodes kept CPU at 10–35% during round 6, and drift on identical code reached ~15% (the String Small control reads 0.846 ± 0.056 although it never calls `SkipProperty`). Several round-6 "faster than master" ratios (e.g. String Large Scalar 0.738) come from a noisy master run. **The UTF-8 vector rows above are from round 6 and are therefore noisy-machine numbers**; the byte code did not change afterwards and no byte candidates were re-measured.
- Round 6b is the later series. The vector rerun for string input (`corepaths-vector-blsr-table.md`) is the quiet-machine reference; the S8 series (`corepaths-scalar-table.md`, six runs: M, S8, S1, M, S1, S8) still had up to ~20% drift on the unaffected control rows (run R6 was disturbed), so S8 conclusions rest on the control-normalized ratios and on the latency-bound microbenchmark. A clean quiet-machine confirmation of S8 was not obtained.
- The earlier CuriousBenchmarks A/B (`DeserializationBenchmark`, no unknown properties) read up to +9% in the round-6b table, even though `SkipProperty` is never called and the generated converter is identical; that is drift between runs (baseline R5 was the fastest run), not an effect of the change. It is not part of this repo and is not reproduced here.
- Round 5 (the first correct implementation, which this branch replaces) cost +3% on unknown scalars, up to +12% on int arrays and +10–22% on nested objects, +20% on escaped strings; its numbers are kept in `results/round5` for history.

## Reproducing

```
# branch generator
dotnet run -c Release --project Benchmarks/SkipProperty -- --verify
dotnet run -c Release --project Benchmarks/SkipProperty -- --filter *CoreDeserialize*
# master generator: check out master next to this tree and point the benchmark at its generator
dotnet run -c Release --project Benchmarks/SkipProperty -p:JsonSrcGenProjectPath=<master>\JsonSrcGen\JsonSrcGen.csproj -- --verify
```

`JsonSrcGenProjectPath` can also be set as an environment variable (BenchmarkDotNet rebuilds from source and the variable flows through).

Raw reports: `Benchmarks/SkipProperty/results/round5` (first correct version), `round6` (vector walk for both inputs), `round6b` (scalar S8 for chars; quiet-machine vector rerun; microbenchmark reports). The round dirs also contain the CuriousBenchmarks A/B reports and run logs that were produced alongside; serialization/builder reports were left out because they belong to a different change.
