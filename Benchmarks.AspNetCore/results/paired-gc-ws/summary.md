### Sequential (mean latency per ~50 ms batch; ratio = host / base, <1 means faster than base)

Pooled over 3 seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.

| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |
|---|---|---|---|---|---|---|---|
| Large_1000Items | chunked | A | C | 1.437 | 1.348..1.512 | 0.784..6.544 | 1.404..1.481 |
| Large_1000Items | chunked | A2 | A | 0.992 | 0.948..1.043 | 0.264..1.607 | 0.984..1.012 |
| Large_1000Items | chunked | B | A | 0.994 | 0.938..1.033 | 0.477..1.272 | 0.986..1.002 |
| Large_1000Items | chunked | B | C | 1.426 | 1.352..1.488 | 0.996..3.122 | 1.405..1.452 |
| Large_1000Items | chunked | C | A | 0.696 | 0.661..0.742 | 0.153..1.275 | 0.675..0.712 |
| Large_1000Items | fixed | A | C | 1.399 | 1.350..1.451 | 1.078..2.885 | 1.376..1.469 |
| Large_1000Items | fixed | A2 | A | 0.998 | 0.979..1.031 | 0.568..1.386 | 0.993..1.001 |
| Large_1000Items | fixed | B | A | 0.986 | 0.951..1.018 | 0.536..1.312 | 0.954..0.997 |
| Large_1000Items | fixed | B | C | 1.388 | 1.334..1.429 | 1.005..2.018 | 1.369..1.404 |
| Large_1000Items | fixed | C | A | 0.715 | 0.689..0.741 | 0.347..0.928 | 0.681..0.727 |
| Small_1Item | chunked | A | C | 1.078 | 1.036..1.116 | 0.287..4.898 | 1.063..1.086 |
| Small_1Item | chunked | A2 | A | 1.002 | 0.949..1.045 | 0.382..2.302 | 0.998..1.007 |
| Small_1Item | chunked | B | A | 0.986 | 0.947..1.028 | 0.255..1.380 | 0.976..0.993 |
| Small_1Item | chunked | B | C | 1.066 | 1.018..1.107 | 0.256..2.029 | 1.053..1.079 |
| Small_1Item | chunked | C | A | 0.927 | 0.896..0.965 | 0.204..3.488 | 0.921..0.940 |
| Small_1Item | fixed | A | C | 1.063 | 0.984..1.125 | 0.668..2.044 | 1.044..1.068 |
| Small_1Item | fixed | A2 | A | 0.988 | 0.918..1.061 | 0.573..1.736 | 0.982..1.002 |
| Small_1Item | fixed | B | A | 0.996 | 0.943..1.065 | 0.553..2.157 | 0.993..1.002 |
| Small_1Item | fixed | B | C | 1.056 | 1.004..1.134 | 0.596..2.375 | 1.038..1.079 |
| Small_1Item | fixed | C | A | 0.941 | 0.889..1.016 | 0.489..1.497 | 0.937..0.958 |

Absolute medians per host (mean ms/request) and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):

| Payload | Request | A | A2 | B | C |
|---|---|---|---|---|---|
| Large_1000Items | chunked | 1.414 (49.9/45.0/42.20) | 1.425 (52.0/48.1/43.03) | 1.43 (55.0/48.1/42.74) | 0.9762 (52.7/46.5/42.43) |
| Large_1000Items | fixed | 1.247 (67.0/60.8/57.35) | 1.247 (65.8/59.0/55.08) | 1.243 (64.1/58.1/53.68) | 0.8711 (65.4/58.3/54.52) |
| Small_1Item | chunked | 0.08305 (0.6/0.0/0.00) | 0.08548 (0.5/0.0/0.00) | 0.08398 (0.5/0.0/0.00) | 0.07545 (0.4/0.0/0.00) |
| Small_1Item | fixed | 0.1155 (0.4/0.0/0.00) | 0.1163 (0.3/0.0/0.00) | 0.1144 (0.4/0.0/0.00) | 0.1104 (0.3/0.0/0.00) |

### Concurrent, 64 clients (requests completed per fixed slice; ratio = host / base, >1 means more throughput than base)

Pooled over 3 seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.

| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |
|---|---|---|---|---|---|---|---|
| Large_1000Items | chunked | A | C | 0.634 | 0.597..0.675 | 0.506..0.800 | 0.629..0.649 |
| Large_1000Items | chunked | A2 | A | 1.011 | 0.947..1.062 | 0.824..1.338 | 1.000..1.014 |
| Large_1000Items | chunked | B | A | 0.987 | 0.941..1.049 | 0.809..1.257 | 0.982..1.013 |
| Large_1000Items | chunked | B | C | 0.627 | 0.590..0.665 | 0.537..0.818 | 0.595..0.641 |
| Large_1000Items | chunked | C | A | 1.578 | 1.481..1.675 | 1.251..1.977 | 1.542..1.591 |
| Large_1000Items | fixed | A | C | 0.669 | 0.643..0.693 | 0.557..0.757 | 0.666..0.681 |
| Large_1000Items | fixed | A2 | A | 0.976 | 0.943..1.022 | 0.858..1.177 | 0.962..0.993 |
| Large_1000Items | fixed | B | A | 0.988 | 0.949..1.020 | 0.852..1.150 | 0.970..0.990 |
| Large_1000Items | fixed | B | C | 0.654 | 0.628..0.681 | 0.515..0.807 | 0.654..0.655 |
| Large_1000Items | fixed | C | A | 1.495 | 1.442..1.554 | 1.321..1.796 | 1.469..1.503 |
| Small_1Item | chunked | A | C | 0.948 | 0.924..0.966 | 0.742..1.033 | 0.936..0.953 |
| Small_1Item | chunked | A2 | A | 0.999 | 0.984..1.015 | 0.856..1.115 | 0.996..1.004 |
| Small_1Item | chunked | B | A | 1.004 | 0.987..1.024 | 0.779..1.275 | 0.997..1.008 |
| Small_1Item | chunked | B | C | 0.950 | 0.932..0.968 | 0.686..1.089 | 0.941..0.956 |
| Small_1Item | chunked | C | A | 1.055 | 1.035..1.082 | 0.968..1.348 | 1.049..1.068 |
| Small_1Item | fixed | A | C | 0.949 | 0.920..0.983 | 0.710..1.346 | 0.949..0.952 |
| Small_1Item | fixed | A2 | A | 1.005 | 0.964..1.035 | 0.599..1.177 | 0.988..1.013 |
| Small_1Item | fixed | B | A | 1.004 | 0.983..1.034 | 0.821..1.116 | 0.998..1.004 |
| Small_1Item | fixed | B | C | 0.961 | 0.920..0.992 | 0.583..1.260 | 0.950..0.967 |
| Small_1Item | fixed | C | A | 1.054 | 1.017..1.087 | 0.743..1.408 | 1.050..1.054 |

Absolute medians per host (requests/s) and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):

| Payload | Request | A | A2 | B | C |
|---|---|---|---|---|---|
| Large_1000Items | chunked | 1825 (21.1/20.0/5.89) | 1835 (21.2/20.5/6.06) | 1835 (21.3/20.5/6.01) | 2930 (18.6/17.7/4.34) |
| Large_1000Items | fixed | 2065 (21.6/21.0/6.95) | 2020 (21.6/20.9/6.95) | 2030 (21.5/20.8/6.80) | 3085 (18.8/18.2/5.19) |
| Small_1Item | chunked | 5.648E+04 (0.7/0.4/0.00) | 5.648E+04 (0.7/0.4/0.00) | 5.686E+04 (0.7/0.4/0.00) | 5.976E+04 (0.7/0.4/0.00) |
| Small_1Item | fixed | 4.286E+04 (0.6/0.4/0.00) | 4.352E+04 (0.6/0.4/0.00) | 4.279E+04 (0.6/0.4/0.00) | 4.296E+04 (0.6/0.4/0.00) |

