### Sequential (mean latency per ~50 ms batch; ratio = host / base, <1 means faster than base)

Pooled over 3 seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.

| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |
|---|---|---|---|---|---|---|---|
| Large_1000Items | chunked | A | C | 1.524 | 1.467..1.601 | 1.273..1.918 | 1.504..1.551 |
| Large_1000Items | chunked | A2 | A | 0.996 | 0.952..1.042 | 0.849..1.309 | 0.979..1.011 |
| Large_1000Items | chunked | B | A | 0.985 | 0.939..1.026 | 0.728..1.195 | 0.966..0.990 |
| Large_1000Items | chunked | B | C | 1.506 | 1.438..1.578 | 1.246..1.875 | 1.477..1.515 |
| Large_1000Items | chunked | C | A | 0.656 | 0.625..0.682 | 0.521..0.785 | 0.645..0.665 |
| Large_1000Items | fixed | A | C | 1.470 | 1.403..1.545 | 1.226..1.916 | 1.433..1.480 |
| Large_1000Items | fixed | A2 | A | 1.007 | 0.957..1.050 | 0.806..1.297 | 1.002..1.020 |
| Large_1000Items | fixed | B | A | 0.986 | 0.947..1.028 | 0.741..1.367 | 0.970..1.011 |
| Large_1000Items | fixed | B | C | 1.442 | 1.388..1.510 | 1.237..1.990 | 1.419..1.481 |
| Large_1000Items | fixed | C | A | 0.680 | 0.647..0.713 | 0.522..0.815 | 0.676..0.698 |
| Small_1Item | chunked | A | C | 1.084 | 1.042..1.138 | 0.687..1.568 | 1.061..1.108 |
| Small_1Item | chunked | A2 | A | 0.992 | 0.952..1.039 | 0.729..1.326 | 0.983..0.993 |
| Small_1Item | chunked | B | A | 0.987 | 0.945..1.029 | 0.759..1.566 | 0.982..0.991 |
| Small_1Item | chunked | B | C | 1.066 | 1.034..1.112 | 0.851..1.652 | 1.052..1.075 |
| Small_1Item | chunked | C | A | 0.923 | 0.879..0.960 | 0.638..1.455 | 0.902..0.942 |
| Small_1Item | fixed | A | C | 1.065 | 1.009..1.136 | 0.750..1.633 | 1.053..1.074 |
| Small_1Item | fixed | A2 | A | 1.000 | 0.940..1.064 | 0.648..2.143 | 0.969..1.010 |
| Small_1Item | fixed | B | A | 0.983 | 0.912..1.043 | 0.624..1.587 | 0.961..0.999 |
| Small_1Item | fixed | B | C | 1.055 | 0.995..1.100 | 0.690..1.463 | 1.039..1.063 |
| Small_1Item | fixed | C | A | 0.939 | 0.880..0.991 | 0.612..1.333 | 0.931..0.950 |

Absolute medians per host (mean ms/request) and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):

| Payload | Request | A | A2 | B | C |
|---|---|---|---|---|---|
| Large_1000Items | chunked | 1.102 (0.0/0.0/0.00) | 1.117 (0.0/0.0/0.00) | 1.09 (0.0/0.0/0.00) | 0.7166 (0.0/0.0/0.00) |
| Large_1000Items | fixed | 1.005 (0.0/0.0/0.00) | 1.022 (0.0/0.0/0.00) | 1.015 (0.0/0.0/0.00) | 0.6868 (0.0/0.0/0.00) |
| Small_1Item | chunked | 0.08979 (0.0/0.0/0.00) | 0.0898 (0.0/0.0/0.00) | 0.08891 (0.0/0.0/0.00) | 0.08346 (0.0/0.0/0.00) |
| Small_1Item | fixed | 0.09497 (0.0/0.0/0.00) | 0.09347 (0.0/0.0/0.00) | 0.09134 (0.0/0.0/0.00) | 0.08919 (0.0/0.0/0.00) |

### Concurrent, 64 clients (requests completed per fixed slice; ratio = host / base, >1 means more throughput than base)

Pooled over 3 seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.

| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |
|---|---|---|---|---|---|---|---|
| Large_1000Items | chunked | A | C | 0.616 | 0.578..0.656 | 0.224..0.992 | 0.610..0.649 |
| Large_1000Items | chunked | A2 | A | 1.006 | 0.959..1.071 | 0.566..2.162 | 0.997..1.024 |
| Large_1000Items | chunked | B | A | 0.999 | 0.952..1.076 | 0.567..2.339 | 0.987..1.029 |
| Large_1000Items | chunked | B | C | 0.621 | 0.589..0.669 | 0.184..1.062 | 0.613..0.652 |
| Large_1000Items | chunked | C | A | 1.623 | 1.525..1.730 | 1.008..4.456 | 1.540..1.639 |
| Large_1000Items | fixed | A | C | 0.707 | 0.633..0.780 | 0.355..1.729 | 0.692..0.724 |
| Large_1000Items | fixed | A2 | A | 1.027 | 0.912..1.135 | 0.564..1.701 | 1.024..1.044 |
| Large_1000Items | fixed | B | A | 0.998 | 0.902..1.068 | 0.639..1.821 | 0.984..1.012 |
| Large_1000Items | fixed | B | C | 0.713 | 0.639..0.792 | 0.252..1.245 | 0.693..0.731 |
| Large_1000Items | fixed | C | A | 1.414 | 1.282..1.581 | 0.578..2.814 | 1.382..1.445 |
| Small_1Item | chunked | A | C | 0.951 | 0.918..1.013 | 0.262..2.401 | 0.949..1.010 |
| Small_1Item | chunked | A2 | A | 0.995 | 0.926..1.028 | 0.622..3.451 | 0.918..1.008 |
| Small_1Item | chunked | B | A | 0.993 | 0.921..1.017 | 0.228..2.544 | 0.965..0.999 |
| Small_1Item | chunked | B | C | 0.944 | 0.893..0.983 | 0.325..2.894 | 0.937..0.954 |
| Small_1Item | chunked | C | A | 1.051 | 0.987..1.089 | 0.416..3.813 | 0.990..1.053 |
| Small_1Item | fixed | A | C | 0.956 | 0.904..1.000 | 0.378..2.138 | 0.944..0.968 |
| Small_1Item | fixed | A2 | A | 1.003 | 0.955..1.082 | 0.375..2.224 | 0.988..1.024 |
| Small_1Item | fixed | B | A | 1.002 | 0.964..1.055 | 0.638..1.920 | 0.987..1.025 |
| Small_1Item | fixed | B | C | 0.964 | 0.925..1.014 | 0.503..1.772 | 0.955..0.971 |
| Small_1Item | fixed | C | A | 1.046 | 1.000..1.106 | 0.468..2.647 | 1.033..1.059 |

Absolute medians per host (requests/s) and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):

| Payload | Request | A | A2 | B | C |
|---|---|---|---|---|---|
| Large_1000Items | chunked | 2905 (4.3/3.1/3.12) | 3055 (4.3/3.1/3.12) | 3020 (4.3/3.1/3.11) | 4980 (4.3/3.1/2.51) |
| Large_1000Items | fixed | 2145 (4.2/3.2/3.19) | 2225 (4.3/3.4/3.36) | 2135 (4.1/3.2/3.15) | 2985 (4.6/3.0/2.97) |
| Small_1Item | chunked | 3.942E+04 (0.2/0.0/0.00) | 4.28E+04 (0.2/0.0/0.00) | 3.781E+04 (0.2/0.0/0.00) | 4.108E+04 (0.1/0.0/0.00) |
| Small_1Item | fixed | 4.678E+04 (0.2/0.0/0.00) | 4.808E+04 (0.1/0.0/0.00) | 4.878E+04 (0.1/0.0/0.00) | 4.821E+04 (0.1/0.0/0.00) |

