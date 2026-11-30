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
