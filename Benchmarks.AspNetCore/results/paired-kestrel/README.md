# Paired in-process Kestrel results (d5b92cc + PairedKestrel.cs)

Library and generator code: `d5b92cc`. Harness: `Benchmarks.AspNetCore/PairedKestrel.cs`, run from the working tree and committed unchanged in `dac8009` (which changed only benchmark files and results).

Files: seq-seed{1,2,3}.csv, conc-seed{1,2,3}.csv (per batch/slice: mode, seed, payload, framing, round, position in the round's order, host, count, elapsed_ms, value = mean latency ms (seq) or requests/s (conc)); summary.md (every seed + pooled, all hosts); tables.md (compact tables used in README.md).

Contention notes: before each seed, no BenchmarkDotNet/testhost/Benchmarks process was running (only idle MSBuild node-reuse processes from other agents, about 150 s of accumulated CPU each, no growth seen); CPU load sampled at 2, 42 (before seq seed 2, probably my own previous process teardown) and 3 percent for sequential seeds, and 3, 5, 3 percent for concurrent seeds. No in-run sampling. Process affinity was pinned to logical CPUs 0-7 (mask 0xFF).
