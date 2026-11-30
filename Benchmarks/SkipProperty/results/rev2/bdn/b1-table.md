| Input | Size | Unknown value | master | branch | median ratio (3 pairs) | min..max | master-vs-master floor f2/f1 | b3 vs fast-state masters (m1,m3,f1): median, min..max | fast-state master spread (m1,m3,f1 max/min) | master correct? |
|---|---|---|---:|---:|---:|---|---:|---|---:|---|
| UTF-8 | Small_1 | none (control) | 57.4 ns | 56.0 ns | **1.014** | 0.968..1.239 | 1.030 | 1.014, 0.970..1.020 | 1.051 | yes |
| UTF-8 | Small_1 | scalar `12345` | 67.6 ns | 64.2 ns | **0.954** | 0.932..1.240 | 0.978 | 0.954, 0.949..0.982 | 1.035 | yes |
| UTF-8 | Small_1 | escaped string | 72.2 ns | 86.5 ns | 1.197 | 1.142..1.314 | 1.632 | 1.142, 1.064..1.149 | 1.080 | no (WRONG data) |
| UTF-8 | Small_1 | int array `[1,2,3,4,5]` | 66.6 ns | 74.6 ns | **0.979** | 0.935..1.121 | 1.577 | 0.971, 0.966..0.979 | 1.013 | yes |
| UTF-8 | Small_1 | array of 2 objects | 42.3 ns | 86.1 ns | 2.252 | 1.602..2.318 | 0.959 | 2.100, 2.037..2.252 | 1.105 | no (WRONG data) |
| UTF-8 | Small_1 | nested object | 81.1 ns | 78.5 ns | **0.969** | 0.786..1.529 | 1.603 | 0.955, 0.917..0.969 | 1.056 | yes |
| UTF-8 | Large_1000 | none (control) | 72.0 µs | 73.8 µs | **1.032** | 0.804..1.690 | 1.558 | 1.026, 1.018..1.032 | 1.014 | yes |
| UTF-8 | Large_1000 | scalar `12345` | 82.2 µs | 83.1 µs | **1.011** | 0.945..1.548 | 1.605 | 1.012, 1.011..1.012 | 1.002 | yes |
| UTF-8 | Large_1000 | escaped string | 79.9 µs | 94.6 µs | 1.185 | 0.992..1.645 | 1.441 | 1.177, 1.174..1.185 | 1.009 | no (WRONG data) |
| UTF-8 | Large_1000 | int array `[1,2,3,4,5]` | 83.0 µs | 85.1 µs | **1.025** | 0.787..1.682 | 1.052 | 1.025, 1.010..1.039 | 1.029 | yes |
| UTF-8 | Large_1000 | array of 2 objects | 63.9 ns | 98.4 µs | 1532x | 1259x..2158x | 1.223 | 1547x, 1532x..1603x | 1.046 | no (WRONG data) |
| UTF-8 | Large_1000 | nested object | 96.3 µs | 95.8 µs | **0.995** | 0.628..1.580 | 1.052 | 0.999, 0.995..1.013 | 1.017 | yes |
| string | Small_1 | none (control) | 58.3 ns | 56.4 ns | **0.992** | 0.967..1.396 | 0.995 | 1.015, 0.967..1.020 | 1.055 | yes |
| string | Small_1 | scalar `12345` | 64.8 ns | 65.2 ns | **0.981** | 0.891..1.046 | 1.368 | 1.034, 1.007..1.046 | 1.038 | yes |
| string | Small_1 | escaped string | 73.1 ns | 91.7 ns | 1.284 | 1.052..1.330 | 1.690 | 1.109, 1.052..1.116 | 1.060 | no (WRONG data) |
| string | Small_1 | int array `[1,2,3,4,5]` | 66.8 ns | 80.6 ns | **1.036** | 0.937..1.206 | 1.312 | 1.011, 0.963..1.036 | 1.076 | yes |
| string | Small_1 | array of 2 objects | 44.7 ns | 82.5 ns | 1.827 | 1.755..1.846 | 0.985 | 1.811, 1.763..1.827 | 1.037 | no (WRONG data) |
| string | Small_1 | nested object | 74.2 ns | 81.3 ns | **1.095** | 0.640..1.769 | 1.752 | 1.115, 1.095..1.118 | 1.021 | yes |
| string | Large_1000 | none (control) | 69.3 µs | 66.9 µs | **0.969** | 0.737..1.552 | 1.639 | 0.969, 0.966..0.989 | 1.024 | yes |
| string | Large_1000 | scalar `12345` | 83.8 µs | 80.7 µs | **0.963** | 0.825..1.577 | 1.393 | 1.034, 0.963..1.046 | 1.085 | yes |
| string | Large_1000 | escaped string | 83.2 µs | 91.2 µs | 1.066 | 0.918..1.575 | 1.151 | 1.066, 1.064..1.087 | 1.021 | no (WRONG data) |
| string | Large_1000 | int array `[1,2,3,4,5]` | 78.2 µs | 81.3 µs | **1.040** | 0.900..1.615 | 1.247 | 1.040, 1.032..1.060 | 1.027 | yes |
| string | Large_1000 | array of 2 objects | 67.5 ns | 96.1 µs | 1423x | 1151x..2203x | 1.232 | 1442x, 1423x..1479x | 1.040 | no (WRONG data) |
| string | Large_1000 | nested object | 99.4 µs | 94.3 µs | **0.968** | 0.712..1.000 | 1.053 | 0.933, 0.907..0.968 | 1.067 | yes |
