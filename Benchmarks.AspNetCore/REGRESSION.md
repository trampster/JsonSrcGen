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

## Contention
The machine was shared with another agent's BDN jobs. Sampled every ~20 s via Win32_Process (excluding my own process tree):
- R1 (baseline): foreign BDN activity seen in the first ~1 min of the run (JsonSrcGen `Benchmarks.AspNetCore` `*EndToEnd*` run, 3 samples out of 39); none afterwards.
- R2, R3, R4: no foreign BDN processes observed in any sample (0/39, 0/38, 0/37).
- Not detectable by this sampling: non-BDN load (e.g. MSBuild nodes, other apps), thermal/boost state. R1 and R2 are visibly noisier (several rows have errors of 5–15% of the mean and R2/R1 ratios range 0.74–1.13), even though R2 had no observed foreign BDN process, so the pair-1 ratios are unreliable; R3/R4 (clean, small errors) are the best-quality pair.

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
