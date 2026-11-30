| Benchmark | baseline (median of 3) | pr77b (median of 3) | pr77b/baseline per pair | median ratio | min..max | baseline run spread (max/min) | Allocated |
|---|---:|---:|---|---:|---|---:|---|
| JsonSrcGenByte N=1 | 176.2 ns | 174.8 ns | 1.365, 1.187, 0.545 | 1.187 | 0.545..1.365 | 1.529 | 104 B (all runs) |
| JsonSrcGenByte N=100 | 17.54 µs | 17.68 µs | 1.270, 1.009, 0.756 | 1.009 | 0.756..1.270 | 1.383 | 9144 B (all runs) |
| JsonSrcGenByte N=1000 | 185.78 µs | 231.46 µs | 1.314, 1.246, 0.755 | 1.246 | 0.755..1.314 | 1.161 | 92048 B (all runs) |
| JsonSrcGenString N=1 | 171.1 ns | 205.9 ns | 1.231, 0.935, 1.276 | 1.231 | 0.935..1.276 | 1.323 | 104 B (all runs) |
| JsonSrcGenString N=100 | 19.86 µs | 22.48 µs | 1.194, 0.986, 1.071 | 1.071 | 0.986..1.194 | 1.284 | 9144 B (all runs) |
| JsonSrcGenString N=1000 | 212.93 µs | 191.54 µs | 1.124, 0.900, 0.856 | 0.900 | 0.856..1.124 | 1.396 | 92048 B (all runs) |
