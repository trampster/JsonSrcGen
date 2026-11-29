> **Status:** rounds 1–3 below measured the earlier `1.1.1-pr50` package (generated converter and serializer core identical to master). The current branch also changes `JsonUtf8Builder.cs`; **[Round 4](#round-4-current-branch-1111-pr50b-vs-master) is the regression proof for the current branch.**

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
