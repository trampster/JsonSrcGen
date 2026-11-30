> **Status:** this PR changes three things in the serializer core, all serialization-only. The current evidence that none regresses is: **[Round 7](#round-7-unconfounded-ab-at-d55eebc)**, the multibyte resize, a cross-process CuriousBenchmarks A/B against master with 3 interleaved pairs (medians 0.973–1.009); **[Round 8](#round-8-guid-hex-table-fix)**, the Guid hex-table row, constant data only; and **[Round 9](#round-9-numeric-builder-reserve)**, the numeric reservation constants, an **in-process** paired A/B with an A/A floor (medians 0.995–1.013, floor 1.003–1.004). **[Round 10](#round-10-full-serializer-core-diff-mixed-model)** measures all three changes together at head with a mixed model (strings incl. multibyte, Guids, double/decimal/float, ints, bool, nested object, list), in-process paired, 5 seeds x 61 rounds: pooled branch/master 0.968–0.998 for `ToJsonUtf8`/`ToJson` Small and Large, against an A/A floor of 0.984–1.039; no regression. Allocations are identical in every round. **Detection limit** (same wording as README.md): cross-process BDN/CuriousBenchmarks comparisons on this laptop resolve only large effects, because master vs master varied by up to 1.75× between processes, although interleaved pairs within one quiet session agreed to about 3–5%. In-process paired comparisons cancel that drift and resolve effects down to their A/A floor of about ±1–5%, depending on the row. The resize and Guid changes are also safe by construction: a cold branch, and constant data. Earlier text follows. rounds 1–3 below measured the earlier `1.1.1-pr50` package (generated converter and serializer core identical to master). The current branch changes only `JsonUtf8Builder.cs` in the serializer core (`git diff master -- JsonSrcGen.Inputs`); **[Round 4](#round-4-current-branch-1111-pr50b-vs-master) and the CuriousBenchmarks A/B of [Round 5](#round-5-jsonutf8builderappend-resize-in-23fc8cc-vs-master) are the regression evidence for it.** Round 5 measured a package that also contained a `SkipProperty` rewrite; that change has been removed from this PR and moved to a separate PR ([#77](https://github.com/trampster/JsonSrcGen/pull/77)), together with its benchmarks (former rounds 6 and 6b).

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

## Round 5: `JsonUtf8Builder.Append` resize in `23fc8cc` vs master

> **Scope note.** The package measured in this round (`1.1.1-pr50c`, packed from `23fc8cc`) contained two serializer-core changes: the `JsonUtf8Builder.Append` resize kept by this PR, and a `SkipProperty` rewrite that has since been **removed from this PR** and moved to a separate PR ([#77](https://github.com/trampster/JsonSrcGen/pull/77)). This section keeps only the data that bears on the builder change. The CuriousBenchmarks A/B never meets an unknown property, so `SkipProperty` was not called in it. The `SkipProperty` micro-benchmarks (`CorePaths` `CoreDeserialize`, its correctness table, and the later rounds 6 and 6b) are documented in the separate PR; the `corepaths-*CoreDeserialize*` reports and `corepaths-verify-*.txt` still in `results/regression/round5/` are the raw record of that run only.

### What changed in the serializer core (injected into consumer assemblies)
- **`JsonUtf8Builder.Append(string)` and `Append(ReadOnlySpan<char>)`**: the resize-branch argument is now `Encoding.UTF8.GetByteCount(value)` (it was `value.Length`, and in round 4 `value.Length * 3`). Only the branch taken when the buffer is too small changed; the hot path is untouched. `AppendEscaped(string)` calls `Append(ReadOnlySpan<char>)`, so every string property serialized by the generated converter goes through the changed method.
- The generated `JsonConverter` source is unchanged (hash below).

All numbers in this round were produced on the tree at `23fc8cc` (the only uncommitted addition was the `CorePaths` micro-benchmark project, since removed with the `SkipProperty` work) on the same laptop and toolchain as round 4 (BenchmarkDotNet 0.15.8, Windows 11 25H2, i9-13905H, .NET 10.0.15; SDK 11.0.100 for builds).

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

**Reading:** 11 of 12 rows show no measurable difference (ratios 0.985–1.010, allocations identical in all four runs for every row). One row, Deserialization JsonSrcGenByte N=1, is 1.028 ± 0.027 (just outside its interval): its two baseline runs differ from each other by 5% (110.4 vs 104.9 ns), the two pair ratios disagree (0.987 and 1.071), and the identical-source rows beside it (JsonSrcGenString N=1, 0.997) show nothing, so this is run-to-run noise rather than a measured effect; I cannot prove it from this data. This benchmark project never serializes a non-ASCII string or meets an unknown property, so by construction it exercises neither changed path in the measured package; the A/B shows that the rest of the serializer core did not move. The serialization rows are the ones that go through the changed `Append` methods (on their steady-state path).

### Part 2: builder micro-benchmarks (`BuilderAppend`, `CoreSerialize`)
These came from the `CorePaths` console project (removed from this branch with the `SkipProperty` work), built once against the **master generator** and once against the **branch generator** and run interleaved master, branch, master, branch (MediumRun). Only the builder classes are summarised here:
- `BuilderAppend`: the changed method itself. `Cold_AppendString` / `Cold_AppendSpan` create a new `JsonUtf8Builder` per operation; `Warm_AppendString` reuses a primed builder.
- `CoreSerialize`: `ToJsonUtf8` of a model with three long strings per object, ASCII vs Cyrillic (2 bytes per char). `ToJsonUtf8_Steady` is steady state (thread-static builder already grown); `ToJsonUtf8_FirstCallOnFreshThread` starts a new thread per operation so the builder starts at its initial 5-byte buffer (thread start/join dominates the timing, so only the ratio and the throws/doesn't-throw outcome are meaningful).
- Sizes: Small = 1 string / 1 object, Large = 1000. Raw reports: `results/regression/round5/corepaths-*-BuilderAppend-*` and `corepaths-*-CoreSerialize-*` (batches `cp`, `cpb`, `cpc`, `cpd`); contention logs `results/regression/round5/contention-corepaths-*.txt` (0 foreign BenchmarkDotNet processes at every preflight; the machine had non-BDN load for part of the session, see the noise check).

#### The cold-builder failure on master (the bug fixed by the builder change)
On master, the first long non-ASCII string appended to a small (cold) builder throws: `System.ArgumentException: The output byte buffer is too small to contain the encoded data, encoding codepage '65001' ... (Parameter 'bytes')` from `JsonUtf8Builder.Append(ReadOnlySpan<char>)` via `AppendEscaped(String)` and the generated `ToJson(TextRec, JsonUtf8Builder)`. In the benchmark this made **every Cyrillic cold case unmeasurable on master** (`BuilderAppend.Cold_*`, `CoreSerialize.ToJsonUtf8_FirstCallOnFreshThread`; "NA (throws)" below, in all runs) while the branch completes them (Cyrillic Small 3,744 B, Large 200,410 B allocated by the builder alone). This is a correctness fix, not a performance change; the cold ASCII cases work on both.

#### Results (builder rows)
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

#### Findings (builder)
- **Builder, ASCII and warm paths:** BuilderAppend Cold ASCII 0.992–1.015 (no measurable difference, 3,704 B / 118,520 B in both); Warm (steady) ASCII/Cyrillic 0.82 ± 0.11 for Small ASCII (≈13 ns in the branch, 14–18 ns on master, error ±4 ns in one master run) and 0.993–1.039 elsewhere: no measurable difference or noise-level. Cold Cyrillic: master throws, branch works.
- **Cold first call on a fresh thread, ASCII:** 0.716 ± 0.073 (Small, driven by one run: 521.8 µs ± 188.6 µs vs ~1.4–1.6 ms in the others, i.e. thread start jitter) and 0.992 ± 0.096 (Large); allocation identical (5,080 B / 520,423 B).

### Verdict (Round 5, builder change)
- Part 1: the CuriousBenchmarks A/B shows no measurable difference in 11 of 12 rows; the 12th (1.028 ± 0.027) is within observed run-to-run noise. Allocations are identical in every row. The generated converter is byte-identical. (The measured package also differed in `JsonUtf8SpanExtensions.cs` and `JsonSpanExtensions.cs`, the removed `SkipProperty` change; this benchmark never calls `SkipProperty`.)
- Part 2: the builder change is not measurably different when the builder is warm and fixes an `ArgumentException` on a cold builder with multibyte strings (through the MVC output formatter this was an HTTP 500 for ordinary non-ASCII responses).
- Not established: a tight bound on the steady-state `ToJsonUtf8` timings in this session (see the noise paragraph above); the structural argument (unchanged source and zero allocation on that path) is the evidence there.

## Round 7: unconfounded A/B at d55eebc

> **Why.** Rounds 4–5 packages also contained a `SkipProperty` change (now removed, see [#77](https://github.com/trampster/JsonSrcGen/pull/77)). This round measures the PR head `d55eebc` exactly, whose only serializer-core change is `JsonUtf8Builder.cs` (resize branch `ResizeBuffer(Encoding.UTF8.GetByteCount(value))` in `Append(string)` and `Append(ReadOnlySpan<char>)`), against master.

### Method
- Packages: `1.1.1-baseline` (master) and `1.1.1-pr76f`, packed from `d55eebc` (`dotnet pack JsonSrcGen/JsonSrcGen.csproj -c Release -p:PackageVersion=1.1.1-pr76f -o .`, cwd = the local feed directory whose `global.json` pins SDK 10.0.404; SDK 11 pack fails with MSB4018).
- Harness: CuriousBenchmarks worktree (`src/main/Benchmarks.Serializers.Json`), JsonSrcGen version set in `Directory.Packages.props` before each variant build and before each run, scratch NuGet cache (`NUGET_PACKAGES`). Package-version switches are not incremental-build inputs, so `bin` and `obj` of the benchmark project were deleted before each variant build and again before every benchmark run. Variants were built `-c Release -f net10.0 -p:UseSharedCompilation=false -p:EmitCompilerGeneratedFiles=true` into separate output directories.
- Benchmarks: `--filter *JsonSrcGen* --job medium --runtimes net10.0` (Serialization and Deserialization; IterationCount=15, LaunchCount=2, WarmupCount=10; BenchmarkDotNet 0.15.8, .NET 10.0.15, i9-13905H, Windows 11), cwd = the benchmark project, `DOTNET_ROOT` and `PATH` pointing at the local dotnet. Six runs interleaved baseline, pr76f, baseline, pr76f, baseline, pr76f (R1..R6; 3 pairs), 03:38–05:02 local on 2026-11-30, 14 min each. BenchmarkDotNet rebuilds the project from the worktree source for every run, so each run used the package version set for it.
- Verification that the built code is the intended variant: (a) the emitted generator output of both variants was hashed (below); (b) the assembly BenchmarkDotNet built for each run (`Benchmarks.Serializers.Json.dll`, captured while the run was in progress) was checked for a `GetByteCount` reference, which only the PR's `JsonUtf8Builder` contains. Baseline builds: 0 references, hash `DE321D5CB78F…` (R3, R5); pr76f builds: 1 reference, hash `7EBF6F670C78…` (R2, R4, R6). Identical hashes across repeated builds of a variant show the builds are deterministic. R1's build was not captured (the check script was started during R2); R1 used the same freshly cleaned procedure. Log: `results/regression/round7/built-assembly-check.txt`.
- Ratio = pr76f mean / baseline mean for each pair (R2/R1, R4/R3, R6/R5). Medians and min..max are over the 3 pair ratios.

### Emitted generated files (SHA-256, 55 files per variant)
54 identical, exactly 1 different — `JsonUtf8Builder.cs`; the generated `JsonConverter.cs` and every other file are byte-identical. (Rounds 4–5 showed 3 differing files; the other two were the removed `SkipProperty` change.) Full lists: `results/regression/round7/emitted-hashes-{baseline,pr76f}.txt`.

| File | baseline (master) | pr76f (d55eebc) |
|---|---|---|
| `JsonSrcGen/JsonSrcGen.JsonGenerator/JsonUtf8Builder.cs` | `B80A8927CAB93421C91D7525BB40259EE48F42F6BB402BF456DEFABAD200351A` | `EFD09FA3D7E70628712D004E445FA93B04E07868C5E031BC5F6DEF8BF249A14E` |

### Contention
Before each run the script listed processes named dotnet/MSBuild/testhost/Benchmark*/Curious* with command lines mentioning BenchmarkDotNet, `--benchmarkName`, `anonymousPipes`, MSBuild, testhost, build/test/pack, `Benchmarks.*`, `cb-paper` or `cb-head` (own process tree excluded; idle MSBuild `/nodemode` reuse nodes excluded) and sampled CPU load. Result: 0 foreign processes at all 6 preflight checks (no waiting; CPU 2–10%, preflight CPU% per run: 6, 2, 6, 3, 10, 2) and in all 82 in-run samples (every ~60 s). Idle MSBuild node-reuse processes and a VBCSCompiler left over from earlier builds were present but idle. A first launch falsely matched the harness's own `node.exe`/VS Code processes and was restarted before any benchmark started; no data came from it. This does not exclude load without such a command line; the pair-to-pair spread below is the real noise evidence. Log: `results/regression/round7/contention-runlog.txt`.

### Results (mean per run)
| Benchmark | baseline R1 / R3 / R5 | pr76f R2 / R4 / R6 |
|---|---|---|
| Serialization JsonSrcGenByte N=1 | 83.8 ns / 83.2 ns / 82.7 ns | 84.5 ns / 83.2 ns / 84.5 ns |
| Serialization JsonSrcGenByte N=100 | 6.85 µs / 6.74 µs / 6.74 µs | 6.67 µs / 6.73 µs / 6.67 µs |
| Serialization JsonSrcGenByte N=1000 | 84.06 µs / 82.75 µs / 82.70 µs | 82.56 µs / 82.50 µs / 82.71 µs |
| Serialization JsonSrcGenString N=1 | 64.1 ns / 64.6 ns / 64.0 ns | 64.0 ns / 64.2 ns / 64.6 ns |
| Serialization JsonSrcGenString N=100 | 6.06 µs / 5.97 µs / 5.92 µs | 6.02 µs / 5.94 µs / 5.98 µs |
| Serialization JsonSrcGenString N=1000 | 201.33 µs / 209.76 µs / 211.50 µs | 208.78 µs / 202.18 µs / 211.86 µs |
| Deserialization JsonSrcGenByte N=1 | 108.6 ns / 110.4 ns / 110.2 ns | 109.8 ns / 108.7 ns / 109.2 ns |
| Deserialization JsonSrcGenByte N=100 | 11.06 µs / 10.92 µs / 10.71 µs | 10.63 µs / 10.89 µs / 10.94 µs |
| Deserialization JsonSrcGenByte N=1000 | 120.98 µs / 117.99 µs / 119.32 µs | 119.08 µs / 117.19 µs / 118.06 µs |
| Deserialization JsonSrcGenString N=1 | 121.7 ns / 116.0 ns / 120.4 ns | 115.4 ns / 112.9 ns / 120.5 ns |
| Deserialization JsonSrcGenString N=100 | 11.31 µs / 11.57 µs / 11.28 µs | 11.16 µs / 11.31 µs / 11.31 µs |
| Deserialization JsonSrcGenString N=1000 | 125.82 µs / 124.38 µs / 123.30 µs | 126.04 µs / 121.78 µs / 124.44 µs |

### Ratios pr76f / baseline

| Benchmark | pair1 | pair2 | pair3 | median ratio | min..max | baseline spread (max/min of 3 runs) | Allocated |
|---|---|---|---|---|---|---|---|
| Serialization JsonSrcGenByte N=1 | 1.009 | 1.000 | 1.023 | 1.009 | 1.000..1.023 | 1.013 | 96 B (identical in all 6) |
| Serialization JsonSrcGenByte N=100 | 0.974 | 0.999 | 0.989 | 0.989 | 0.974..0.999 | 1.016 | 6888 B (identical in all 6) |
| Serialization JsonSrcGenByte N=1000 | 0.982 | 0.997 | 1.000 | 0.997 | 0.982..1.000 | 1.017 | 69064 B (identical in all 6) |
| Serialization JsonSrcGenString N=1 | 0.999 | 0.994 | 1.011 | 0.999 | 0.994..1.011 | 1.010 | 152 B (identical in all 6) |
| Serialization JsonSrcGenString N=100 | 0.994 | 0.996 | 1.009 | 0.996 | 0.994..1.009 | 1.022 | 13744 B (identical in all 6) |
| Serialization JsonSrcGenString N=1000 | 1.037 | 0.964 | 1.002 | 1.002 | 0.964..1.037 | 1.051 | 138148 B (identical in all 6) |
| Deserialization JsonSrcGenByte N=1 | 1.011 | 0.985 | 0.991 | 0.991 | 0.985..1.011 | 1.017 | 104 B (identical in all 6) |
| Deserialization JsonSrcGenByte N=100 | 0.961 | 0.997 | 1.022 | 0.997 | 0.961..1.022 | 1.033 | 9144 B (identical in all 6) |
| Deserialization JsonSrcGenByte N=1000 | 0.984 | 0.993 | 0.989 | 0.989 | 0.984..0.993 | 1.025 | 92048 B (identical in all 6) |
| Deserialization JsonSrcGenString N=1 | 0.948 | 0.973 | 1.001 | 0.973 | 0.948..1.001 | 1.049 | 104 B (identical in all 6) |
| Deserialization JsonSrcGenString N=100 | 0.986 | 0.978 | 1.003 | 0.986 | 0.978..1.003 | 1.026 | 9144 B (identical in all 6) |
| Deserialization JsonSrcGenString N=1000 | 1.002 | 0.979 | 1.009 | 1.002 | 0.979..1.009 | 1.020 | 92048 B (identical in all 6) |

Raw reports: `results/regression/round7/ab-run{1..6}-{baseline|pr76f}-*-report-github.md` (+ `.csv`); table in `ratio-table.md`. "baseline spread" is max/min of the three baseline means, i.e. the run-to-run variation with no change at all.

### Reading and detection limit
- All 12 rows: median ratio 0.973–1.009, nothing systematically above 1: 9 of 12 medians are below 1.000, 3 are above (+0.2%, +0.2%, +0.9%; highest is Serialization JsonSrcGenByte N=1) (Serialization JsonSrcGenByte N=1). Allocations are identical in all six runs for every row.
- Master-vs-master spread was not measured directly (no baseline/baseline pair control). The noise estimate is the pair-to-pair spread: individual pair ratios span 0.948–1.037, and the three baseline runs of the same row differ by 1.0–5.1% (max/min). So this experiment can detect a consistent slowdown of roughly 3–5% on the quiet rows (N=1 and N=100) and about 5% or more on the GC-heavy row (Serialization JsonSrcGenString N=1000, whose Gen2 collections give the 5% baseline spread); a regression of 1–2% would not be separable from noise with 3 pairs.
- The medians do not show a difference at that resolution. The outliers (Deserialization JsonSrcGenString N=1 pair 1 = 0.948; Serialization JsonSrcGenString N=1000 pair 1 = 1.037 and pair 2 = 0.964; Deserialization JsonSrcGenByte N=100 pair 1 = 0.961) point in both directions and match the baseline-only spread of the same rows, so they are noise, not an effect.
- As in earlier rounds, this benchmark project never takes the resize branch in steady state (buffer already grown), so it shows the changed hot path is unaffected; the cold-builder behaviour is covered by Round 5 Part 2.

## Round 8: Guid hex table fix

> **What changed.** `JsonUtf8Builder.cs` row `0x1_` of `_uperHexLookup` (the table that gives the hex digit for a byte's upper nibble) read `One,One,Zero,One,Zero,One,Zero,One,Zero,One,One,…`, so bytes 0x12, 0x14, 0x16 and 0x18 were written as `02`, `04`, `06` and `08` by `ToJsonUtf8` for every `Guid` (properties, list elements, MVC output). The row now reads all `One`; every other row of both tables was already correct. The change alters constant data only (same instructions, same table size), so no performance difference is expected. The string path (`ToJson`) uses `Guid.TryFormat` and was never affected.

### Method
- Benchmark: `GuidSerialize.ToJsonUtf8` (`GuidSerializeBenchmarks.cs`): `ToJsonUtf8` of a `[Json]` model with eight `Guid` properties, Small = 1 object, Large = `List` of 1000 objects; random Guids from a fixed seed (identical data in both variants; about 22% of uniformly random Guids contain an affected byte, and about 20% of `Guid.NewGuid()` values, whose version and variant bytes can never be affected). Steady state: the thread-static builder is already grown.
- Variants: master generator (`C:\repos\.local\jsg50-master`, `2a6a74c`) vs the branch working tree on top of `490390e`, both built with `JsonSrcGenCoreOnly=true` (new switch: compiles only `CoreOnlyProgram.cs` and `GuidSerializeBenchmarks.cs`, because master has no MVC formatters); master via `JsonSrcGenProjectPath`. Both properties were set as **environment variables** so BenchmarkDotNet's own rebuild sees them, and `bin`/`obj` were deleted before every run (neither property is an incremental-build input).
- `[MediumRunJob]` (2 launches × 15 iterations, 10 warm-ups), `[MemoryDiagnoser]`; BenchmarkDotNet 0.15.8, .NET 10.0.15 (SDK 11.0.100 from `C:\repos\.local\dotnet`, `DOTNET_ROOT` and `PATH` set), i9-13905H, Windows 11. Six runs interleaved master, branch, master, branch, master, branch (R1..R6, 2026-11-30 05:33–05:50 local, about 2.5–2.8 min each). Two pairs were requested; a third was added because R1, R3 and R4 were noisy (below).
- Verification of the variant actually run: `GlobalSetup` serializes the probe Guid `12141618-1a1c-1e10-1214-161812345678` and prints which table the build contains. All master runs printed `02040608-1a1c-1e10-0204-060802345678` (old table), all branch runs printed the correct text (`variant-check.txt`). Emitted generator output was hashed for both variants: the generated `JsonConverter.cs` and every other shared file are identical; `JsonUtf8Builder.cs` differs (master `B80A8927…351A`, branch `C86EA320…78B5`; the branch file also contains the round-7 `Append(string)` resize change, which this steady-state benchmark does not reach), and the branch additionally emits `JsonSrcGenAspNetCore.cs` because the project references MVC (unused by this benchmark). Lists: `emitted-hashes-{master,branch}.txt`.
- Contention: before each run, processes whose command lines mention BenchmarkDotNet, `--benchmarkName`, `anonymousPipes`, testhost or `dotnet build/test/pack/run` were listed and CPU load sampled. The only match at every preflight was the agent harness's own `node.exe` (idle; CPU 1–15% at preflight). There was no in-run sampling this round, so the cause of the bimodal runs is unknown (another reviewer could build in a separate checkout concurrently). Log: `contention-runlog.txt`.

### Results (mean ± BDN 99.9% error; StdDev)
| Payload | master R1 | branch R2 | master R3 | branch R4 | master R5 | branch R6 |
|---|---|---|---|---|---|---|
| Small_1 | 177.8 ± 24.3 ns (SD 36.4) | 147.4 ± 3.8 ns (SD 5.3) | 160.8 ± 11.5 ns (SD 16.1) | 173.1 ± 22.9 ns (SD 34.2) | 144.0 ± 3.6 ns (SD 5.2) | 145.4 ± 2.3 ns (SD 3.2) |
| Large_1000 | 149.69 ± 2.67 µs (SD 3.92) | 150.43 ± 2.90 µs (SD 4.26) | 164.88 ± 11.45 µs (SD 16.43) | 150.53 ± 2.91 µs (SD 4.26) | 149.63 ± 2.10 µs (SD 3.02) | 148.51 ± 1.90 µs (SD 2.72) |

Allocated: 0 B in every run (the builder is reused).

### Ratios branch / master
| Payload | pair 1 (R2/R1) | pair 2 (R4/R3) | pair 3 (R6/R5) | median | master spread (max/min of 3) | branch spread |
|---|---|---|---|---|---|---|
| Small_1 | 0.829 | 1.076 | 1.010 | 1.010 | 1.235 | 1.190 |
| Large_1000 | 1.005 | 0.913 | 0.993 | 0.993 | 1.102 | 1.014 |

### Reading
- No measurable difference. The quiet runs (StdDev ≤ 5.3 ns Small, ≤ 4.3 µs Large: R2, R5, R6 for Small; all but R3 for Large) agree within about 2%: Small 144.0 (master) vs 145.4 / 147.4 ns (branch); Large 149.6 / 149.7 µs (master) vs 148.5–150.5 µs (branch).
- The outlying ratios come from runs with bimodal measurements (R1, R4 Small StdDev 34–36 ns; R3 Small and Large, median above mean), in both variants and in both directions (pair 1 Small 0.829 favours the branch, pair 2 Small 1.076 favours master), i.e. noise, not an effect. Pair 3 (both runs quiet): Small 1.010, Large 0.993.
- Detection limit (same wording in README.md and REGRESSION.md). Cross-process BenchmarkDotNet comparisons on this laptop resolve only large effects: interleaved master/branch runs in a quiet session agree to about 3–5%, but master-vs-master varied by up to 1.75x between BDN processes (large cross-process drift), so a ratio from separate processes cannot support a claim smaller than roughly 1.3x. In-process interleaved (paired) comparisons cancel that drift; their A/A floor (same code twice, per-round ratio) has an inter-quartile range of about ±2–3% (sequential Kestrel) to ±2–5% (64-client throughput), so a median within about 3% of 1.0 is "no measurable difference", not equality. The Round 8 change is not expected to cause a difference (identical code, different constant bytes).

Raw reports: `results/regression/round8/run{1..6}-{master|branch}-GuidSerialize-report-github.md` (+ `.csv`).

## Round 9: numeric builder reserve

> **What changed.** On this branch `JsonUtf8Builder` and `JsonStringBuilder` reserve 32 bytes/characters before formatting a `double`, `float` or `decimal` (master: 19 for `double`/`float`, 30 for `decimal`, and no check that formatting succeeded, which could silently drop a value that did not fit). Same instructions, a different constant; a larger reserve can only mean fewer or equal resizes, and the only thing that could cost is the (rare) resize being taken at a different point. This round checks that steady-state serialization did not regress.

### Method (in-process paired, as for PR #77)
- Harness: `Benchmarks.NumericReservePaired` (new, in the repository root; modelled on the PR #77 `SkipProperty/Paired` harness). `Lib.cs` is compiled three times (LibA, LibB, LibC) into separate assemblies, each with a different generator, referenced via extern aliases: **A = master generator** (`C:\repos\.local\jsg50-master`, `2a6a74c`), **B = this branch** (`d5b92cc`), **C = master again** (the A/A floor). One process times alternating batches (~10 ms each; ops sized by the slowest variant; 61 rounds; shuffled order per round; seed-dependent warm-up order; affinity mask 0xFF; High priority). Per-round ratios B/A and C/A cancel drift slower than a round.
- Model: `[Json] Rec` with `int Id`, three `double`, two `decimal`, two `float` properties (values with many significant digits, e.g. `-7.500000000000001E-05`, `86.4197524`), Small = 1 object, Large = `List<Rec>` of 1000. Methods: `ToJsonUtf8` and `ToJson` (`ToJson` returns the string-builder output). Warm steady state (thread-static builder already grown), 0 B allocation expected in both.
- Verification of what each assembly contains: the generator output of each Lib was emitted and hashed (SHA-256 lists: `results/regression/round9/emitted-hashes-{A,B,C}.txt`; the emitted `.cs` copies are not committed, because they would be compiled into `Benchmarks.AspNetCore`; regenerate them with `dotnet build Benchmarks.NumericReservePaired/LibA/LibA.csproj -c Release -p:JsonSrcGenA=<master>\JsonSrcGen\JsonSrcGen.csproj -p:EmitCompilerGeneratedFiles=true -p:CompilerGeneratedFilesOutputPath=<absolute directory outside the repository>`, and the same for `LibB/LibB.csproj` and `LibC/LibC.csproj` with a separate output directory each): `JsonUtf8Builder.cs` SHA-256 for A and C `B80A8927…351A` (`ResizeBuffer(19)` x2, `(30)` x1) and for B `DB06EBE4…8A62` (`ResizeBuffer(32)` x3); the generated `JsonConverter.cs` is identical in all three (`B9438065…444B`). At startup the harness also checks that the three variants write the same text for the full data set (A==B, A==C: True; sample output in `paired-seed*.md`). (The "cold-builder probe" line in those files does not discriminate: all variants returned the full text on a fresh thread; the emitted-file hashes are the evidence of which generator was used.) `JsonStringBuilder.cs` differs the same way: master `ResizeBuffer(19)` x3 and `(30)` x1, branch `(32)` x3 plus one remaining `(19)` for a non-floating-point append.
- 5 processes (seeds 1–5), 61 rounds each, per-batch times in `results/regression/round9/paired-seed{1..5}.csv`, per-seed tables `paired-seed{1..5}.md`, pooled table `paired-pooled.md`.

### Results (ratio branch/master per round; pooled 5 seeds x 61 rounds = 305 rounds per row)
| Method | Payload | B/A (branch/master) median [p25..p75] pooled 5 seeds x 61 rounds | per-seed medians B/A | C/A (A/A floor) median [p25..p75] | per-seed C/A |
|---|---|---|---|---|---|
| ToJsonUtf8 | Small_1 | 1.007 [0.980..1.038] | 1.000 / 0.986 / 1.009 / 1.026 / 1.028 | 1.004 [0.973..1.034] | 1.003 / 1.001 / 0.998 / 0.982 / 1.031 |
| ToJsonUtf8 | Large_1000 | 1.013 [0.985..1.035] | 0.991 / 0.996 / 1.015 / 1.047 / 1.018 | 1.003 [0.984..1.029] | 1.006 / 0.997 / 1.012 / 0.990 / 1.019 |
| ToJson | Small_1 | 1.001 [0.976..1.026] | 0.983 / 1.010 / 1.006 / 0.996 / 1.006 | 1.001 [0.974..1.026] | 0.977 / 1.001 / 1.011 / 0.997 / 1.024 |
| ToJson | Large_1000 | 0.995 [0.971..1.016] | 0.996 / 1.001 / 0.985 / 0.993 / 1.003 | 1.003 [0.977..1.028] | 0.995 / 1.012 / 0.999 / 1.003 / 1.009 |

Absolute A latencies differed by up to 2.1x between processes for the same code (for example ToJsonUtf8 Large 432 µs to 749 µs per 1000 objects), again the drift (and code placement) that the pairing removes; within each process B/A and C/A moved together.

### Reading
- **No regression.** Pooled B/A medians are 0.995–1.013 with IQR about ±2.5–3%; the A/A floor (C/A, identical generator) is 1.001–1.004 with IQR about ±2.5–3%. The largest per-seed B/A median is 1.047 (ToJsonUtf8 Large, seed 4); the floor's per-seed medians reach 1.031 and 1.024 in other seeds, and seed 4's pooled-pair partner row (ToJson Large) is 0.993, so single-seed excursions of 2–5% occur at the floor level too. ToJsonUtf8 Large is the one row whose pooled median (1.013) sits slightly above the floor (1.003); that is a 1% difference, inside the IQR, with one seed at 1.047 and the other four at 0.991–1.018, and not a consistent effect (the change cannot add instructions on this path).
- Detection limit (same wording in README.md and REGRESSION.md). Cross-process BenchmarkDotNet comparisons on this laptop resolve only large effects: interleaved master/branch runs in a quiet session agree to about 3–5%, but master-vs-master varied by up to 1.75x between BDN processes (large cross-process drift), so a ratio from separate processes cannot support a claim smaller than roughly 1.3x. In-process interleaved (paired) comparisons cancel that drift; their A/A floor (same code twice, per-round ratio) has an inter-quartile range of about ±2–3% (sequential Kestrel) to ±2–5% (64-client throughput), so a median within about 3% of 1.0 is "no measurable difference", not equality.
- The reserve change is also a correctness fix (a `double` can need 24 and a `decimal` 31 characters, so 19/30 could silently drop a value); this round only shows that it costs nothing measurable in steady state.
- Contention: no BenchmarkDotNet/testhost process was running before each seed; the machine hosts idle MSBuild node-reuse processes from other agents (no CPU use observed), CPU load 2–5% at preflight. No in-run sampling.

## Round 10: full serializer-core diff (mixed model)

> **What this covers.** Rounds 7–9 measured the three serializer-core changes of this PR separately (multibyte resize, Guid hex table, numeric reserve). This round measures **all three together at head `350d09d`** against master with one realistic model, in the in-process paired harness of round 9, with an A/A floor.

### Method
- Harness: `Benchmarks.NumericReservePaired` (unchanged design: LibA, LibB, LibC compiled from one `Lib.cs` with three generators, extern aliases, one process, ~10 ms alternating batches in shuffled order, 61 rounds, seed-dependent warm-up, affinity 0xFF, High priority; per-round ratios B/A and C/A). **A = master generator** (`C:\repos\.local\jsg50-master`, `2a6a74c`, via `-p:JsonSrcGenA=…`), **B = this branch** (`350d09d` plus this round's uncommitted harness/doc/template changes, none of which touches the serializer core), **C = master again** (A/A floor). New option `--model mixed` selects the model below (`Lib.cs` gained `Mixed` and `Inner`; the default `--model rec` is the round 9 model).
- Model `Mixed` (one object = Small_1; `List<Mixed>` of 1000 = Large_1000, 492,899 bytes of JSON in total): `int`, `long`, `bool`; ASCII `Name`; multibyte `Title` (Cyrillic, CJK, `é`); `Notes` (escaped quote and backslash, multibyte text, a variable-length ASCII run, a BMP symbol); two `Guid` (one with bytes 0x12/0x14/0x16/0x18, which master mis-writes); `double`, `decimal`, `float` with many significant digits; a nested object `Inner` (string, int, Guid); `List<int>` and `List<string>` (with multibyte elements). Methods: `ToJsonUtf8` and `ToJson` (string builder), warm steady state.
- 5 processes (seeds 1–5) x 61 rounds, 305 rounds per row. Raw per-batch times `results/regression/round10/paired-seed{1..5}.csv`, per-seed output `paired-seed{1..5}.md` (incl. identity checks and a sample), pooled table `paired-pooled.md`. Run on .NET 10.0.9 (the `dotnet` of SDK 10.0.301), Windows 11, i9-13905H; no BenchmarkDotNet/testhost process was running; idle MSBuild node-reuse processes of other agents were present (no CPU use observed). No in-run sampling.
- Output identity (printed per seed): the `ToJson` text of A, B and C is identical for the whole list, and A==C for `ToJsonUtf8`; **`ToJsonUtf8` of A differs from B only in the Guid whose bytes are 0x12/0x14/0x16/0x18** (master writes `02040608-1a1c-1e10-0204-060802345678`, the branch the correct `12141618-1a1c-1e10-1214-161812345678`; same length, 492,899 bytes), which also proves that A really is the master generator. B's UTF-8 and string outputs agree.

### Results (ratio branch/master per round; pooled 5 seeds x 61 rounds)
| Method | Payload | A=master ns/op (pooled median) | B/A (branch/master) median [p25..p75] pooled 5 seeds x 61 rounds | per-seed medians B/A | C/A (A/A floor) median [p25..p75] | per-seed C/A |
|---|---|---:|---|---|---|---|
| ToJsonUtf8 | Small_1 | 360.5 | 0.968 [0.952..1.006] | 0.992 / 0.963 / 1.038 / 0.962 / 0.932 | 0.985 [0.973..1.021] | 1.012 / 0.980 / 1.048 / 0.966 / 0.977 |
| ToJsonUtf8 | Large_1000 | 450600.0 | 0.968 [0.945..1.007] | 0.996 / 0.964 / 1.034 / 0.951 / 0.929 | 0.984 [0.968..1.013] | 0.998 / 0.983 / 1.039 / 0.966 / 0.967 |
| ToJson | Small_1 | 274.3 | 0.998 [0.971..1.016] | 0.997 / 0.973 / 1.015 / 1.019 / 0.966 | 1.039 [1.008..1.056] | 1.046 / 1.022 / 1.049 / 1.062 / 0.946 |
| ToJson | Large_1000 | 340993.8 | 0.993 [0.980..1.006] | 0.997 / 0.988 / 1.002 / 1.003 / 0.975 | 1.031 [0.997..1.050] | 1.044 / 1.014 / 1.037 / 1.053 / 0.947 |

### Reading
- **No regression in the full diff.** Pooled B/A medians are 0.968 and 0.968 for `ToJsonUtf8` (Small, Large) and 0.998 and 0.993 for `ToJson`; the largest per-seed B/A median is 1.038 (`ToJsonUtf8` Small, seed 3), where the A/A floor of the same seed is also 1.048. Allocations are 0 in the steady state for both (not re-measured; same paths as rounds 7–9).
- **The A/A floor is not 1.0 here.** Identical master code compiled into two assemblies differs by 0.984–0.985 (`ToJsonUtf8`) and 1.031–1.039 (`ToJson`), with per-seed medians from 0.946 to 1.062. That is code placement and alignment (the same effect as in round 9, but larger for this bigger generated converter), consistent within a process (narrow IQR of about 1–2% per seed) and changing sign between processes. B/A and C/A move together per seed: the difference B/A − C/A is −0.017 / −0.016 for `ToJsonUtf8` and −0.041 / −0.038 for `ToJson`, so this model does not show the branch slower than master relative to its own floor; the pooled `ToJsonUtf8` 0.968 and `ToJson` 0.993–0.998 are best read as "no measurable difference to slightly faster", **not** as a speed-up (the resize and Guid changes are outside the hot path in steady state, and the numeric reserve can only save checks). The floor itself shows that a 3–5% shift with a narrow IQR can be placement, so only ratios whose gap to C/A exceeds that would count.
- Because the A/A floor sits 1.5–4% from 1.0 and varies by 10% between processes, the detection limit for this model is about ±5% (wider than the ±2–3% of round 9). Consistent with the earlier wording: a median within about 3–5% of 1.0 (or of the floor) is "no measurable difference".
- The three changes also remain safe by construction (a cold branch, constant data, a constant). What master mis-writes (the Guid bytes) is output correctness, not speed; it is listed in the identity check above.

## `SkipProperty` (moved to a separate PR)

The `SkipProperty` correctness fix (unknown properties whose values contain arrays or escaped quotes; see the "Security limitation" section of the repository README) and its benchmarks (former rounds 5 Part 2 `CoreDeserialize`, 6 and 6b) moved to a separate PR, [#77](https://github.com/trampster/JsonSrcGen/pull/77). A correct `SkipProperty` costs time on some unknown-property shapes (for example large unknown int arrays with string input, where master stops early at the first comma), so it is measured and reviewed on its own. This PR leaves `SkipProperty` exactly as on master.
