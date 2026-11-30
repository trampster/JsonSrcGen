### Sequential (mean latency per ~50 ms batch; ratio = host / base, <1 means faster than base)

Pooled over 3 seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.

| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |
|---|---|---|---|---|---|---|---|
| Large_1000Items | chunked | A | C | 1.541 | 1.472..1.622 | 0.551..3.142 | 1.513..1.574 |
| Large_1000Items | chunked | A2 | A | 1.004 | 0.967..1.045 | 0.342..5.538 | 0.985..1.016 |
| Large_1000Items | chunked | C | A | 0.649 | 0.617..0.680 | 0.318..1.816 | 0.635..0.661 |
| Large_1000Items | chunked | C_VJ | A | 0.819 | 0.770..0.910 | 0.371..2.449 | 0.798..0.900 |
| Large_1000Items | chunked | C_VJ | C | 1.277 | 1.182..1.362 | 0.367..6.769 | 1.262..1.312 |
| Large_1000Items | fixed | A | C | 1.468 | 1.391..1.543 | 0.587..5.526 | 1.442..1.544 |
| Large_1000Items | fixed | A2 | A | 1.010 | 0.984..1.059 | 0.269..3.179 | 1.004..1.052 |
| Large_1000Items | fixed | C | A | 0.681 | 0.648..0.719 | 0.181..1.704 | 0.648..0.693 |
| Large_1000Items | fixed | C_VJ | A | 0.920 | 0.860..0.973 | 0.211..6.053 | 0.875..0.964 |
| Large_1000Items | fixed | C_VJ | C | 1.367 | 1.258..1.445 | 0.732..4.340 | 1.272..1.425 |
| Small_1Item | chunked | A | C | 1.128 | 0.958..1.255 | 0.006..17.641 | 1.128..1.165 |
| Small_1Item | chunked | A2 | A | 0.988 | 0.854..1.082 | 0.057..13.216 | 0.934..0.997 |
| Small_1Item | chunked | C | A | 0.886 | 0.797..1.044 | 0.057..164.722 | 0.858..0.887 |
| Small_1Item | chunked | C_VJ | A | 0.919 | 0.857..1.114 | 0.057..9.794 | 0.911..0.990 |
| Small_1Item | chunked | C_VJ | C | 1.027 | 0.987..1.169 | 0.005..7.379 | 1.016..1.152 |
| Small_1Item | fixed | A | C | 1.091 | 1.022..1.145 | 0.222..7.069 | 1.070..1.108 |
| Small_1Item | fixed | A2 | A | 0.992 | 0.897..1.055 | 0.167..4.098 | 0.975..0.993 |
| Small_1Item | fixed | C | A | 0.917 | 0.873..0.979 | 0.141..4.509 | 0.903..0.935 |
| Small_1Item | fixed | C_VJ | A | 0.941 | 0.856..1.011 | 0.175..15.009 | 0.933..1.010 |
| Small_1Item | fixed | C_VJ | C | 1.018 | 0.932..1.106 | 0.176..13.219 | 0.980..1.051 |

Absolute medians per host (mean ms/request) and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):

| Payload | Request | A | A2 | C | C_VJ |
|---|---|---|---|---|---|
| Large_1000Items | chunked | 1.183 (26.0/26.0/25.77) | 1.195 (27.6/27.6/27.60) | 0.754 (32.3/29.5/29.01) | 0.9538 (28.3/27.2/26.54) |
| Large_1000Items | fixed | 1.287 (44.9/43.9/41.43) | 1.29 (44.8/43.6/41.99) | 0.8759 (49.1/45.1/44.22) | 1.13 (46.1/43.9/41.74) |
| Small_1Item | chunked | 0.1301 (0.0/0.0/0.00) | 0.1215 (0.0/0.0/0.00) | 0.1168 (0.0/0.0/0.00) | 0.1238 (0.0/0.0/0.00) |
| Small_1Item | fixed | 0.109 (0.0/0.0/0.00) | 0.1015 (0.0/0.0/0.00) | 0.09612 (0.0/0.0/0.00) | 0.1021 (0.0/0.0/0.00) |

### Concurrent, 64 clients (requests completed per fixed slice; ratio = host / base, >1 means more throughput than base)

Pooled over 3 seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.

| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |
|---|---|---|---|---|---|---|---|
| Large_1000Items | chunked | A | C | 0.627 | 0.585..0.686 | 0.337..1.148 | 0.604..0.661 |
| Large_1000Items | chunked | A2 | A | 0.993 | 0.890..1.077 | 0.133..2.344 | 0.930..1.005 |
| Large_1000Items | chunked | C | A | 1.596 | 1.458..1.708 | 0.871..2.969 | 1.512..1.655 |
| Large_1000Items | chunked | C_VJ | A | 1.344 | 1.245..1.461 | 0.902..2.588 | 1.304..1.374 |
| Large_1000Items | chunked | C_VJ | C | 0.846 | 0.792..0.916 | 0.643..1.563 | 0.840..0.868 |
| Large_1000Items | fixed | A | C | 0.683 | 0.601..0.743 | 0.309..2.058 | 0.677..0.702 |
| Large_1000Items | fixed | A2 | A | 0.987 | 0.882..1.098 | 0.252..2.044 | 0.970..1.020 |
| Large_1000Items | fixed | C | A | 1.464 | 1.346..1.663 | 0.486..3.240 | 1.425..1.477 |
| Large_1000Items | fixed | C_VJ | A | 1.289 | 1.144..1.406 | 0.256..3.672 | 1.263..1.315 |
| Large_1000Items | fixed | C_VJ | C | 0.857 | 0.772..0.919 | 0.115..2.136 | 0.854..0.864 |
| Small_1Item | chunked | A | C | 0.951 | 0.919..1.008 | 0.368..2.045 | 0.942..0.959 |
| Small_1Item | chunked | A2 | A | 0.994 | 0.939..1.030 | 0.282..1.626 | 0.986..1.004 |
| Small_1Item | chunked | C | A | 1.052 | 0.992..1.089 | 0.489..2.721 | 1.043..1.062 |
| Small_1Item | chunked | C_VJ | A | 1.042 | 0.983..1.105 | 0.413..2.398 | 1.038..1.056 |
| Small_1Item | chunked | C_VJ | C | 0.986 | 0.933..1.046 | 0.656..1.741 | 0.984..0.986 |
| Small_1Item | fixed | A | C | 0.958 | 0.897..1.034 | 0.241..8.317 | 0.944..1.083 |
| Small_1Item | fixed | A2 | A | 0.996 | 0.924..1.049 | 0.200..2.370 | 0.923..1.016 |
| Small_1Item | fixed | C | A | 1.044 | 0.967..1.115 | 0.120..4.142 | 0.923..1.059 |
| Small_1Item | fixed | C_VJ | A | 1.037 | 0.961..1.133 | 0.147..3.384 | 1.001..1.058 |
| Small_1Item | fixed | C_VJ | C | 1.004 | 0.947..1.098 | 0.225..8.918 | 0.989..1.131 |

Absolute medians per host (requests/s) and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):

| Payload | Request | A | A2 | C | C_VJ |
|---|---|---|---|---|---|
| Large_1000Items | chunked | 1805 (20.2/17.7/6.02) | 1720 (20.0/17.7/5.91) | 2815 (17.9/16.3/4.40) | 2400 (18.9/17.0/5.36) |
| Large_1000Items | fixed | 1975 (20.1/17.7/6.40) | 1850 (20.4/18.0/6.50) | 2955 (18.3/16.5/5.09) | 2510 (19.0/17.0/5.74) |
| Small_1Item | chunked | 6.145E+04 (0.7/0.3/0.00) | 6.057E+04 (0.7/0.2/0.00) | 6.494E+04 (0.6/0.2/0.00) | 6.395E+04 (0.6/0.3/0.00) |
| Small_1Item | fixed | 4.52E+04 (0.6/0.4/0.00) | 4.778E+04 (0.6/0.4/0.00) | 4.682E+04 (0.5/0.4/0.00) | 4.774E+04 (0.5/0.4/0.00) |

