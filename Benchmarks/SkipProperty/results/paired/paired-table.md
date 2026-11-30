# Paired in-process A/B (A = master, B = branch, C = master again), 5 processes x 31 rounds, --affinity 4095

Medians of the per-process medians; min..max across processes. The Id/count columns only catch truncation; see verify-*.txt for the full value check.

| Input | Size | Unknown value | n | A ns/op | B/A median | B/A min..max | C/A median | C/A min..max | A | B |
|---|---|---|---:|---:|---:|---|---:|---|---|---|
| Utf8 | Small_1 | None_Control | 5 | 58.2 | 1.022 | 0.999..1.089 | 1.014 | 0.932..1.053 | OK | OK |
| Utf8 | Small_1 | Scalar | 5 | 68.2 | 1.008 | 0.993..1.092 | 1.003 | 0.888..1.030 | OK | OK |
| Utf8 | Small_1 | EscapedString | 5 | 77.0 | 0.988 | 0.978..1.151 | 1.003 | 0.913..1.034 | OK | OK |
| Utf8 | Small_1 | IntArray | 5 | 74.8 | 0.979 | 0.961..1.063 | 0.999 | 0.915..1.010 | OK | OK |
| Utf8 | Small_1 | ObjectArray | 5 | 54.1 | 1.554 | 1.482..1.628 | 0.970 | 0.891..0.997 | OK | OK |
| Utf8 | Small_1 | NestedObject | 5 | 86.2 | 0.978 | 0.939..1.051 | 1.029 | 0.929..1.122 | OK | OK |
| Utf8 | Large_1000 | None_Control | 5 | 84198.4 | 1.005 | 0.999..1.016 | 0.999 | 0.989..1.005 | OK | OK |
| Utf8 | Large_1000 | Scalar | 5 | 99027.3 | 0.991 | 0.987..0.993 | 1.000 | 0.992..1.002 | OK | OK |
| Utf8 | Large_1000 | EscapedString | 5 | 102706.2 | 1.034 | 1.027..1.050 | 0.998 | 0.997..1.002 | OK | OK |
| Utf8 | Large_1000 | IntArray | 5 | 103151.6 | 0.982 | 0.975..0.995 | 0.997 | 0.988..1.003 | OK | OK |
| Utf8 | Large_1000 | ObjectArray | 5 | 101.6 | 1122.526 | 1066.164..1133.463 | 0.992 | 0.978..1.008 | WRONG | OK |
| Utf8 | Large_1000 | NestedObject | 5 | 111932.0 | 0.989 | 0.979..0.995 | 1.000 | 0.997..1.005 | OK | OK |
| String | Small_1 | None_Control | 5 | 59.6 | 0.973 | 0.919..1.044 | 0.985 | 0.934..1.087 | OK | OK |
| String | Small_1 | Scalar | 5 | 69.5 | 0.981 | 0.968..1.006 | 0.973 | 0.971..1.080 | OK | OK |
| String | Small_1 | EscapedString | 5 | 76.3 | 1.037 | 1.006..1.042 | 1.017 | 0.983..1.176 | OK | OK |
| String | Small_1 | IntArray | 5 | 71.3 | 0.977 | 0.957..1.037 | 1.012 | 0.967..1.091 | OK | OK |
| String | Small_1 | ObjectArray | 5 | 53.4 | 1.691 | 1.622..1.776 | 1.025 | 0.989..1.114 | OK | OK |
| String | Small_1 | NestedObject | 5 | 86.0 | 1.000 | 0.948..1.050 | 1.074 | 0.906..1.168 | OK | OK |
| String | Large_1000 | None_Control | 5 | 70608.6 | 0.971 | 0.944..1.050 | 0.998 | 0.948..1.030 | OK | OK |
| String | Large_1000 | Scalar | 5 | 79182.8 | 0.980 | 0.917..1.079 | 1.016 | 0.937..1.078 | OK | OK |
| String | Large_1000 | EscapedString | 5 | 88964.1 | 0.990 | 0.923..1.096 | 1.000 | 0.982..1.123 | OK | OK |
| String | Large_1000 | IntArray | 5 | 83053.1 | 0.966 | 0.924..1.059 | 1.009 | 0.958..1.065 | OK | OK |
| String | Large_1000 | ObjectArray | 5 | 95.3 | 1014.541 | 948.705..1062.933 | 0.984 | 0.959..1.008 | WRONG | OK |
| String | Large_1000 | NestedObject | 5 | 94759.4 | 0.960 | 0.930..1.008 | 1.077 | 0.932..1.120 | OK | OK |
