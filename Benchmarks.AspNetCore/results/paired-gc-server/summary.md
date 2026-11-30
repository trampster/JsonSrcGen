### Sequential (mean latency per ~50 ms batch; ratio = host / base, <1 means faster than base)

Pooled over 3 seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.

| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |
|---|---|---|---|---|---|---|---|
| Large_1000Items | chunked | A | C | 1.449 | 1.041..1.626 | 0.497..4.547 | 1.126..1.559 |
| Large_1000Items | chunked | A2 | A | 1.016 | 0.921..1.199 | 0.316..2.215 | 0.991..1.050 |
| Large_1000Items | chunked | B | A | 0.972 | 0.895..1.059 | 0.312..1.948 | 0.958..0.992 |
| Large_1000Items | chunked | B | C | 1.428 | 1.015..1.580 | 0.456..2.749 | 1.150..1.530 |
| Large_1000Items | chunked | C | A | 0.690 | 0.615..0.960 | 0.220..2.011 | 0.642..0.888 |
| Large_1000Items | fixed | A | C | 1.327 | 0.912..1.562 | 0.440..3.484 | 0.993..1.441 |
| Large_1000Items | fixed | A2 | A | 1.004 | 0.895..1.071 | 0.430..2.142 | 0.990..1.020 |
| Large_1000Items | fixed | B | A | 0.992 | 0.873..1.091 | 0.408..2.204 | 0.982..0.998 |
| Large_1000Items | fixed | B | C | 1.319 | 0.900..1.528 | 0.406..3.262 | 1.010..1.353 |
| Large_1000Items | fixed | C | A | 0.754 | 0.640..1.096 | 0.287..2.273 | 0.694..1.007 |
| Small_1Item | chunked | A | C | 1.083 | 1.045..1.122 | 0.762..1.691 | 1.045..1.107 |
| Small_1Item | chunked | A2 | A | 1.007 | 0.978..1.035 | 0.746..1.825 | 1.000..1.030 |
| Small_1Item | chunked | B | A | 0.992 | 0.971..1.033 | 0.728..1.626 | 0.980..1.012 |
| Small_1Item | chunked | B | C | 1.076 | 1.038..1.114 | 0.790..1.826 | 1.052..1.092 |
| Small_1Item | chunked | C | A | 0.923 | 0.891..0.957 | 0.591..1.312 | 0.903..0.957 |
| Small_1Item | fixed | A | C | 1.077 | 1.021..1.123 | 0.832..1.540 | 1.069..1.099 |
| Small_1Item | fixed | A2 | A | 0.994 | 0.962..1.036 | 0.738..1.390 | 0.990..1.004 |
| Small_1Item | fixed | B | A | 0.997 | 0.963..1.034 | 0.629..1.233 | 0.993..1.006 |
| Small_1Item | fixed | B | C | 1.078 | 1.029..1.126 | 0.821..1.406 | 1.056..1.099 |
| Small_1Item | fixed | C | A | 0.928 | 0.890..0.980 | 0.649..1.202 | 0.910..0.935 |

Absolute medians per host (mean ms/request) and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):

| Payload | Request | A | A2 | B | C |
|---|---|---|---|---|---|
| Large_1000Items | chunked | 1.024 (3.3/3.3/3.35) | 1.045 (6.0/6.0/5.98) | 1.013 (3.6/3.6/3.61) | 0.7881 (6.1/6.1/6.12) |
| Large_1000Items | fixed | 0.9678 (3.9/3.9/3.91) | 0.9556 (3.0/3.0/3.05) | 0.9457 (4.0/4.0/4.01) | 0.7747 (7.0/7.0/7.01) |
| Small_1Item | chunked | 0.08596 (3.1/0.0/0.00) | 0.08641 (3.0/0.0/0.00) | 0.08563 (3.3/0.0/0.00) | 0.07963 (3.1/0.0/0.00) |
| Small_1Item | fixed | 0.1127 (2.5/0.0/0.00) | 0.1108 (2.6/0.0/0.00) | 0.1106 (2.6/0.0/0.00) | 0.1049 (2.3/0.0/0.00) |

### Concurrent, 64 clients (requests completed per fixed slice; ratio = host / base, >1 means more throughput than base)

Pooled over 3 seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.

| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |
|---|---|---|---|---|---|---|---|
| Large_1000Items | chunked | A | C | 0.639 | 0.566..0.737 | 0.258..1.197 | 0.589..0.678 |
| Large_1000Items | chunked | A2 | A | 0.968 | 0.879..1.101 | 0.465..2.108 | 0.949..0.995 |
| Large_1000Items | chunked | B | A | 1.000 | 0.900..1.154 | 0.395..1.706 | 0.993..1.034 |
| Large_1000Items | chunked | B | C | 0.642 | 0.569..0.733 | 0.252..1.183 | 0.613..0.682 |
| Large_1000Items | chunked | C | A | 1.564 | 1.357..1.766 | 0.836..3.882 | 1.476..1.697 |
| Large_1000Items | fixed | A | C | 0.631 | 0.575..0.693 | 0.452..1.156 | 0.627..0.635 |
| Large_1000Items | fixed | A2 | A | 1.022 | 0.956..1.095 | 0.331..1.714 | 1.012..1.048 |
| Large_1000Items | fixed | B | A | 1.040 | 0.957..1.130 | 0.710..1.656 | 1.000..1.082 |
| Large_1000Items | fixed | B | C | 0.636 | 0.585..0.720 | 0.480..1.105 | 0.610..0.649 |
| Large_1000Items | fixed | C | A | 1.584 | 1.442..1.738 | 0.865..2.211 | 1.575..1.595 |
| Small_1Item | chunked | A | C | 0.947 | 0.929..0.960 | 0.664..1.401 | 0.929..0.953 |
| Small_1Item | chunked | A2 | A | 0.997 | 0.975..1.019 | 0.823..1.444 | 0.994..1.004 |
| Small_1Item | chunked | B | A | 1.005 | 0.982..1.019 | 0.671..1.415 | 1.001..1.007 |
| Small_1Item | chunked | B | C | 0.952 | 0.938..0.964 | 0.571..1.177 | 0.943..0.958 |
| Small_1Item | chunked | C | A | 1.056 | 1.042..1.076 | 0.714..1.507 | 1.049..1.077 |
| Small_1Item | fixed | A | C | 0.944 | 0.918..0.973 | 0.715..1.386 | 0.942..0.950 |
| Small_1Item | fixed | A2 | A | 1.006 | 0.978..1.031 | 0.536..1.214 | 1.000..1.013 |
| Small_1Item | fixed | B | A | 1.000 | 0.970..1.032 | 0.799..1.217 | 0.990..1.005 |
| Small_1Item | fixed | B | C | 0.945 | 0.918..0.971 | 0.714..1.289 | 0.945..0.950 |
| Small_1Item | fixed | C | A | 1.059 | 1.027..1.090 | 0.722..1.399 | 1.053..1.062 |

Absolute medians per host (requests/s) and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):

| Payload | Request | A | A2 | B | C |
|---|---|---|---|---|---|
| Large_1000Items | chunked | 2065 (5.3/4.6/3.57) | 2025 (5.2/4.3/3.30) | 2055 (5.7/4.4/3.58) | 3140 (5.0/3.9/2.97) |
| Large_1000Items | fixed | 2245 (5.6/4.6/3.54) | 2260 (5.5/4.4/3.48) | 2275 (5.4/4.3/3.28) | 3495 (4.4/3.7/2.80) |
| Small_1Item | chunked | 5.412E+04 (0.2/0.0/0.00) | 5.404E+04 (0.2/0.0/0.00) | 5.429E+04 (0.2/0.0/0.00) | 5.704E+04 (0.2/0.0/0.00) |
| Small_1Item | fixed | 4.816E+04 (0.3/0.0/0.00) | 4.818E+04 (0.3/0.0/0.00) | 4.916E+04 (0.3/0.0/0.00) | 4.83E+04 (0.3/0.0/0.01) |

