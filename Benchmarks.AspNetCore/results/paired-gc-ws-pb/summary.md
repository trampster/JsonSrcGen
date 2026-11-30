### Sequential (mean latency per ~50 ms batch; ratio = host / base, <1 means faster than base)

Pooled over 3 seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.

| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |
|---|---|---|---|---|---|---|---|
| Large_1000Items | chunked | A | C | 1.527 | 1.466..1.582 | 1.294..1.918 | 1.510..1.554 |
| Large_1000Items | chunked | A2 | A | 0.990 | 0.971..1.027 | 0.489..1.177 | 0.988..0.994 |
| Large_1000Items | chunked | B | A | 0.983 | 0.958..1.013 | 0.597..1.457 | 0.978..0.999 |
| Large_1000Items | chunked | B | C | 1.493 | 1.444..1.567 | 0.955..2.162 | 1.473..1.538 |
| Large_1000Items | chunked | C | A | 0.655 | 0.632..0.682 | 0.521..0.773 | 0.643..0.662 |
| Large_1000Items | fixed | A | C | 1.475 | 1.431..1.518 | 1.265..1.851 | 1.458..1.478 |
| Large_1000Items | fixed | A2 | A | 1.005 | 0.971..1.036 | 0.637..1.257 | 1.004..1.008 |
| Large_1000Items | fixed | B | A | 0.994 | 0.957..1.024 | 0.638..1.239 | 0.990..1.005 |
| Large_1000Items | fixed | B | C | 1.457 | 1.410..1.511 | 1.103..1.795 | 1.429..1.471 |
| Large_1000Items | fixed | C | A | 0.678 | 0.659..0.699 | 0.540..0.791 | 0.677..0.686 |
| Small_1Item | chunked | A | C | 1.093 | 1.050..1.126 | 0.676..2.142 | 1.084..1.099 |
| Small_1Item | chunked | A2 | A | 1.006 | 0.974..1.036 | 0.757..2.136 | 1.000..1.011 |
| Small_1Item | chunked | B | A | 1.004 | 0.974..1.031 | 0.497..1.649 | 0.997..1.013 |
| Small_1Item | chunked | B | C | 1.088 | 1.063..1.123 | 0.636..1.458 | 1.085..1.096 |
| Small_1Item | chunked | C | A | 0.915 | 0.888..0.952 | 0.467..1.479 | 0.910..0.922 |
| Small_1Item | fixed | A | C | 1.084 | 1.051..1.119 | 0.713..1.266 | 1.079..1.096 |
| Small_1Item | fixed | A2 | A | 0.998 | 0.972..1.026 | 0.766..1.241 | 0.983..1.007 |
| Small_1Item | fixed | B | A | 1.004 | 0.977..1.023 | 0.602..1.203 | 1.001..1.005 |
| Small_1Item | fixed | B | C | 1.088 | 1.053..1.109 | 0.732..1.272 | 1.082..1.096 |
| Small_1Item | fixed | C | A | 0.922 | 0.894..0.952 | 0.790..1.402 | 0.912..0.926 |

Absolute medians per host (mean ms/request) and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):

| Payload | Request | A | A2 | B | C |
|---|---|---|---|---|---|
| Large_1000Items | chunked | 0.9012 (28.7/28.7/28.71) | 0.8983 (29.5/29.5/29.45) | 0.8818 (28.3/28.3/28.26) | 0.589 (43.0/36.2/34.06) |
| Large_1000Items | fixed | 0.7885 (42.1/41.9/41.72) | 0.7975 (41.7/41.5/41.26) | 0.7877 (40.5/40.1/40.10) | 0.5353 (51.5/46.5/43.21) |
| Small_1Item | chunked | 0.05815 (0.0/0.0/0.00) | 0.05739 (0.0/0.0/0.00) | 0.05726 (0.0/0.0/0.00) | 0.052 (0.0/0.0/0.00) |
| Small_1Item | fixed | 0.06644 (0.0/0.0/0.00) | 0.06623 (0.0/0.0/0.00) | 0.06624 (0.0/0.0/0.00) | 0.06093 (0.0/0.0/0.00) |

### Concurrent, 64 clients (requests completed per fixed slice; ratio = host / base, >1 means more throughput than base)

Pooled over 3 seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.

| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |
|---|---|---|---|---|---|---|---|
| Large_1000Items | chunked | A | C | 0.638 | 0.612..0.666 | 0.202..1.473 | 0.626..0.653 |
| Large_1000Items | chunked | A2 | A | 1.011 | 0.968..1.059 | 0.683..2.121 | 0.996..1.065 |
| Large_1000Items | chunked | B | A | 0.995 | 0.955..1.052 | 0.618..1.990 | 0.973..1.025 |
| Large_1000Items | chunked | B | C | 0.632 | 0.607..0.660 | 0.230..1.066 | 0.625..0.638 |
| Large_1000Items | chunked | C | A | 1.567 | 1.503..1.634 | 0.679..4.963 | 1.530..1.597 |
| Large_1000Items | fixed | A | C | 0.675 | 0.655..0.700 | 0.351..0.829 | 0.671..0.694 |
| Large_1000Items | fixed | A2 | A | 0.982 | 0.942..1.011 | 0.439..1.764 | 0.958..0.997 |
| Large_1000Items | fixed | B | A | 0.979 | 0.932..1.009 | 0.692..1.179 | 0.947..0.991 |
| Large_1000Items | fixed | B | C | 0.662 | 0.631..0.681 | 0.342..0.833 | 0.650..0.670 |
| Large_1000Items | fixed | C | A | 1.481 | 1.429..1.527 | 1.206..2.848 | 1.440..1.490 |
| Small_1Item | chunked | A | C | 0.951 | 0.933..0.974 | 0.447..1.453 | 0.951..0.954 |
| Small_1Item | chunked | A2 | A | 0.997 | 0.965..1.028 | 0.540..1.663 | 0.997..0.998 |
| Small_1Item | chunked | B | A | 1.000 | 0.979..1.025 | 0.782..2.006 | 0.996..1.021 |
| Small_1Item | chunked | B | C | 0.948 | 0.928..0.975 | 0.666..1.969 | 0.945..0.950 |
| Small_1Item | chunked | C | A | 1.052 | 1.027..1.072 | 0.688..2.235 | 1.049..1.052 |
| Small_1Item | fixed | A | C | 0.949 | 0.904..0.982 | 0.373..2.509 | 0.908..0.965 |
| Small_1Item | fixed | A2 | A | 0.996 | 0.962..1.030 | 0.339..1.994 | 0.995..1.002 |
| Small_1Item | fixed | B | A | 1.003 | 0.966..1.039 | 0.361..2.080 | 1.001..1.008 |
| Small_1Item | fixed | B | C | 0.942 | 0.902..0.990 | 0.169..3.659 | 0.911..0.966 |
| Small_1Item | fixed | C | A | 1.054 | 1.018..1.107 | 0.398..2.683 | 1.036..1.101 |

Absolute medians per host (requests/s) and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):

| Payload | Request | A | A2 | B | C |
|---|---|---|---|---|---|
| Large_1000Items | chunked | 2600 (18.7/16.8/4.69) | 2620 (18.7/16.9/4.86) | 2570 (18.8/16.7/4.82) | 4020 (17.2/15.8/3.86) |
| Large_1000Items | fixed | 2485 (19.3/17.5/5.82) | 2400 (19.5/17.6/6.05) | 2415 (19.5/17.6/5.85) | 3725 (17.6/16.2/4.61) |
| Small_1Item | chunked | 6.427E+04 (0.7/0.3/0.00) | 6.414E+04 (0.7/0.4/0.00) | 6.422E+04 (0.7/0.3/0.00) | 6.734E+04 (0.6/0.4/0.00) |
| Small_1Item | fixed | 4.896E+04 (0.6/0.4/0.00) | 4.572E+04 (0.6/0.4/0.00) | 4.804E+04 (0.6/0.4/0.00) | 5.094E+04 (0.5/0.4/0.00) |

