### Sequential (mean latency per ~50 ms batch; ratio = host / base, <1 means faster than base)

Pooled over 1 seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.

| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |
|---|---|---|---|---|---|---|---|
| Large_1000Items | chunked | A | C | 1.544 | 1.513..1.565 | 1.386..1.627 | 1.544..1.544 |
| Large_1000Items | chunked | A2 | A | 0.998 | 0.987..1.010 | 0.970..1.029 | 0.998..0.998 |
| Large_1000Items | chunked | C | A | 0.648 | 0.639..0.661 | 0.615..0.722 | 0.648..0.648 |
| Large_1000Items | chunked | C_PIPE | A | 0.648 | 0.641..0.662 | 0.601..0.692 | 0.648..0.648 |
| Large_1000Items | chunked | C_PIPE | C | 1.000 | 0.985..1.010 | 0.908..1.069 | 1.000..1.000 |
| Large_1000Items | chunked | C_CL | A | 0.633 | 0.622..0.647 | 0.591..0.688 | 0.633..0.633 |
| Large_1000Items | chunked | C_CL | C | 0.972 | 0.959..0.996 | 0.889..1.068 | 0.972..0.972 |
| Large_1000Items | chunked | C_CL | C_PIPE | 0.974 | 0.963..0.999 | 0.912..1.096 | 0.974..0.974 |
| Large_1000Items | fixed | A | C | 1.475 | 1.442..1.502 | 1.352..1.568 | 1.475..1.475 |
| Large_1000Items | fixed | A2 | A | 1.000 | 0.983..1.017 | 0.940..1.045 | 1.000..1.000 |
| Large_1000Items | fixed | C | A | 0.678 | 0.666..0.694 | 0.638..0.740 | 0.678..0.678 |
| Large_1000Items | fixed | C_PIPE | A | 0.681 | 0.668..0.700 | 0.641..0.723 | 0.681..0.681 |
| Large_1000Items | fixed | C_PIPE | C | 1.001 | 0.978..1.028 | 0.896..1.081 | 1.001..1.001 |
| Large_1000Items | fixed | C_CL | A | 0.659 | 0.649..0.677 | 0.621..0.699 | 0.659..0.659 |
| Large_1000Items | fixed | C_CL | C | 0.979 | 0.950..0.995 | 0.867..1.046 | 0.979..0.979 |
| Large_1000Items | fixed | C_CL | C_PIPE | 0.968 | 0.944..0.995 | 0.902..1.040 | 0.968..0.968 |
| Small_1Item | chunked | A | C | 1.106 | 1.087..1.122 | 0.976..1.194 | 1.106..1.106 |
| Small_1Item | chunked | A2 | A | 1.000 | 0.989..1.023 | 0.817..1.152 | 1.000..1.000 |
| Small_1Item | chunked | C | A | 0.904 | 0.891..0.920 | 0.837..1.024 | 0.904..0.904 |
| Small_1Item | chunked | C_PIPE | A | 0.908 | 0.892..0.926 | 0.849..1.077 | 0.908..0.908 |
| Small_1Item | chunked | C_PIPE | C | 1.002 | 0.992..1.011 | 0.962..1.055 | 1.002..1.002 |
| Small_1Item | chunked | C_CL | A | 0.888 | 0.860..0.904 | 0.688..1.066 | 0.888..0.888 |
| Small_1Item | chunked | C_CL | C | 0.988 | 0.946..0.999 | 0.778..1.049 | 0.988..0.988 |
| Small_1Item | chunked | C_CL | C_PIPE | 0.987 | 0.929..1.003 | 0.804..1.052 | 0.987..0.987 |
| Small_1Item | fixed | A | C | 1.086 | 1.069..1.100 | 0.862..1.277 | 1.086..1.086 |
| Small_1Item | fixed | A2 | A | 1.002 | 0.985..1.028 | 0.889..1.192 | 1.002..1.002 |
| Small_1Item | fixed | C | A | 0.921 | 0.909..0.936 | 0.783..1.160 | 0.921..0.921 |
| Small_1Item | fixed | C_PIPE | A | 0.919 | 0.895..0.934 | 0.857..1.173 | 0.919..0.919 |
| Small_1Item | fixed | C_PIPE | C | 1.003 | 0.986..1.022 | 0.869..1.173 | 1.003..1.003 |
| Small_1Item | fixed | C_CL | A | 0.909 | 0.900..0.932 | 0.701..1.085 | 0.909..0.909 |
| Small_1Item | fixed | C_CL | C | 0.993 | 0.981..1.002 | 0.749..1.213 | 0.993..0.993 |
| Small_1Item | fixed | C_CL | C_PIPE | 0.995 | 0.977..1.008 | 0.737..1.061 | 0.995..0.995 |

Absolute medians per host (mean ms/request) and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):

| Payload | Request | A | A2 | C | C_PIPE | C_CL |
|---|---|---|---|---|---|---|
| Large_1000Items | chunked | 0.6552 (31.4/29.8/29.50) | 0.6551 (36.5/36.5/36.13) | 0.4247 (44.2/39.6/35.66) | 0.4258 (42.3/37.1/33.84) | 0.414 (44.5/39.1/36.22) |
| Large_1000Items | fixed | 0.6179 (50.0/46.1/40.41) | 0.6191 (51.2/47.3/40.73) | 0.4192 (45.9/40.2/37.56) | 0.4219 (45.5/40.1/37.06) | 0.4057 (47.8/41.1/39.69) |
| Small_1Item | chunked | 0.05151 (0.0/0.0/0.00) | 0.05145 (0.0/0.0/0.00) | 0.04644 (0.0/0.0/0.00) | 0.04588 (0.0/0.0/0.00) | 0.04589 (0.0/0.0/0.00) |
| Small_1Item | fixed | 0.04722 (0.0/0.0/0.00) | 0.04731 (0.0/0.0/0.00) | 0.04287 (0.0/0.0/0.00) | 0.04293 (0.0/0.0/0.00) | 0.04264 (0.0/0.0/0.00) |

### Concurrent, 64 clients (requests completed per fixed slice; ratio = host / base, >1 means more throughput than base)

Pooled over 3 seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.

| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |
|---|---|---|---|---|---|---|---|
| Large_1000Items | chunked | A | C | 0.654 | 0.633..0.667 | 0.559..0.862 | 0.642..0.657 |
| Large_1000Items | chunked | A2 | A | 0.981 | 0.939..1.002 | 0.885..1.094 | 0.959..0.986 |
| Large_1000Items | chunked | C | A | 1.529 | 1.499..1.580 | 1.160..1.790 | 1.523..1.557 |
| Large_1000Items | chunked | C_PIPE | A | 1.525 | 1.470..1.576 | 1.328..1.781 | 1.500..1.538 |
| Large_1000Items | chunked | C_PIPE | C | 0.991 | 0.956..1.036 | 0.879..1.199 | 0.984..0.997 |
| Large_1000Items | chunked | C_CL | A | 1.366 | 1.310..1.414 | 1.154..1.604 | 1.333..1.399 |
| Large_1000Items | chunked | C_CL | C | 0.892 | 0.863..0.917 | 0.783..1.004 | 0.879..0.896 |
| Large_1000Items | chunked | C_CL | C_PIPE | 0.897 | 0.868..0.925 | 0.745..1.017 | 0.884..0.908 |
| Large_1000Items | fixed | A | C | 0.678 | 0.663..0.695 | 0.587..0.796 | 0.673..0.680 |
| Large_1000Items | fixed | A2 | A | 0.992 | 0.965..1.009 | 0.795..1.100 | 0.986..0.997 |
| Large_1000Items | fixed | C | A | 1.475 | 1.438..1.509 | 1.257..1.702 | 1.472..1.486 |
| Large_1000Items | fixed | C_PIPE | A | 1.463 | 1.420..1.500 | 0.996..1.740 | 1.459..1.481 |
| Large_1000Items | fixed | C_PIPE | C | 0.993 | 0.961..1.023 | 0.734..1.166 | 0.992..1.002 |
| Large_1000Items | fixed | C_CL | A | 1.299 | 1.272..1.334 | 1.161..1.455 | 1.292..1.306 |
| Large_1000Items | fixed | C_CL | C | 0.881 | 0.859..0.910 | 0.770..1.096 | 0.873..0.899 |
| Large_1000Items | fixed | C_CL | C_PIPE | 0.888 | 0.863..0.922 | 0.776..1.173 | 0.883..0.900 |
| Small_1Item | chunked | A | C | 0.945 | 0.924..0.961 | 0.860..1.100 | 0.938..0.951 |
| Small_1Item | chunked | A2 | A | 1.002 | 0.985..1.020 | 0.907..1.106 | 0.996..1.008 |
| Small_1Item | chunked | C | A | 1.058 | 1.041..1.083 | 0.909..1.162 | 1.052..1.066 |
| Small_1Item | chunked | C_PIPE | A | 1.058 | 1.036..1.080 | 0.959..1.196 | 1.052..1.064 |
| Small_1Item | chunked | C_PIPE | C | 1.002 | 0.977..1.014 | 0.907..1.232 | 1.000..1.008 |
| Small_1Item | chunked | C_CL | A | 1.060 | 1.043..1.083 | 0.978..1.211 | 1.057..1.067 |
| Small_1Item | chunked | C_CL | C | 1.002 | 0.989..1.017 | 0.918..1.243 | 1.000..1.004 |
| Small_1Item | chunked | C_CL | C_PIPE | 1.002 | 0.989..1.019 | 0.922..1.087 | 0.997..1.007 |
| Small_1Item | fixed | A | C | 0.951 | 0.931..0.970 | 0.815..1.467 | 0.946..0.956 |
| Small_1Item | fixed | A2 | A | 0.999 | 0.981..1.028 | 0.631..1.134 | 0.992..1.011 |
| Small_1Item | fixed | C | A | 1.052 | 1.030..1.074 | 0.682..1.228 | 1.046..1.058 |
| Small_1Item | fixed | C_PIPE | A | 1.052 | 1.027..1.079 | 0.684..1.179 | 1.046..1.065 |
| Small_1Item | fixed | C_PIPE | C | 1.004 | 0.972..1.019 | 0.901..1.099 | 0.989..1.010 |
| Small_1Item | fixed | C_CL | A | 1.055 | 1.030..1.080 | 0.776..1.229 | 1.053..1.063 |
| Small_1Item | fixed | C_CL | C | 1.002 | 0.986..1.020 | 0.881..1.139 | 0.993..1.008 |
| Small_1Item | fixed | C_CL | C_PIPE | 1.003 | 0.979..1.029 | 0.912..1.152 | 0.999..1.007 |

Absolute medians per host (requests/s) and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):

| Payload | Request | A | A2 | C | C_PIPE | C_CL |
|---|---|---|---|---|---|---|
| Large_1000Items | chunked | 2990 (18.6/17.2/4.83) | 2895 (18.7/17.0/4.80) | 4595 (17.2/15.9/3.91) | 4545 (17.2/15.8/3.91) | 4110 (16.9/15.8/3.58) |
| Large_1000Items | fixed | 3295 (19.1/17.7/5.51) | 3265 (19.0/17.6/5.54) | 4890 (17.5/16.3/4.48) | 4825 (17.4/16.2/4.45) | 4250 (17.0/16.0/4.06) |
| Small_1Item | chunked | 8.932E+04 (0.7/0.2/0.00) | 8.994E+04 (0.7/0.3/0.00) | 9.523E+04 (0.6/0.3/0.00) | 9.542E+04 (0.6/0.3/0.00) | 9.524E+04 (0.6/0.2/0.00) |
| Small_1Item | fixed | 9.65E+04 (0.6/0.2/0.00) | 9.637E+04 (0.6/0.2/0.00) | 1.015E+05 (0.5/0.2/0.00) | 1.006E+05 (0.5/0.2/0.00) | 1.007E+05 (0.5/0.2/0.00) |

