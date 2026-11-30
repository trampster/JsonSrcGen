# Benchmarks/SkipProperty CoreDeserialize, 3 interleaved master/branch process pairs (MediumRun, --affinity 4095)

| Input | Size | Unknown value | master (median of 3) | branch (median of 3) | branch/master per pair | median ratio | min..max | master run spread (max/min) |
|---|---|---|---:|---:|---|---:|---|---:|
| Utf8 | Small_1 | None_Control | 57.0 ns | 56.6 ns | 1.001, 0.993, 0.939 | 0.993 | 0.939..1.001 | 1.045 |
| Utf8 | Small_1 | Scalar | 66.6 ns | 63.6 ns | 0.924, 0.979, 0.955 | 0.955 | 0.924..0.979 | 1.046 |
| Utf8 | Small_1 | EscapedString | 66.8 ns | 79.4 ns | 1.149, 1.191, 1.176 | 1.176 | 1.149..1.191 | 1.043 |
| Utf8 | Small_1 | IntArray | 67.4 ns | 70.8 ns | 1.069, 1.002, 1.063 | 1.063 | 1.002..1.069 | 1.028 |
| Utf8 | Small_1 | ObjectArray | 41.3 ns | 88.3 ns | 2.139, 2.258, 2.089 | 2.139 | 2.089..2.258 | 1.033 |
| Utf8 | Small_1 | NestedObject | 80.3 ns | 77.7 ns | 0.968, 1.024, 0.942 | 0.968 | 0.942..1.024 | 1.025 |
| Utf8 | Large_1000 | None_Control | 73.7 µs | 74.8 µs | 1.015, 1.010, 1.012 | 1.012 | 1.010..1.015 | 1.019 |
| Utf8 | Large_1000 | Scalar | 84.3 µs | 83.0 µs | 0.984, 0.975, 1.027 | 0.984 | 0.975..1.027 | 1.027 |
| Utf8 | Large_1000 | EscapedString | 83.1 µs | 97.7 µs | 1.163, 1.176, 1.186 | 1.176 | 1.163..1.186 | 1.063 |
| Utf8 | Large_1000 | IntArray | 84.7 µs | 87.0 µs | 1.015, 1.029, 1.036 | 1.029 | 1.015..1.036 | 1.009 |
| Utf8 | Large_1000 | ObjectArray | 63.3 ns | 101.5 µs | 1658.338, 1603.520, 1563.602 | 1603.520 | 1563.602..1658.338 | 1.021 |
| Utf8 | Large_1000 | NestedObject | 95.1 µs | 97.3 µs | 1.025, 1.019, 0.985 | 1.019 | 0.985..1.025 | 1.004 |
| String | Small_1 | None_Control | 56.2 ns | 57.0 ns | 0.984, 1.015, 1.052 | 1.015 | 0.984..1.052 | 1.047 |
| String | Small_1 | Scalar | 64.2 ns | 70.0 ns | 1.086, 1.112, 1.092 | 1.092 | 1.086..1.112 | 1.036 |
| String | Small_1 | EscapedString | 71.9 ns | 85.0 ns | 1.177, 1.185, 1.118 | 1.177 | 1.118..1.185 | 1.021 |
| String | Small_1 | IntArray | 69.8 ns | 71.1 ns | 0.965, 1.099, 0.959 | 0.965 | 0.959..1.099 | 1.164 |
| String | Small_1 | ObjectArray | 42.3 ns | 81.4 ns | 1.946, 1.914, 1.960 | 1.946 | 1.914..1.960 | 1.013 |
| String | Small_1 | NestedObject | 73.4 ns | 85.4 ns | 1.163, 1.093, 1.168 | 1.163 | 1.093..1.168 | 1.031 |
| String | Large_1000 | None_Control | 69.1 µs | 68.3 µs | 0.981, 0.998, 0.989 | 0.989 | 0.981..0.998 | 1.009 |
| String | Large_1000 | Scalar | 80.4 µs | 80.9 µs | 0.708, 1.007, 0.981 | 0.981 | 0.708..1.007 | 1.445 |
| String | Large_1000 | EscapedString | 85.9 µs | 93.9 µs | 1.094, 1.021, 1.131 | 1.094 | 1.021..1.131 | 1.054 |
| String | Large_1000 | IntArray | 80.0 µs | 81.7 µs | 0.986, 1.048, 1.001 | 1.001 | 0.986..1.048 | 1.036 |
| String | Large_1000 | ObjectArray | 66.8 ns | 97.9 µs | 1436.270, 1485.986, 1475.808 | 1475.808 | 1436.270..1485.986 | 1.064 |
| String | Large_1000 | NestedObject | 97.5 µs | 91.8 µs | 0.969, 0.952, 0.929 | 0.952 | 0.929..0.969 | 1.071 |
