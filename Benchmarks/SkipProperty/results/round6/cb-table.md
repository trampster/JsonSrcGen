| Benchmark | R1 baseline | R2 pr50d | R3 baseline | R4 pr50d | ratio pr50d/baseline | pair R2/R1 / R4/R3 | verdict | Allocated |
|---|---|---|---|---|---|---|---|---|
| Deserialization JsonSrcGenByte N=1 | 99.7 ns ± 4.4 ns | 95.1 ns ± 2.5 ns | 95.4 ns ± 1.2 ns | 96.2 ns ± 1.1 ns | 0.980 ± 0.027 | 0.954 / 1.008 | no measurable difference | 104 B (identical in all 4) |
| Deserialization JsonSrcGenByte N=100 | 9.84 µs ± 502.4 ns | 10.02 µs ± 608.5 ns | 10.34 µs ± 461.0 ns | 10.09 µs ± 500.6 ns | 0.996 ± 0.052 | 1.018 / 0.976 | no measurable difference | 9144 B (identical in all 4) |
| Deserialization JsonSrcGenByte N=1000 | 101.16 µs ± 3.12 µs | 105.82 µs ± 1.11 µs | 108.07 µs ± 816.8 ns | 102.09 µs ± 1.00 µs | 0.994 ± 0.017 | 1.046 / 0.945 | no measurable difference | 92048 B (identical in all 4) |
| Deserialization JsonSrcGenString N=1 | 107.3 ns ± 5.6 ns | 107.0 ns ± 6.4 ns | 112.5 ns ± 11.0 ns | 104.9 ns ± 5.4 ns | 0.964 ± 0.066 | 0.997 / 0.933 | no measurable difference | 104 B (identical in all 4) |
| Deserialization JsonSrcGenString N=100 | 9.91 µs ± 382.9 ns | 9.95 µs ± 38.7 ns | 10.17 µs ± 155.5 ns | 10.07 µs ± 228.6 ns | 0.997 ± 0.024 | 1.004 / 0.990 | no measurable difference | 9144 B (identical in all 4) |
| Deserialization JsonSrcGenString N=1000 | 110.56 µs ± 2.26 µs | 110.90 µs ± 5.27 µs | 117.33 µs ± 5.17 µs | 119.16 µs ± 8.80 µs | 1.010 ± 0.051 | 1.003 / 1.016 | no measurable difference | 92048 B (identical in all 4) |
