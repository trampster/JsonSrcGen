# CuriousBenchmarks A/B: JsonSrcGen 1.1.1-baseline (master) vs 1.1.1-pr77a (this branch)

DeserializationBenchmark.JsonSrcGen*, MediumRun, net10.0, 3 interleaved pairs (baseline, pr77a, ...). The models have only known properties: SkipProperty is not called, ReadToQuote is.

| Benchmark | baseline (median of 3) | pr77a (median of 3) | pr77a/baseline per pair | median ratio | min..max | baseline run spread (max/min) | Allocated |
|---|---:|---:|---|---:|---|---:|---|
| JsonSrcGenByte N=1 | 110.9 ns | 110.9 ns | 1.007, 1.023, 0.999 | 1.007 | 0.999..1.023 | 1.011 | 104 B (all runs) |
| JsonSrcGenByte N=100 | 11.02 µs | 11.19 µs | 0.996, 1.044, 1.011 | 1.011 | 0.996..1.044 | 1.020 | 9144 B (all runs) |
| JsonSrcGenByte N=1000 | 122.01 µs | 120.26 µs | 1.024, 1.004, 0.986 | 1.004 | 0.986..1.024 | 1.033 | 92048 B (all runs) |
| JsonSrcGenString N=1 | 119.2 ns | 118.8 ns | 1.016, 0.991, 1.044 | 1.016 | 0.991..1.044 | 1.027 | 104 B (all runs) |
| JsonSrcGenString N=100 | 11.44 µs | 12.08 µs | 1.056, 1.087, 1.019 | 1.056 | 1.019..1.087 | 1.010 | 9144 B (all runs) |
| JsonSrcGenString N=1000 | 125.56 µs | 127.56 µs | 0.988, 1.018, 1.016 | 1.016 | 0.988..1.018 | 1.024 | 92048 B (all runs) |

SerializationBenchmark.JsonSrcGen*, one run per variant (serialization code is unchanged; sanity check only):

| Benchmark | baseline | pr77a | pr77a/baseline | Allocated |
|---|---:|---:|---:|---|
| Serialization JsonSrcGenByte N=1 | 85.1 ns | 84.7 ns | 0.996 | 96 B (both) |
| Serialization JsonSrcGenByte N=100 | 6730.8 ns | 6744.4 ns | 1.002 | 6888 B (both) |
| Serialization JsonSrcGenByte N=1000 | 83.94 µs | 84.74 µs | 1.010 | 69064 B (both) |
| Serialization JsonSrcGenString N=1 | 64.0 ns | 63.6 ns | 0.994 | 152 B (both) |
| Serialization JsonSrcGenString N=100 | 6050.0 ns | 6143.4 ns | 1.015 | 13744 B (both) |
| Serialization JsonSrcGenString N=1000 | 212.53 µs | 206.92 µs | 0.974 | 138148 B (both) |
