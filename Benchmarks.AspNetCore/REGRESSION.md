> **Status:** rounds 1–3 below measured the earlier `1.1.1-pr50` package (generated converter and serializer core identical to master). The current branch also changes `JsonUtf8Builder.cs`; **[Round 4](#round-4-current-branch-1111-pr50b-vs-master) is the regression proof for the current branch.** **[Round 5](#round-5-serializer-core-changes-in-23fc8cc-skipproperty-and-jsonutf8builderappend) measures the serializer-core changes in `23fc8cc` (SkipProperty rewrite, `JsonUtf8Builder.Append` resize) against master, including a correctness comparison for unknown properties.**

# JsonSrcGen PR #50 — serialization/deserialization regression check

Verdict is at the bottom; it is based strictly on the numbers below.

## Method
- Harness: CuriousBenchmarks @ 75b9bce (a detached git worktree outside this repository), project `src/main/Benchmarks.Serializers.Json`, JsonSrcGen via central package management, a local NuGet feed outside this repository (`1.1.1-baseline` = upstream master, `1.1.1-pr50` = PR branch).
- Built each variant `-c Release -f net10.0` with generated files emitted; binaries copied to a separate output directory per variant via `-o`.
- Benchmarked: `--filter *JsonSrcGen* --job medium --runtimes net10.0`, separate `--artifacts` per run, interleaved baseline, pr50, baseline, pr50 (R1..R4), ~13 min each, 2026-11-28 16:38–17:30 (local time). Medium job: IterationCount=15, LaunchCount=2, WarmupCount=10.
- Caveat: BenchmarkDotNet (net10.0 toolchain) re-generates and rebuilds the benchmark project from source (from the worktree cwd), so each run measured a binary freshly built with Directory.Packages.props set to that run's variant; the pre-built copied binaries were only used as the launcher.
- Ratio columns: "all" = mean of the two pr50 runs / mean of the two baseline runs (as requested); also shown: pair 2 (R4/R3) and pair 1 (R2/R1) separately.

## Environment
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2), 13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical/14 physical cores, .NET SDK 11.0.100, .NET 10.0.15 (X64 RyuJIT x86-64-v3), High-performance power plan set by BDN.

## Contention (rounds 1–3, corrected wording)
The machine was shared with other agents. During these runs a script sampled the process list (Win32_Process command lines, my own process tree excluded) about every 20 s, looking only for other BenchmarkDotNet processes:
- R1 (baseline): other BDN activity (a JsonSrcGen `Benchmarks.AspNetCore` `*EndToEnd*` run) was seen in 3 of 39 samples, in the first ~1 min of the run.
- R2, R3, R4: no other BDN process in any sample (0/39, 0/38, 0/37).
- The sampling cannot see non-BDN load (MSBuild nodes, other applications, browsers), thermal or boost state, or anything between two samples. "No foreign BDN process seen" is therefore not the same as "quiet machine". R1 and R2 are visibly noisier (errors of 5–15% of the mean on several rows, R2/R1 ratios 0.74–1.13) even though R2 showed no foreign BDN process, so pair 1 is unreliable and R3/R4 is the better pair.
- These rounds measured the earlier `1.1.1-pr50` package, which predates the `JsonUtf8Builder` resize change. Round 4 below is the proof for the current branch.

## Generated source identity
All 55 files emitted by source generators were hashed (SHA256): 55 in each variant, 0 differences. `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonConverter.cs` SHA256 = `C48B7B7897EB94515CA50B6C857215C6DFE3CB995C9982698D10CE603CF6E9F9` in both. No `JsonSrcGenAspNetCore.cs` (or any *AspNet* file) emitted in the PR variant. Note: the compiled Benchmarks.Serializers.Json.dll differs between variants (different hashes) although the generated source is identical; this is expected with differing emit output paths / package paths embedded and was not investigated further.

## Results (mean ± error; Allocated)
| Benchmark | R1 base | R2 pr50 | R3 base | R4 pr50 | ratio all (pr50/base) | ratio clean (R4/R3) | ratio R2/R1 | Alloc base / pr50 |
|---|---|---|---|---|---|---|---|---|
| Deserialize JsonSrcGenByte N=1 | 127.3 ns ± 8.62 ns | 107.4 ns ± 1.89 ns | 91.59 ns ± 4.224 ns | 91.58 ns ± 3.501 ns | **0.909** | 1.000 | 0.844 | 104 B = 104 B (identical in all 4) |
| Deserialize JsonSrcGenByte N=100 | 11,096.4 ns ± 890.36 ns | 10,517.8 ns ± 174.54 ns | 9,333.31 ns ± 310.056 ns | 9,436.38 ns ± 187.815 ns | **0.977** | 1.011 | 0.948 | 9144 B = 9144 B (identical in all 4) |
| Deserialize JsonSrcGenByte N=1000 | 104,865.7 ns ± 2,259.71 ns | 112,583.9 ns ± 2,363.39 ns | 104,126.96 ns ± 1,947.923 ns | 101,844.79 ns ± 1,050.514 ns | **1.026** | 0.978 | 1.074 | 92048 B = 92048 B (identical in all 4) |
| Deserialize JsonSrcGenString N=1 | 100.2 ns ± 2.53 ns | 111.1 ns ± 2.96 ns | 100.45 ns ± 2.272 ns | 96.50 ns ± 4.998 ns | **1.035** | 0.961 | 1.109 | 104 B = 104 B (identical in all 4) |
| Deserialize JsonSrcGenString N=100 | 9,858.4 ns ± 129.32 ns | 11,116.4 ns ± 231.01 ns | 9,913.69 ns ± 191.969 ns | 10,020.03 ns ± 145.063 ns | **1.069** | 1.011 | 1.128 | 9144 B = 9144 B (identical in all 4) |
| Deserialize JsonSrcGenString N=1000 | 108,363.0 ns ± 2,310.57 ns | 120,052.2 ns ± 1,691.38 ns | 103,942.12 ns ± 2,177.930 ns | 109,512.32 ns ± 2,191.865 ns | **1.081** | 1.054 | 1.108 | 92048 B = 92048 B (identical in all 4) |
| Serialize JsonSrcGenByte N=1 | 70.90 ns ± 0.687 ns | 80.16 ns ± 0.907 ns | 69.88 ns ± 2.131 ns | 69.30 ns ± 1.114 ns | **1.062** | 0.992 | 1.131 | 96 B = 96 B (identical in all 4) |
| Serialize JsonSrcGenByte N=100 | 6,847.92 ns ± 533.602 ns | 5,789.72 ns ± 140.697 ns | 5,698.05 ns ± 90.325 ns | 5,651.60 ns ± 95.040 ns | **0.912** | 0.992 | 0.845 | 6888 B = 6888 B (identical in all 4) |
| Serialize JsonSrcGenByte N=1000 | 101,777.07 ns ± 11,546.538 ns | 75,221.17 ns ± 5,638.399 ns | 69,925.60 ns ± 689.785 ns | 69,270.21 ns ± 461.936 ns | **0.842** | 0.991 | 0.739 | 69064 B = 69064 B (identical in all 4) |
| Serialize JsonSrcGenString N=1 | 67.33 ns ± 10.556 ns | 52.99 ns ± 0.783 ns | 52.19 ns ± 0.542 ns | 53.14 ns ± 0.663 ns | **0.888** | 1.018 | 0.787 | 152 B = 152 B (identical in all 4) |
| Serialize JsonSrcGenString N=100 | 5,917.65 ns ± 412.172 ns | 4,949.94 ns ± 132.870 ns | 4,976.03 ns ± 48.067 ns | 4,918.35 ns ± 70.947 ns | **0.906** | 0.988 | 0.836 | 13744 B = 13744 B (identical in all 4) |
| Serialize JsonSrcGenString N=1000 | 205,856.22 ns ± 7,806.375 ns | 194,577.74 ns ± 14,050.485 ns | 185,039.61 ns ± 4,669.669 ns | 183,595.05 ns ± 3,940.365 ns | **0.967** | 0.992 | 0.945 | 138148 B = 138148 B (identical in all 4) |

Raw BDN reports: `results/regression/run{1..4}-{baseline|pr50}-*-report-github.md`.

## Conclusion
- Generated code is byte-identical (all 55 files), and allocations are identical for every benchmark in all four runs. So the PR cannot change the JsonSrcGen runtime behaviour of this benchmark project by construction; the timing runs corroborate rather than prove this.
- Timing, clean pair R3 (baseline) vs R4 (pr50): ratios 0.96–1.05 (all rows within ±2% except Deserialize JsonSrcGenString N=1 0.961, N=1000 1.054 and JsonSrcGenByte N=1000 0.978). Pair 1 (noisy) ranges 0.74–1.13. Averaged over both pairs the ratios range 0.84–1.08.
- Only Deserialize JsonSrcGenString (N=100: 1.011/1.128; N=1000: 1.054/1.108) is >1 in both pairs, by 1–5% in the clean pair (~5.6 µs at N=1000, ~2.5× the reported error of ~2.2 µs). The sibling Deserialize JsonSrcGenByte N=1000 goes the other way (0.978) and the generated code and allocations are identical, so this is most plausibly noise/binary-layout/JIT effect, but a ~5% slowdown on that one row cannot be fully excluded from this data; a rerun of just DeserializationBenchmark.JsonSrcGenString on a quiet machine would settle it.
- Overall: no regression is demonstrated for the generated converter (identical source, identical allocations); timing differences are within observed run-to-run noise except the single borderline row above.

## Follow-up: targeted rerun of the borderline row (DeserializationBenchmark.JsonSrcGenString)

Same binaries, same worktree, `--job medium --runtimes net10.0`, interleaved baseline/pr50 three times (17:37 to 17:55 ET). No foreign BenchmarkDotNet processes ran during any of the six runs.

| N | run 1 base / pr50 | run 2 base / pr50 | run 3 base / pr50 | ratio per pair | mean ratio | Allocated |
|---|---|---|---|---|---|---|
| 1 | 96.72 / 97.96 ns | 100.8 / 100.5 ns | 100.0 / 100.1 ns | 1.013, 0.997, 1.001 | **1.004** | 104 B = 104 B |
| 100 | 9,720 / 9,609 ns | 9,790 / 9,734 ns | 10,031 / 9,826 ns | 0.989, 0.994, 0.980 | **0.988** | 9,144 B = 9,144 B |
| 1000 | 106,208 / 105,759 ns | 109,103 / 103,994 ns | 105,590 / 113,004 ns (± 4,243) | 0.996, 0.953, 1.070 | **1.006** | 92,048 B = 92,048 B |

The pr50 build is faster in 2 of 3 pairs at N=1000 and in 3 of 3 pairs at N=100. The single slower pair (run 3, N=1000) has the largest error in the set. The earlier +5.4% was noise.

**Final conclusion: no generated-converter regression demonstrated in this harness.** The proof is the byte-identical generated source plus identical allocations; timings corroborate it. The noisy first pair ranged 0.74–1.13 per row; on the quiet machine the targeted rerun ratios were 0.95–1.07 per pair, with means 0.99–1.01. This is separate from the ASP.NET Core end-to-end results.

---

## Round 4: current branch (`1.1.1-pr50b`) vs master

### What changed in the serializer core
`JsonSrcGen.Inputs/JsonUtf8Builder.cs`: in `Append(string)` and `Append(ReadOnlySpan<char>)` the resize-branch call `ResizeBuffer(value.Length)` became `ResizeBuffer(value.Length * 3)` (a UTF-8 encoding of a UTF-16 string can need up to 3 bytes per char). Only the branch taken when the buffer is too small changed; the hot path is untouched and the generated `JsonConverter` source is unchanged.

### Method
- Local HEAD of the branch when measured: `a103398` (the task named `0d0b8ba`, which does not exist in this clone; the `JsonUtf8Builder` diff described above is present in the packed tree). Packages: `1.1.1-baseline` (master, from the earlier feed) and `1.1.1-pr50b`, packed from the working tree with `dotnet pack -c Release -p:PackageVersion=1.1.1-pr50b`. SDK 11.0.100 failed pack with MSB4018 (as before); packing with SDK 10.0.404 (scratch `global.json` in the feed directory as cwd) worked.
- Harness: CuriousBenchmarks @ 75b9bce (detached worktree outside this repo), `src/main/Benchmarks.Serializers.Json`, JsonSrcGen version set per variant in `Directory.Packages.props`, `NUGET_PACKAGES` = scratch cache, `DOTNET_ROOT` = local SDK folder.
- Each variant built `-c Release -f net10.0 -p:EmitCompilerGeneratedFiles=true` into its own output and generated-files directory. As in rounds 1–3, BDN rebuilds the benchmark project from the worktree sources at run time, so `Directory.Packages.props` was set to the run's variant right before each run.
- Benchmarks: `--filter *JsonSrcGen* --job medium --runtimes net10.0` (IterationCount=15, LaunchCount=2, WarmupCount=10; Serialization and Deserialization classes), interleaved baseline, pr50b, baseline, pr50b (R1..R4), ~13.6 min each, 2026-11-29 01:03–01:58 (local). BenchmarkDotNet 0.15.8, Windows 11 25H2, i9-13905H, .NET 10.0.15.
- Raw reports: `results/regression/round4/run{1..4}-{baseline|pr50b}-*-report-github.md`, and the sampling log `results/regression/round4/contention-runlog.txt`.

### Contention during round 4
Before each run, and every ~20 s during it, the script listed all processes whose command line mentions BenchmarkDotNet, `--benchmarkName`, `anonymousPipes`, `cb-paper`, `cb-head`, `Benchmarks.AspNetCore` or `Benchmarks.Serializers` (excluding my own process tree). Result: 0 such processes at the 4 preflight checks (no waiting needed) and in all 162 in-run samples. I did not start any build or other benchmark while these runs were going. This does **not** exclude load that has no such command line (other agents' builds, browsers, antivirus, thermal/boost behaviour); error bars in the table are the evidence of how steady the machine actually was.

### Results (mean ± BDN 99.9% error; Allocated)
Ratio = (mean of the two pr50b runs) / (mean of the two baseline runs), ± propagated error (sqrt of the summed squared run errors for each side, relative errors added in quadrature). Where |ratio − 1| is within that error, the verdict is "no measurable difference". "R2/R1 / R4/R3" are the two interleaved pairs.

| Benchmark | R1 baseline | R2 pr50b | R3 baseline | R4 pr50b | ratio pr50b/baseline | pair R2/R1 / R4/R3 | verdict | Allocated |
|---|---|---|---|---|---|---|---|---|
| Serialization JsonSrcGenByte N=1 | 82.9 ns ± 2.1 ns | 83.2 ns ± 2.1 ns | 82.7 ns ± 2.6 ns | 83.8 ns ± 1.1 ns | 1.009 ± 0.025 | 1.003 / 1.014 | no measurable difference | 96 B (identical in all 4) |
| Serialization JsonSrcGenByte N=100 | 6.69 µs ± 46.4 ns | 6.68 µs ± 104.8 ns | 6.61 µs ± 127.2 ns | 6.68 µs ± 123.2 ns | 1.004 ± 0.016 | 0.998 / 1.011 | no measurable difference | 6888 B (identical in all 4) |
| Serialization JsonSrcGenByte N=1000 | 81.93 µs ± 1.25 µs | 81.84 µs ± 1.62 µs | 82.37 µs ± 656.7 ns | 82.76 µs ± 666.9 ns | 1.002 ± 0.014 | 0.999 / 1.005 | no measurable difference | 69064 B (identical in all 4) |
| Serialization JsonSrcGenString N=1 | 63.6 ns ± 1.3 ns | 63.9 ns ± 1.0 ns | 63.0 ns ± 3.4 ns | 64.4 ns ± 1.3 ns | 1.014 ± 0.032 | 1.006 / 1.022 | no measurable difference | 152 B (identical in all 4) |
| Serialization JsonSrcGenString N=100 | 5.92 µs ± 116.3 ns | 6.06 µs ± 96.7 ns | 6.01 µs ± 87.2 ns | 5.98 µs ± 157.6 ns | 1.009 ± 0.020 | 1.024 / 0.994 | no measurable difference | 13744 B (identical in all 4) |
| Serialization JsonSrcGenString N=1000 | 208.22 µs ± 6.22 µs | 201.99 µs ± 2.27 µs | 212.29 µs ± 8.13 µs | 217.08 µs ± 2.79 µs | 0.997 ± 0.026 | 0.970 / 1.023 | no measurable difference | 138148 B (identical in all 4) |
| Deserialization JsonSrcGenByte N=1 | 109.7 ns ± 1.9 ns | 107.0 ns ± 0.9 ns | 107.9 ns ± 1.5 ns | 107.6 ns ± 1.6 ns | 0.986 ± 0.014 | 0.975 / 0.997 | no measurable difference | 104 B (identical in all 4) |
| Deserialization JsonSrcGenByte N=100 | 10.79 µs ± 235.6 ns | 10.61 µs ± 92.1 ns | 10.74 µs ± 237.1 ns | 10.76 µs ± 296.3 ns | 0.992 ± 0.021 | 0.983 / 1.002 | no measurable difference | 9144 B (identical in all 4) |
| Deserialization JsonSrcGenByte N=1000 | 116.68 µs ± 1.34 µs | 117.60 µs ± 2.25 µs | 115.88 µs ± 1.76 µs | 115.71 µs ± 1.44 µs | 1.003 ± 0.015 | 1.008 / 0.999 | no measurable difference | 92048 B (identical in all 4) |
| Deserialization JsonSrcGenString N=1 | 112.4 ns ± 2.5 ns | 119.0 ns ± 5.9 ns | 116.2 ns ± 4.4 ns | 114.6 ns ± 2.2 ns | 1.022 ± 0.036 | 1.059 / 0.986 | no measurable difference | 104 B (identical in all 4) |
| Deserialization JsonSrcGenString N=100 | 11.12 µs ± 124.1 ns | 11.38 µs ± 209.4 ns | 11.40 µs ± 325.3 ns | 11.30 µs ± 280.4 ns | 1.007 ± 0.022 | 1.023 / 0.992 | no measurable difference | 9144 B (identical in all 4) |
| Deserialization JsonSrcGenString N=1000 | 122.40 µs ± 1.33 µs | 123.77 µs ± 1.91 µs | 122.49 µs ± 1.06 µs | 122.94 µs ± 1.07 µs | 1.007 ± 0.011 | 1.011 / 1.004 | no measurable difference | 92048 B (identical in all 4) |

All 12 rows: ratio within ±2.5% and inside its error interval, so **no measurable difference** in any row; allocations identical in every row of all four runs. This is the expected outcome: only the resize branch changed, and none of these benchmarks reach it in steady state (the builder buffer is reused after the first resize).

### Emitted generated files (SHA-256, all 55 files from both variants)
Only `JsonUtf8Builder.cs` differs; the generated `JsonConverter.cs` is byte-identical.

| File (under the emitted generator folder) | baseline (master) | pr50b | |
|---|---|---|---|
| `JsonSrcGen/JsonSrcGen.JsonGenerator/CustomConverterAttribute.cs` | `A9C18169F478BA76F920FD8432DF1D3FA3EE340B7F859B9DBE2A8C438FF7B28C` | `A9C18169F478BA76F920FD8432DF1D3FA3EE340B7F859B9DBE2A8C438FF7B28C` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/GenerationOutputFolderAttribute.cs` | `2BC0684E57AEA36659CB692281047CBD8CF10A364EEC10A14921DBFC381B3405` | `2BC0684E57AEA36659CB692281047CBD8CF10A364EEC10A14921DBFC381B3405` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/ICustomConverter.cs` | `0E419F95FDA31A76D9B1E8E3A35BC01EFD01A551F80174C6ED0CB142DBE26260` | `0E419F95FDA31A76D9B1E8E3A35BC01EFD01A551F80174C6ED0CB142DBE26260` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/IJsonBuilder.cs` | `A6D9A1814DCE2F4ACA7DD75EE3DCFB144E83F1071C01B5948B4B919D9CEFBF34` | `A6D9A1814DCE2F4ACA7DD75EE3DCFB144E83F1071C01B5948B4B919D9CEFBF34` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/InvalidJsonException.cs` | `8D60F305401C9DB06A0C2A9B34EB3EFFA26F91719CC876FB6E263C6797C8B60D` | `8D60F305401C9DB06A0C2A9B34EB3EFFA26F91719CC876FB6E263C6797C8B60D` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonArrayAttribute.cs` | `10C99B314CEC515790BD2DFC88247B2F88E7B7FE280A358CDCE39ED60DD6D765` | `10C99B314CEC515790BD2DFC88247B2F88E7B7FE280A358CDCE39ED60DD6D765` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonAttribute.cs` | `12004D4DC242D0BA989212BA29A82E793AF8AABB4989D24C00681F7178E77EFE` | `12004D4DC242D0BA989212BA29A82E793AF8AABB4989D24C00681F7178E77EFE` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonConverter.cs` | `C48B7B7897EB94515CA50B6C857215C6DFE3CB995C9982698D10CE603CF6E9F9` | `C48B7B7897EB94515CA50B6C857215C6DFE3CB995C9982698D10CE603CF6E9F9` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonDictionaryAttribute.cs` | `C8DD184D4F0F0DF25897B42B3678D0961A83D416E4EC875CD31FAC0B762AAC46` | `C8DD184D4F0F0DF25897B42B3678D0961A83D416E4EC875CD31FAC0B762AAC46` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonIgnoreAttribute.cs` | `FEBF776F59D38BAD1E84F63656E1B9AF0148BE540DC2454C10B940F32B7228BB` | `FEBF776F59D38BAD1E84F63656E1B9AF0148BE540DC2454C10B940F32B7228BB` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonIgnoreNullAttribute.cs` | `94823B7E536B14E51FAA885D7F89FE5D134655B6A92632245375E0AA6AADAD43` | `94823B7E536B14E51FAA885D7F89FE5D134655B6A92632245375E0AA6AADAD43` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonListAttribute.cs` | `0B3C74BB7D6AE4AF64DAAC37A9213EDB24219BDAE6120685D177035511A3C78F` | `0B3C74BB7D6AE4AF64DAAC37A9213EDB24219BDAE6120685D177035511A3C78F` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonNameAttribute.cs` | `7FDD690F09FADC8C7C7A31E9475CEF83ECD115772B8DBE1317DB10FB5274EDB7` | `7FDD690F09FADC8C7C7A31E9475CEF83ECD115772B8DBE1317DB10FB5274EDB7` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonOptionalAttribute.cs` | `E6774C178A43FDCFE9CF9EE62B40C91F3483F5055FF31EA8BE86579D7C6065F9` | `E6774C178A43FDCFE9CF9EE62B40C91F3483F5055FF31EA8BE86579D7C6065F9` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonSpanExtensions.cs` | `280666869B43656A466022F5B3E8BA1F387BC57A99E0D086FDE701A0A4799F5E` | `280666869B43656A466022F5B3E8BA1F387BC57A99E0D086FDE701A0A4799F5E` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonStringBuilder.cs` | `EBCAB773BD99E0D5C9244CB5F6E20325868F22047571B7A4E2B54CF1302F9071` | `EBCAB773BD99E0D5C9244CB5F6E20325868F22047571B7A4E2B54CF1302F9071` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonUtf8Builder.cs` | `B80A8927CAB93421C91D7525BB40259EE48F42F6BB402BF456DEFABAD200351A` | `C213D185450EFFD619195709743F75941203F8212BE1B78BA42492FE07313947` | **DIFFERENT** |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonUtf8SpanExtensions.cs` | `04DEA2792AD7B796359A0FDC1886AEE3E6C0EA03B4A16D9AB5AF76861B2C8611` | `04DEA2792AD7B796359A0FDC1886AEE3E6C0EA03B4A16D9AB5AF76861B2C8611` | same |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonValueAttribute.cs` | `D0821ECFEA0B521FA58389C8A9EB52ACC3939979BD8308DBDED1492DD828AD94` | `D0821ECFEA0B521FA58389C8A9EB52ACC3939979BD8308DBDED1492DD828AD94` | same |
| `MemoryPack.Generator/MemoryPack.Generator.MemoryPackGenerator/Benchmarks.Serializers.Models.ComplexModel.MemoryPackFormatter.g.cs` | `7A2630DD9125807B25573C1791FB7D8A2949D3BB53B8C0074EBE7A2E4EDBE454` | `7A2630DD9125807B25573C1791FB7D8A2949D3BB53B8C0074EBE7A2E4EDBE454` | same |
| `MemoryPack.Generator/MemoryPack.Generator.MemoryPackGenerator/Benchmarks.Serializers.Models.SimpleModel.MemoryPackFormatter.g.cs` | `BBCFF9691ABB5CB3C4BB69E37BFFECC8EAAE1396787D93BFC219570576CF25A9` | `BBCFF9691ABB5CB3C4BB69E37BFFECC8EAAE1396787D93BFC219570576CF25A9` | same |
| `MessagePack.SourceGenerator/MessagePack.SourceGenerator.MessagePackGenerator/Formatters.MessagePack.GeneratedMessagePackResolver.Benchmarks.Serializers.Models.ComplexModelFormatter.g.cs` | `F99F5C3CD25560A4FB06030B1E7923AE0B14BCF0A14E55920DA22443CE41776B` | `F99F5C3CD25560A4FB06030B1E7923AE0B14BCF0A14E55920DA22443CE41776B` | same |
| `MessagePack.SourceGenerator/MessagePack.SourceGenerator.MessagePackGenerator/Formatters.MessagePack.GeneratedMessagePackResolver.Benchmarks.Serializers.Models.SimpleModelFormatter.g.cs` | `50A2A7F572F49CDB18FC8D267C991D1B39005F007DB8E16CACA6A3B11B3120B8` | `50A2A7F572F49CDB18FC8D267C991D1B39005F007DB8E16CACA6A3B11B3120B8` | same |
| `MessagePack.SourceGenerator/MessagePack.SourceGenerator.MessagePackGenerator/MessagePack.GeneratedMessagePackResolver.g.cs` | `F2DDEEAAA46B74578EDD3DF87849D60FE8FC7317E06A2D38494F39B73A0835DC` | `F2DDEEAAA46B74578EDD3DF87849D60FE8FC7317E06A2D38494F39B73A0835DC` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.Boolean.g.cs` | `B619BF1CEBF0266DDD6C1DDCA4D980D4AEBB56D57C4986771C006BC7239A1F5E` | `B619BF1CEBF0266DDD6C1DDCA4D980D4AEBB56D57C4986771C006BC7239A1F5E` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.Byte.g.cs` | `107297904BCE3EA803FA7409965E340AA01409D626EEC64E0B00D196FC0B4B02` | `107297904BCE3EA803FA7409965E340AA01409D626EEC64E0B00D196FC0B4B02` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.Char.g.cs` | `64E75DDE16749E1F99F595C9C6BB17DCBE1F2D7625E1415DACE4F9274DE7EBCB` | `64E75DDE16749E1F99F595C9C6BB17DCBE1F2D7625E1415DACE4F9274DE7EBCB` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.CharArray.g.cs` | `1DC5691D4E3ED9ABBC1DCDBD3282BB182E3F9BEE8FD18FB93FEC72767380C779` | `1DC5691D4E3ED9ABBC1DCDBD3282BB182E3F9BEE8FD18FB93FEC72767380C779` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.ComplexModel.g.cs` | `6A476E7E8501702FF4B8B80990A0D42A0172D51AE96862378C2A3FFEB33A90AC` | `6A476E7E8501702FF4B8B80990A0D42A0172D51AE96862378C2A3FFEB33A90AC` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.DateTime.g.cs` | `72B92DDE267B4B19C1D6377800E062A3078DD46CCF7C35475E6ACE0B72290E38` | `72B92DDE267B4B19C1D6377800E062A3078DD46CCF7C35475E6ACE0B72290E38` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.Double.g.cs` | `710DF43F735BBE64C744608D36AAD38A574A5EC22BDEB421FA3FE6377CF0CB47` | `710DF43F735BBE64C744608D36AAD38A574A5EC22BDEB421FA3FE6377CF0CB47` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.DoubleArray.g.cs` | `C24D8B47AAD1ACBE085327A6B9C826257C3BEEF70B6C78D53D7E388338B07FCA` | `C24D8B47AAD1ACBE085327A6B9C826257C3BEEF70B6C78D53D7E388338B07FCA` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.GetJsonTypeInfo.g.cs` | `C07B790B57DE745D37878D52E44046C2624D43748A0514300340C5223F082AAB` | `C07B790B57DE745D37878D52E44046C2624D43748A0514300340C5223F082AAB` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.ICollectionComplexModel.g.cs` | `4C39D8B45277E77AF5E1A00A5CECFC8A749A501E8DFA56003D1FA9ED2C79674A` | `4C39D8B45277E77AF5E1A00A5CECFC8A749A501E8DFA56003D1FA9ED2C79674A` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.ICollectionSimpleModel.g.cs` | `C237019AB43755D899A7E457750334F29C7CFAD95218DEDB1745448E925B6D66` | `C237019AB43755D899A7E457750334F29C7CFAD95218DEDB1745448E925B6D66` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.Int16.g.cs` | `9066BB5B895F04CE375FF46006B8612B861BCABE3FDE8AB0599C7EBFAAE6F95C` | `9066BB5B895F04CE375FF46006B8612B861BCABE3FDE8AB0599C7EBFAAE6F95C` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.Int16Array.g.cs` | `5DE4B85365B5A85EA800710CC25BBC315152E1467A610384CF4639609CF963B6` | `5DE4B85365B5A85EA800710CC25BBC315152E1467A610384CF4639609CF963B6` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.Int32.g.cs` | `01A7331E290BBC66EDD30CEF6A81B7A63F199CF8C4101B08EEC5CC81CF6F23BA` | `01A7331E290BBC66EDD30CEF6A81B7A63F199CF8C4101B08EEC5CC81CF6F23BA` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.Int32Array.g.cs` | `7A4F514DDD957A71430F23BB917DCCFF1D2B94B915E741A845E52EB0F94AFE09` | `7A4F514DDD957A71430F23BB917DCCFF1D2B94B915E741A845E52EB0F94AFE09` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.Int64.g.cs` | `529F90A3E9CCB0657C5018D572BD440258D665322DC21D19ECA1A3C2F5921ADF` | `529F90A3E9CCB0657C5018D572BD440258D665322DC21D19ECA1A3C2F5921ADF` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.Int64Array.g.cs` | `F24EC360F1678E9C08504062CAC69F7F727B0EA4FA503456A03DC4D577F6E75F` | `F24EC360F1678E9C08504062CAC69F7F727B0EA4FA503456A03DC4D577F6E75F` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.PropertyNames.g.cs` | `758C39B116557181B28697262FFAC7B414E484AF7D8754F379DB5AAC26F80674` | `758C39B116557181B28697262FFAC7B414E484AF7D8754F379DB5AAC26F80674` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.SimpleModel.g.cs` | `9FD904651F7C9A20AAC06663AAD909C2A4A22E1CCBEA6A6C1D6477973EA01106` | `9FD904651F7C9A20AAC06663AAD909C2A4A22E1CCBEA6A6C1D6477973EA01106` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.Single.g.cs` | `16A72D8E524B33FDBB7AC4530D69E70112397327EFD0C5A9139D83A66E4F0420` | `16A72D8E524B33FDBB7AC4530D69E70112397327EFD0C5A9139D83A66E4F0420` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.SingleArray.g.cs` | `360D0DCDAB88ADF2BD81A216AF583946EDB3106EDE7876190128EB48B1BCD12E` | `360D0DCDAB88ADF2BD81A216AF583946EDB3106EDE7876190128EB48B1BCD12E` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.String.g.cs` | `6E94299A850062AB8F900BF9CB4116A7FE1E2613E4B87F16621F589B91D277B0` | `6E94299A850062AB8F900BF9CB4116A7FE1E2613E4B87F16621F589B91D277B0` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.StringArray.g.cs` | `2D660E406863FCEB4F79751265FA580F8819E1E70F72FA815ABC727B63878170` | `2D660E406863FCEB4F79751265FA580F8819E1E70F72FA815ABC727B63878170` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.TimeSpan.g.cs` | `9BC1293523A3119666F59AB0CD246FFC3492E7A487A450CCD8D532D6807116AC` | `9BC1293523A3119666F59AB0CD246FFC3492E7A487A450CCD8D532D6807116AC` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.UInt16.g.cs` | `DD40C9DB3F6CF1B5069A72F9822177556BF6189CB48C22E429DCA004D3851252` | `DD40C9DB3F6CF1B5069A72F9822177556BF6189CB48C22E429DCA004D3851252` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.UInt16Array.g.cs` | `E77F88E19AD9FAABD08A288CE6BB29B0027D02A8AD6A59C6612448B8B14F2B2F` | `E77F88E19AD9FAABD08A288CE6BB29B0027D02A8AD6A59C6612448B8B14F2B2F` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.UInt32.g.cs` | `7DA378BD25B0CFCCC7A5836FE9CF1DD77FA2EFD50FCDA991B461E3ED48E6401A` | `7DA378BD25B0CFCCC7A5836FE9CF1DD77FA2EFD50FCDA991B461E3ED48E6401A` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.UInt32Array.g.cs` | `37AE3BCFBCC0F2E052294DA82D078E78898FC3F104CA373F183BC3DF8B474E31` | `37AE3BCFBCC0F2E052294DA82D078E78898FC3F104CA373F183BC3DF8B474E31` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.UInt64.g.cs` | `B98E6B6E9141E9EE3B51AE1C3377D8EA9E257873961C77CE10EE2519EEC2A7F7` | `B98E6B6E9141E9EE3B51AE1C3377D8EA9E257873961C77CE10EE2519EEC2A7F7` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.UInt64Array.g.cs` | `EB689A7D2BCFECEDD5299437BDC04C2EAA4330ABFB2D52406D192B1A8612F7F2` | `EB689A7D2BCFECEDD5299437BDC04C2EAA4330ABFB2D52406D192B1A8612F7F2` | same |
| `System.Text.Json.SourceGeneration/System.Text.Json.SourceGeneration.JsonSourceGenerator/ModelsJsonContext.g.cs` | `91E594C6F7BEE46A8CC58195BCE33F4E265C16AE90E61BFC3E7F9FA123254565` | `91E594C6F7BEE46A8CC58195BCE33F4E265C16AE90E61BFC3E7F9FA123254565` | same |

### Automated guards
- The SHA-256 of this repository's `UnitTests` emitted `JsonConverter.cs` is `9FE6BD8B892EA650C7B17F0C1B729E890790BBEB4B05073765039057D0206190`, identical on master and on this branch.
- New automated guard: `JsonSrcGen.GeneratorTests` runs the generator over a sample and compares its output with a snapshot taken from master, so a change to generated converter source fails a test rather than needing this manual hash comparison.

---

## Round 5: serializer-core changes in `23fc8cc` (SkipProperty and JsonUtf8Builder.Append) vs master

### What changed in the serializer core (all of it is injected into consumer assemblies)
- **(a) `SkipProperty`** (`JsonUtf8SpanExtensions.cs` and `JsonSpanExtensions.cs`) was rewritten to skip exactly one JSON value: it now tracks `{`/`[` depth, and inside strings it honours backslash escapes. It runs **only when the generated converter meets an unknown property**. Known-property parsing does not call it.
- **(b) `JsonUtf8Builder.Append(string)` and `Append(ReadOnlySpan<char>)`**: the resize-branch argument is now `Encoding.UTF8.GetByteCount(value)` (it was `value.Length`, and in round 4 `value.Length * 3`). Only the branch taken when the buffer is too small changed; the hot path is untouched. `AppendEscaped(string)` calls `Append(ReadOnlySpan<char>)`, so every string property serialized by the generated converter goes through the changed method.
- The generated `JsonConverter` source is unchanged (hash below).

All numbers in this round were produced on the tree at `23fc8cc` (the only uncommitted addition is the new `Benchmarks.AspNetCore/CorePaths` project) on the same laptop and toolchain as round 4 (BenchmarkDotNet 0.15.8, Windows 11 25H2, i9-13905H, .NET 10.0.15; SDK 11.0.100 for builds).

### Part 1: CuriousBenchmarks A/B (same method as round 4)
- Packages: `1.1.1-baseline` (master) and `1.1.1-pr50c` (packed from `23fc8cc` with `dotnet pack -c Release -p:PackageVersion=1.1.1-pr50c`, cwd = the feed directory with the `global.json` pinned to SDK 10.0.404; SDK 11 pack fails with MSB4018 as before).
- Harness: CuriousBenchmarks @ 75b9bce (detached worktree), `src/main/Benchmarks.Serializers.Json`, `Directory.Packages.props` set per variant before each run, scratch NuGet cache. Both variants built `-c Release -f net10.0 -p:EmitCompilerGeneratedFiles=true`.
- Benchmarks: `--filter *JsonSrcGen* --job medium --runtimes net10.0` (Serialization and Deserialization classes; IterationCount=15, LaunchCount=2, WarmupCount=10), interleaved baseline, pr50c, baseline, pr50c (R1..R4), 03:40–04:36 local on 2026-11-29, 14–15 min each.
- Raw reports: `results/regression/round5/ab-run{1..4}-{baseline|pr50c}-*-report-github.md`.

#### Emitted generated files (SHA-256)
All 55 files emitted by the generators were hashed in each variant: 52 identical, 3 different. The three differing files are exactly the expected ones; the generated `JsonConverter.cs` is byte-identical (C48B7B7897EB94515CA50B6C857215C6DFE3CB995C9982698D10CE603CF6E9F9). Full lists: `results/regression/round5/emitted-hashes-{baseline,pr50c}.txt`.

| File | baseline (master) | pr50c |
|---|---|---|
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonSpanExtensions.cs` | `280666869B43656A466022F5B3E8BA1F387BC57A99E0D086FDE701A0A4799F5E` | `0771607954E461A9EBC181EF4FF388D01A4C36A63E6C88BBC8CEA8ABB9ED832F` |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonUtf8Builder.cs` | `B80A8927CAB93421C91D7525BB40259EE48F42F6BB402BF456DEFABAD200351A` | `EFD09FA3D7E70628712D004E445FA93B04E07868C5E031BC5F6DEF8BF249A14E` |
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonUtf8SpanExtensions.cs` | `04DEA2792AD7B796359A0FDC1886AEE3E6C0EA03B4A16D9AB5AF76861B2C8611` | `DBE6156F3644028D60399659B643A26971470FC0EEC54A17AA8A9C5B8491D8E5` |

#### Contention during Part 1
Before each run and every ~20 s during it, the script listed processes named dotnet/Benchmark*/Curious* whose command line mentions `cb-paper`, `cb-head`, BenchmarkDotNet, `--benchmarkName`, `anonymousPipes`, `Benchmarks.AspNetCore` or `Benchmarks.Serializers` (own process tree excluded). Result: 0 foreign at the 4 preflight checks (no waiting) and in all 165 in-run samples. (A first launch of this script falsely matched the harness's own `node.exe` tool runner, whose command line contained the search words; it waited, was stopped and relaunched with the process-name filter above before any benchmark started. No benchmark data came from it.) As in round 4, this does not exclude load without such a command line; the error bars are the evidence of steadiness. Log: `results/regression/round5/contention-ab-runlog.txt`.

#### Results (mean ± BDN 99.9% error; Allocated)
Ratio = (mean of the two pr50c runs) / (mean of the two baseline runs), ± propagated error. Where |ratio − 1| is within that error the verdict is "no measurable difference".

| Benchmark | R1 baseline | R2 pr50c | R3 baseline | R4 pr50c | ratio pr50c/baseline | pair R2/R1 / R4/R3 | verdict | Allocated |
|---|---|---|---|---|---|---|---|---|
| Serialization JsonSrcGenByte N=1 | 83.1 ns ± 1.2 ns | 82.1 ns ± 3.5 ns | 83.0 ns ± 1.2 ns | 81.7 ns ± 1.7 ns | 0.986 ± 0.026 | 0.988 / 0.984 | no measurable difference | 96 B (identical in all 4) |
| Serialization JsonSrcGenByte N=100 | 6.71 µs ± 73.5 ns | 6.69 µs ± 103.4 ns | 6.59 µs ± 56.7 ns | 6.62 µs ± 168.7 ns | 1.001 ± 0.016 | 0.998 / 1.004 | no measurable difference | 6888 B (identical in all 4) |
| Serialization JsonSrcGenByte N=1000 | 83.21 µs ± 2.50 µs | 81.73 µs ± 802.2 ns | 82.69 µs ± 450.7 ns | 82.04 µs ± 1.53 µs | 0.987 ± 0.018 | 0.982 / 0.992 | no measurable difference | 69064 B (identical in all 4) |
| Serialization JsonSrcGenString N=1 | 63.8 ns ± 1.3 ns | 63.5 ns ± 1.3 ns | 63.5 ns ± 1.3 ns | 64.0 ns ± 1.1 ns | 1.001 ± 0.020 | 0.995 / 1.008 | no measurable difference | 152 B (identical in all 4) |
| Serialization JsonSrcGenString N=100 | 5.88 µs ± 137.2 ns | 5.98 µs ± 172.8 ns | 5.91 µs ± 98.1 ns | 5.94 µs ± 114.8 ns | 1.010 ± 0.023 | 1.016 / 1.004 | no measurable difference | 13744 B (identical in all 4) |
| Serialization JsonSrcGenString N=1000 | 221.22 µs ± 2.91 µs | 217.54 µs ± 1.75 µs | 212.44 µs ± 5.31 µs | 212.38 µs ± 6.09 µs | 0.991 ± 0.020 | 0.983 / 1.000 | no measurable difference | 138148 B (identical in all 4) |
| Deserialization JsonSrcGenByte N=1 | 110.4 ns ± 3.4 ns | 109.0 ns ± 1.8 ns | 104.9 ns ± 3.6 ns | 112.4 ns ± 2.3 ns | 1.028 ± 0.027 | 0.987 / 1.071 | slower 2.8% | 104 B (identical in all 4) |
| Deserialization JsonSrcGenByte N=100 | 10.81 µs ± 180.4 ns | 10.84 µs ± 235.1 ns | 10.62 µs ± 155.3 ns | 10.57 µs ± 287.9 ns | 0.999 ± 0.021 | 1.003 / 0.995 | no measurable difference | 9144 B (identical in all 4) |
| Deserialization JsonSrcGenByte N=1000 | 117.94 µs ± 1.44 µs | 117.01 µs ± 2.77 µs | 115.64 µs ± 1.08 µs | 117.26 µs ± 2.19 µs | 1.003 ± 0.017 | 0.992 / 1.014 | no measurable difference | 92048 B (identical in all 4) |
| Deserialization JsonSrcGenString N=1 | 116.8 ns ± 1.9 ns | 112.5 ns ± 1.2 ns | 117.0 ns ± 1.5 ns | 120.6 ns ± 4.6 ns | 0.997 ± 0.023 | 0.963 / 1.031 | no measurable difference | 104 B (identical in all 4) |
| Deserialization JsonSrcGenString N=100 | 11.18 µs ± 149.6 ns | 10.91 µs ± 319.9 ns | 11.10 µs ± 160.3 ns | 11.14 µs ± 188.5 ns | 0.990 ± 0.019 | 0.976 / 1.004 | no measurable difference | 9144 B (identical in all 4) |
| Deserialization JsonSrcGenString N=1000 | 123.20 µs ± 1.91 µs | 121.71 µs ± 1.28 µs | 122.98 µs ± 1.54 µs | 120.76 µs ± 1.16 µs | 0.985 ± 0.012 | 0.988 / 0.982 | faster 1.5% | 92048 B (identical in all 4) |

**Reading:** 11 of 12 rows show no measurable difference (ratios 0.985–1.010, allocations identical in all four runs for every row). One row, Deserialization JsonSrcGenByte N=1, is 1.028 ± 0.027 (just outside its interval): its two baseline runs differ from each other by 5% (110.4 vs 104.9 ns), the two pair ratios disagree (0.987 and 1.071), and the identical-source rows beside it (JsonSrcGenString N=1, 0.997) show nothing, so this is run-to-run noise rather than a measured effect; I cannot prove it from this data. This benchmark project never serializes a non-ASCII string or meets an unknown property, so by construction it exercises neither changed path; the A/B shows that the rest of the serializer core did not move.

### Part 2: targeted micro-benchmarks of the changed paths (`Benchmarks.AspNetCore/CorePaths`)
A separate small console project ([CorePaths/](CorePaths/)) calling the generated `JsonConverter` directly. It was built twice from a scratch copy of the same sources: once against the **master generator** (`JsonSrcGenProjectPath=C:\repos\.local\jsg50-master\JsonSrcGen\JsonSrcGen.csproj`) and once against the **branch generator** (`C:\repos\JsonSrcGen\JsonSrcGen\JsonSrcGen.csproj`). The environment variable is inherited by BenchmarkDotNet's rebuild, and the stack traces in the master run show `...jsg50-cp-master\...\JsonUtf8Builder.cs`, i.e. the generator under test.

Classes (all `[MediumRunJob]`, `[MemoryDiagnoser]`):
- `CoreDeserialize`: `FromJson` for UTF-8 and string input, Size = Small (1 object) / Large (array of 1000 objects, `List<Rec>`), JSON with only known properties (control) or with one extra property placed between `Id` and `Name`: **Scalar** `12345`; **EscapedString** `"he said \"hi, there\" {x} [y]"`; **IntArray** `[1,2,3,4,5]`; **ObjectArray** `[{"a":1,"b":"x"},{"a":2,"b":"y"}]`; **NestedObject** `{"a":{"b":[1,2]},"c":"d"}`.
- `CoreSerialize`: `ToJsonUtf8` of a model with three long strings per object, ASCII vs Cyrillic (2 bytes per char), Small/Large. **`ToJsonUtf8_Steady`** is steady state (thread-static builder already grown). **`ToJsonUtf8_FirstCallOnFreshThread`** is the cold case: a new thread per operation so the thread-static builder starts at its initial 5-byte buffer (thread start/join, about 1.4 ms of the ~1.5 ms Small figure, is included identically in both variants, so only the ratio and the throws/doesn't-throw outcome are meaningful there).
- `BuilderAppend`: the changed method itself. `Cold_AppendString` / `Cold_AppendSpan` create a new `JsonUtf8Builder` per operation (possible because the builder is a public injected type); `Warm_AppendString` reuses a primed builder.
- Sizes: Small = 1 string / 1 object, Large = 1000.

Runs: MediumRun, interleaved master, branch, master, branch (R1..R4), 2026-11-29. The full class set took 04:37–08:22 local (48, 71, 46 and 60 min per run); because the Cyrillic steady-state cases cannot run on master with a cold builder (below), they were repeated after priming the builder with ASCII (batch `cpb`, 08:24–09:04); the Steady serialize cases were then repeated twice more (`cpc`: master, branch, master, branch, 09:04–09:25; `cpd`: reversed order branch, master, branch, master, 09:25–09:45) because the first repeats were noisy. Raw reports: `results/regression/round5/corepaths-*`.

#### Contention during Part 2
Same sampling as Part 1 (also matching `CorePaths`). Preflight: 0 foreign processes before each of the 16 runs (no waiting). In-run samples: 893 in total (660 + 118 + 57 + 58); 7 of them listed one process, and in all 7 it was this suite's own BenchmarkDotNet child (`dotnet CorePaths-MediumRun-1.dll --anonymousPipes ...`), which the process-tree walk missed when the child was spawned between two enumerations; none named a `cb-paper`/`cb-head`/other-suite process. So no other BenchmarkDotNet process was seen, but as the steady-state repeats show, the machine had substantial non-BDN load for part of the session (the same master code ran 2x slower in batch `cpd`), which this check cannot see. Logs: `results/regression/round5/contention-corepaths-*.txt`.

#### Correctness per variant (`CorePaths.exe --verify`; known fields must equal the expected values after skipping the unknown property)
Master generator:
```
== Deserialize correctness (known fields must equal expected after skipping the unknown property) ==
Small_1     None_Control   utf8: OK   string: OK
Small_1     Scalar         utf8: OK   string: OK
Small_1     EscapedString  utf8: WRONG (item 0: Id=0 Name=null Price=0.5 Active=True)   string: WRONG (item 0: Id=0 Name=null Price=0.5 Active=True)
Small_1     IntArray       utf8: OK   string: OK
Small_1     ObjectArray    utf8: WRONG (item 0: Id=0 Name=null Price=0 Active=False)   string: WRONG (item 0: Id=0 Name=null Price=0 Active=False)
Small_1     NestedObject   utf8: OK   string: OK
Large_1000  None_Control   utf8: OK   string: OK
Large_1000  Scalar         utf8: OK   string: OK
Large_1000  EscapedString  utf8: WRONG (item 0: Id=0 Name=null Price=0.5 Active=True)   string: WRONG (item 0: Id=0 Name=null Price=0.5 Active=True)
Large_1000  IntArray       utf8: OK   string: OK
Large_1000  ObjectArray    utf8: WRONG (count 1 != 1000)   string: WRONG (count 1 != 1000)
Large_1000  NestedObject   utf8: OK   string: OK
== ToJsonUtf8 round-trip (UTF-8 bytes decode to the same strings) ==
Ascii: OK (248451 bytes)
Cyrillic: OK (408451 bytes)
```
Branch generator:
```
== Deserialize correctness (known fields must equal expected after skipping the unknown property) ==
Small_1     None_Control   utf8: OK   string: OK
Small_1     Scalar         utf8: OK   string: OK
Small_1     EscapedString  utf8: OK   string: OK
Small_1     IntArray       utf8: OK   string: OK
Small_1     ObjectArray    utf8: OK   string: OK
Small_1     NestedObject   utf8: OK   string: OK
Large_1000  None_Control   utf8: OK   string: OK
Large_1000  Scalar         utf8: OK   string: OK
Large_1000  EscapedString  utf8: OK   string: OK
Large_1000  IntArray       utf8: OK   string: OK
Large_1000  ObjectArray    utf8: OK   string: OK
Large_1000  NestedObject   utf8: OK   string: OK
== ToJsonUtf8 round-trip (UTF-8 bytes decode to the same strings) ==
Ascii: OK (248451 bytes)
Cyrillic: OK (408451 bytes)
```
- **EscapedString and ObjectArray are wrong on master**, for both UTF-8 and string input: `Name` is lost (null, and for ObjectArray `Price`/`Active` too), and for the Large ObjectArray input master returns **1 element instead of 1000** (the array of objects ends the parse early). Each of these also allocates less on master (0 B vs 48 B / 112,520 B), because it does less work on wrong results; their timings are **not like-for-like**.
- Master happens to give correct known fields for the Scalar, IntArray and NestedObject cases here (for IntArray the fragments left after the first comma are consumed as junk properties); the branch gives correct results for all 12 cases, in both input types.
- The master "ToJsonUtf8 round-trip OK" line for Cyrillic is order luck: `--verify` serializes ASCII first, which grows the thread-static builder, so the later Cyrillic call never starts from a small buffer. A cold builder on master throws, see next.

#### The cold-builder failure on master (the bug fixed by the builder change)
On master, the first long non-ASCII string appended to a small (cold) builder throws: `System.ArgumentException: The output byte buffer is too small to contain the encoded data, encoding codepage '65001' ... (Parameter 'bytes')` from `JsonUtf8Builder.Append(ReadOnlySpan<char>)` via `AppendEscaped(String)` and the generated `ToJson(TextRec, JsonUtf8Builder)`. In the benchmark this made **every Cyrillic cold case unmeasurable on master** (`BuilderAppend.Cold_*`, `CoreSerialize.ToJsonUtf8_FirstCallOnFreshThread`; "NA (throws)" below, in all runs) while the branch completes them (Cyrillic Small 3,744 B, Large 200,410 B allocated by the builder alone). This is a correctness fix, not a performance change; the cold ASCII cases work on both.

#### Results
Ratio = (mean of the two branch runs) / (mean of the two master runs), ± propagated error. "source" says whether the row comes from the full interleaved run (`full`) or from the repeat after priming the builder (`rerun`). Rows where master gives wrong results or throws are marked in the verdict column; their ratios are not a performance comparison.

| Class | Method | Size | Extra/Text | R1 master | R2 branch | R3 master | R4 branch | ratio branch/master | pair R2/R1 / R4/R3 | verdict | Allocated master / branch | source |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| BuilderAppend | Cold_AppendString | Small_1 | Ascii | 986.5 ns ± 30.9 ns | 996.5 ns ± 21.7 ns | 995.0 ns ± 24.1 ns | 1.02 µs ± 18.2 ns | 1.015 ± 0.025 | 1.010 / 1.020 | no measurable difference | 3704 B / 3704 B | full |
| BuilderAppend | Cold_AppendSpan | Small_1 | Ascii | 994.8 ns ± 29.4 ns | 988.0 ns ± 28.0 ns | 984.1 ns ± 26.8 ns | 974.5 ns ± 19.0 ns | 0.992 ± 0.026 | 0.993 / 0.990 | no measurable difference | 3704 B / 3704 B | full |
| BuilderAppend | Warm_AppendString | Small_1 | Ascii | 18.1 ns ± 4.1 ns | 13.0 ns ± 0.2 ns | 14.3 ns ± 0.9 ns | 13.7 ns ± 0.9 ns | 0.820 ± 0.109 | 0.716 / 0.952 | faster 18.0% | 0 B / 0 B | rerun |
| BuilderAppend | Cold_AppendString | Small_1 | Cyrillic | NA (throws) | 1.05 µs ± 20.8 ns | NA (throws) | 1.03 µs ± 51.6 ns | n/a | n/a | master throws ArgumentException; branch works | NA / 3744 B | full |
| BuilderAppend | Cold_AppendSpan | Small_1 | Cyrillic | NA (throws) | 1.08 µs ± 20.2 ns | NA (throws) | 1.05 µs ± 29.4 ns | n/a | n/a | master throws ArgumentException; branch works | NA / 3744 B | full |
| BuilderAppend | Warm_AppendString | Small_1 | Cyrillic | 50.4 ns ± 2.0 ns | 49.1 ns ± 1.4 ns | 49.3 ns ± 0.9 ns | 52.9 ns ± 6.7 ns | 1.024 ± 0.072 | 0.975 / 1.073 | no measurable difference | 0 B / 0 B | rerun |
| BuilderAppend | Cold_AppendString | Large_1000 | Ascii | 22.72 µs ± 376.0 ns | 22.24 µs ± 701.9 ns | 22.82 µs ± 338.5 ns | 22.92 µs ± 517.0 ns | 0.992 ± 0.022 | 0.979 / 1.005 | no measurable difference | 118520 B / 118520 B | full |
| BuilderAppend | Cold_AppendSpan | Large_1000 | Ascii | 22.44 µs ± 636.3 ns | 23.19 µs ± 642.6 ns | 22.86 µs ± 494.5 ns | 22.75 µs ± 517.5 ns | 1.014 ± 0.026 | 1.033 / 0.995 | no measurable difference | 118520 B / 118520 B | full |
| BuilderAppend | Warm_AppendString | Large_1000 | Ascii | 12.77 µs ± 223.0 ns | 12.55 µs ± 127.9 ns | 12.68 µs ± 160.9 ns | 13.88 µs ± 1.27 µs | 1.039 ± 0.051 | 0.983 / 1.095 | no measurable difference | 0 B / 0 B | rerun |
| BuilderAppend | Cold_AppendString | Large_1000 | Cyrillic | NA (throws) | 129.32 µs ± 1.48 µs | NA (throws) | 127.38 µs ± 1.65 µs | n/a | n/a | master throws ArgumentException; branch works | NA / 200410 B | full |
| BuilderAppend | Cold_AppendSpan | Large_1000 | Cyrillic | NA (throws) | 131.04 µs ± 1.31 µs | NA (throws) | 128.93 µs ± 1.94 µs | n/a | n/a | master throws ArgumentException; branch works | NA / 200410 B | full |
| BuilderAppend | Warm_AppendString | Large_1000 | Cyrillic | 48.66 µs ± 639.4 ns | 48.63 µs ± 593.1 ns | 54.13 µs ± 2.60 µs | 53.41 µs ± 4.60 µs | 0.993 ± 0.052 | 0.999 / 0.987 | no measurable difference | 0 B / 0 B | rerun |
| CoreDeserialize | Utf8 | Small_1 | None_Control | 94.4 ns ± 1.2 ns | 96.7 ns ± 2.4 ns | 94.7 ns ± 0.7 ns | 95.5 ns ± 1.6 ns | 1.017 ± 0.017 | 1.025 / 1.009 | no measurable difference | 48 B / 48 B | full |
| CoreDeserialize | String | Small_1 | None_Control | 91.8 ns ± 2.8 ns | 87.7 ns ± 1.9 ns | 89.3 ns ± 1.3 ns | 91.5 ns ± 2.3 ns | 0.989 ± 0.024 | 0.955 / 1.024 | no measurable difference | 48 B / 48 B | full |
| CoreDeserialize | Utf8 | Small_1 | Scalar | 108.3 ns ± 1.3 ns | 110.6 ns ± 4.7 ns | 106.8 ns ± 2.0 ns | 111.2 ns ± 2.8 ns | 1.031 ± 0.028 | 1.021 / 1.041 | slower 3.1% | 48 B / 48 B | full |
| CoreDeserialize | String | Small_1 | Scalar | 106.8 ns ± 3.7 ns | 108.4 ns ± 2.0 ns | 103.8 ns ± 1.9 ns | 107.9 ns ± 3.1 ns | 1.027 ± 0.027 | 1.015 / 1.039 | slower 2.7% | 48 B / 48 B | full |
| CoreDeserialize | Utf8 | Small_1 | EscapedString | 111.8 ns ± 2.7 ns | 132.7 ns ± 0.9 ns | 106.3 ns ± 0.9 ns | 132.4 ns ± 1.5 ns | 1.216 ± 0.018 | 1.187 / 1.246 | slower 21.6% | 0 B / 48 B | full |
| CoreDeserialize | String | Small_1 | EscapedString | 116.6 ns ± 4.5 ns | 129.1 ns ± 1.4 ns | 114.2 ns ± 2.6 ns | 136.4 ns ± 12.1 ns | 1.151 ± 0.059 | 1.107 / 1.195 | slower 15.1% | 0 B / 48 B | full |
| CoreDeserialize | Utf8 | Small_1 | IntArray | 113.3 ns ± 2.0 ns | 118.6 ns ± 2.9 ns | 113.8 ns ± 0.9 ns | 120.9 ns ± 2.2 ns | 1.054 ± 0.019 | 1.046 / 1.062 | slower 5.4% | 48 B / 48 B | full |
| CoreDeserialize | String | Small_1 | IntArray | 113.6 ns ± 1.3 ns | 117.7 ns ± 1.6 ns | 115.5 ns ± 4.8 ns | 115.5 ns ± 3.5 ns | 1.018 ± 0.028 | 1.036 / 1.000 | no measurable difference | 48 B / 48 B | full |
| CoreDeserialize | Utf8 | Small_1 | ObjectArray | 66.7 ns ± 1.6 ns | 166.0 ns ± 1.2 ns | 60.6 ns ± 1.0 ns | 161.9 ns ± 3.0 ns | 2.575 ± 0.046 | 2.487 / 2.671 | slower 157.5% | 0 B / 48 B | full |
| CoreDeserialize | String | Small_1 | ObjectArray | 62.9 ns ± 1.5 ns | 161.5 ns ± 3.9 ns | 65.2 ns ± 2.4 ns | 162.8 ns ± 2.5 ns | 2.530 ± 0.066 | 2.566 / 2.496 | slower 153.0% | 0 B / 48 B | full |
| CoreDeserialize | Utf8 | Small_1 | NestedObject | 132.7 ns ± 1.5 ns | 139.1 ns ± 2.8 ns | 130.3 ns ± 3.5 ns | 150.2 ns ± 1.8 ns | 1.100 ± 0.020 | 1.049 / 1.152 | slower 10.0% | 48 B / 48 B | full |
| CoreDeserialize | String | Small_1 | NestedObject | 130.4 ns ± 1.1 ns | 144.0 ns ± 3.9 ns | 128.9 ns ± 1.5 ns | 147.7 ns ± 4.3 ns | 1.125 ± 0.024 | 1.104 / 1.146 | slower 12.5% | 48 B / 48 B | full |
| CoreDeserialize | Utf8 | Large_1000 | None_Control | 120.67 µs ± 6.62 µs | 121.42 µs ± 2.96 µs | 121.67 µs ± 1.15 µs | 124.07 µs ± 4.08 µs | 1.013 ± 0.035 | 1.006 / 1.020 | no measurable difference | 112520 B / 112520 B | full |
| CoreDeserialize | String | Large_1000 | None_Control | 116.65 µs ± 4.18 µs | 117.55 µs ± 1.69 µs | 116.51 µs ± 1.41 µs | 115.60 µs ± 3.62 µs | 1.000 ± 0.026 | 1.008 / 0.992 | no measurable difference | 112520 B / 112520 B | full |
| CoreDeserialize | Utf8 | Large_1000 | Scalar | 136.37 µs ± 2.00 µs | 141.41 µs ± 5.30 µs | 135.60 µs ± 3.34 µs | 140.70 µs ± 3.69 µs | 1.037 ± 0.028 | 1.037 / 1.038 | slower 3.7% | 112520 B / 112520 B | full |
| CoreDeserialize | String | Large_1000 | Scalar | 131.73 µs ± 2.15 µs | 135.22 µs ± 1.53 µs | 130.34 µs ± 1.23 µs | 136.66 µs ± 2.96 µs | 1.037 ± 0.016 | 1.026 / 1.048 | slower 3.7% | 112520 B / 112520 B | full |
| CoreDeserialize | Utf8 | Large_1000 | EscapedString | 130.61 µs ± 4.40 µs | 158.86 µs ± 6.58 µs | 133.94 µs ± 4.05 µs | 160.62 µs ± 4.40 µs | 1.208 ± 0.041 | 1.216 / 1.199 | slower 20.8% | 56600 B / 112520 B | full |
| CoreDeserialize | String | Large_1000 | EscapedString | 135.67 µs ± 3.70 µs | 145.29 µs ± 2.05 µs | 131.90 µs ± 3.81 µs | 149.89 µs ± 2.31 µs | 1.103 ± 0.025 | 1.071 / 1.136 | slower 10.3% | 56600 B / 112520 B | full |
| CoreDeserialize | Utf8 | Large_1000 | IntArray | 143.97 µs ± 1.54 µs | 145.43 µs ± 1.81 µs | 138.69 µs ± 4.84 µs | 149.30 µs ± 3.44 µs | 1.043 ± 0.023 | 1.010 / 1.077 | slower 4.3% | 112520 B / 112520 B | full |
| CoreDeserialize | String | Large_1000 | IntArray | 132.94 µs ± 844.4 ns | 134.18 µs ± 1.77 µs | 130.52 µs ± 1.80 µs | 161.13 µs ± 15.91 µs | 1.121 ± 0.061 | 1.009 / 1.235 | slower 12.1% | 112520 B / 112520 B | full |
| CoreDeserialize | Utf8 | Large_1000 | ObjectArray | 98.0 ns ± 1.5 ns | 180.46 µs ± 3.10 µs | 96.7 ns ± 1.6 ns | 224.00 µs ± 21.03 µs | 2077.282 ± 111.653 | 1841.465 / 2316.244 | slower 207628.2% | 128 B / 112520 B | full |
| CoreDeserialize | String | Large_1000 | ObjectArray | 104.3 ns ± 1.8 ns | 181.42 µs ± 2.45 µs | 102.0 ns ± 1.9 ns | 183.38 µs ± 17.91 µs | 1768.442 ± 90.403 | 1740.193 / 1797.305 | slower 176744.2% | 128 B / 112520 B | full |
| CoreDeserialize | Utf8 | Large_1000 | NestedObject | 153.91 µs ± 2.18 µs | 168.97 µs ± 2.40 µs | 151.82 µs ± 2.59 µs | 189.44 µs ± 15.79 µs | 1.172 ± 0.054 | 1.098 / 1.248 | slower 17.2% | 112520 B / 112520 B | full |
| CoreDeserialize | String | Large_1000 | NestedObject | 149.34 µs ± 3.21 µs | 162.37 µs ± 3.97 µs | 149.88 µs ± 3.71 µs | 201.68 µs ± 23.24 µs | 1.217 ± 0.081 | 1.087 / 1.346 | slower 21.7% | 112520 B / 112520 B | full |
| CoreSerialize | ToJsonUtf8_Steady | Small_1 | Ascii | 203.3 ns ± 2.2 ns | 202.0 ns ± 2.5 ns | 205.8 ns ± 4.1 ns | 223.0 ns ± 15.3 ns | 1.039 ± 0.040 | 0.994 / 1.084 | no measurable difference | 0 B / 0 B | rerun |
| CoreSerialize | ToJsonUtf8_FirstCallOnFreshThread | Small_1 | Ascii | 1.544 ms ± 93.81 µs | 1.565 ms ± 63.85 µs | 1.371 ms ± 51.37 µs | 521.84 µs ± 188.55 µs | 0.716 ± 0.073 | 1.013 / 0.381 | faster 28.4% | 5080 B / 5080 B | full |
| CoreSerialize | ToJsonUtf8_Steady | Small_1 | Cyrillic | 330.6 ns ± 3.3 ns | 329.4 ns ± 2.8 ns | 330.9 ns ± 4.8 ns | 338.8 ns ± 17.7 ns | 1.010 ± 0.029 | 0.996 / 1.024 | no measurable difference | 0 B / 0 B | rerun |
| CoreSerialize | ToJsonUtf8_FirstCallOnFreshThread | Small_1 | Cyrillic | NA (throws) | 1.520 ms ± 62.14 µs | NA (throws) | 1.658 ms ± 226.98 µs | n/a | n/a | master throws ArgumentException; branch works | NA / 5680 B | full |
| CoreSerialize | ToJsonUtf8_Steady | Large_1000 | Ascii | 258.88 µs ± 3.12 µs | 259.70 µs ± 4.29 µs | 257.62 µs ± 4.42 µs | 309.30 µs ± 22.79 µs | 1.102 ± 0.046 | 1.003 / 1.201 | slower 10.2% | 0 B / 0 B | rerun |
| CoreSerialize | ToJsonUtf8_FirstCallOnFreshThread | Large_1000 | Ascii | 2.414 ms ± 66.24 µs | 2.422 ms ± 114.71 µs | 2.265 ms ± 51.90 µs | 2.220 ms ± 427.88 µs | 0.992 ± 0.096 | 1.004 / 0.980 | no measurable difference | 520423 B / 520423 B | full |
| CoreSerialize | ToJsonUtf8_Steady | Large_1000 | Cyrillic | 375.64 µs ± 5.11 µs | 384.37 µs ± 9.46 µs | 382.99 µs ± 3.66 µs | 468.88 µs ± 54.83 µs | 1.125 ± 0.074 | 1.023 / 1.224 | slower 12.5% | 0 B / 0 B | rerun |
| CoreSerialize | ToJsonUtf8_FirstCallOnFreshThread | Large_1000 | Cyrillic | NA (throws) | 2.824 ms ± 82.58 µs | NA (throws) | 2.060 ms ± 348.26 µs | n/a | n/a | master throws ArgumentException; branch works | NA / 848098 B | full |

#### Steady-state ToJsonUtf8 repeats (noise check)
These cases never reach the changed code in steady state (the resize branch is not taken, 0 B allocated in both variants) and the compiled steady path is the same source, so the branch/master ratio should be 1.0. Ratios by batch (branch / master, ± propagated error):

| Case | batch cpb (M,B,M,B) | batch cpc (M,B,M,B) | batch cpd (B,M,B,M) |
|---|---|---|---|
| Small / Ascii | 1.039 ± 0.040 | 1.326 ± 0.136 | 0.967 ± 0.077 |
| Small / Cyrillic | 1.010 ± 0.029 | 1.372 ± 0.101 | 0.969 ± 0.064 |
| Large / Ascii | 1.102 ± 0.046 | 1.770 ± 0.102 | 1.201 ± 0.100 |
| Large / Cyrillic | 1.125 ± 0.074 | 1.200 ± 0.108 | 1.032 ± 0.100 |

The spread is machine noise, not an effect of the change: the same master code measured 203 ns in batch cpb, 211–221 ns in cpc and 274–423 ns in cpd (Small / Ascii), the branch moved similarly, and the sign of the ratio flips with run order (the second-run position was slower in cpc and in the early part of cpd). Batches cpc and cpd were run while the machine was visibly busier than during the A/B runs (BDN errors of 10–25% on single rows). I could **not** obtain a quiet-machine steady-state measurement in this session, so for steady-state serialization the honest statement is: no regression is demonstrated, and the data cannot bound a real effect tighter than about ±20%. The structural argument (identical steady-state source and allocation) is what supports "no change", not these timings.

#### Findings
- **Known properties only (control):** no measurable difference on all four control rows (Small 1.017 ± 0.017 and 0.989 ± 0.024; Large 1.013 ± 0.035 and 1.000 ± 0.026; identical allocations 48 B / 112,520 B). The rewritten SkipProperty is not called here, as expected.
- **Unknown property, scalar:** 1.027–1.037 (about +2 to +5 ns per unknown scalar on Small, +3.5 to +6 µs per 1000 objects), outside the error bars in all four rows. This is the per-character cost of the new in-string/escape checks on the unknown path. It applies only to requests that carry unknown properties.
- **Unknown property, IntArray:** 1.054 ± 0.019 / 1.018 ± 0.028 (Small utf8 / string), 1.043 ± 0.023 / 1.121 ± 0.061 (Large; the string row's last run had a ±10% error). Master happened to be correct here, so this is a like-for-like cost of about +4 to +7 ns (Small) per unknown array of 5 ints.
- **Unknown property, NestedObject:** 1.100 ± 0.020 / 1.125 ± 0.024 (Small), 1.172 ± 0.054 / 1.217 ± 0.081 (Large; one run was noisy). Also like-for-like (master correct, same allocation).
- **EscapedString / ObjectArray:** branch is 1.15–1.22x slower (Small) and 1.10–1.21x (Large) for EscapedString, and ~2.5x (Small) for ObjectArray, but master is **wrong** there (loses data; Large ObjectArray returns 1 of 1000 objects in about 100 ns), so these are the cost of being correct, not a regression.
- **Builder, ASCII and warm paths:** BuilderAppend Cold ASCII 0.992–1.015 (no measurable difference, 3,704 B / 118,520 B in both); Warm (steady) ASCII/Cyrillic 0.82 ± 0.11 for Small ASCII (≈13 ns in the branch, 14–18 ns on master, error ±4 ns in one master run) and 0.993–1.039 elsewhere: no measurable difference or noise-level. Cold Cyrillic: master throws, branch works.
- **Cold first call on a fresh thread, ASCII:** 0.716 ± 0.073 (Small, driven by one run: 521.8 µs ± 188.6 µs vs ~1.4–1.6 ms in the others, i.e. thread start jitter) and 0.992 ± 0.096 (Large); allocation identical (5,080 B / 520,423 B).

### Verdict (Round 5)
- Part 1: the CuriousBenchmarks A/B shows no measurable difference in 11 of 12 rows; the 12th (1.028 ± 0.027) is within observed run-to-run noise. Allocations are identical in every row. The emitted generated source differs only in `JsonUtf8Builder.cs`, `JsonUtf8SpanExtensions.cs`, `JsonSpanExtensions.cs`; the generated converter is byte-identical.
- Part 2: no regression for requests with only known properties. The changed paths cost something only for **unknown properties** (+3% scalar, +2–12% int array, +10–22% nested object per unknown property, roughly +2 to +20 ns each on Small) and in return are **correct** where master was not (escaped strings, arrays of objects: data loss on master). The builder change is not measurably different when the builder is warm and fixes an `ArgumentException` on a cold builder with multibyte strings.
- Not established: a tight bound on the steady-state `ToJsonUtf8` timings in this session (see the noise paragraph above); the structural argument (unchanged source and zero allocation on that path) is the evidence there.

