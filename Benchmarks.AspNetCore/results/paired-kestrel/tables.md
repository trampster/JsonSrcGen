### Sequential (one keep-alive client; mean latency of a ~50 ms batch; ratio = host/A, below 1 = faster than A)

| Payload | Request | C/A median [p25..p75] (pooled 3 seeds x 41 rounds) | C/A per seed (1/2/3) | B/A median [p25..p75] | B/A per seed | A2/A (floor) median [p25..p75] | A2/A per seed |
|---|---|---|---|---|---|---|---|
| Small_1Item | fixed | 0.890 [0.870..0.921] | 0.900 / 0.884 / 0.891 | 0.998 [0.969..1.027] | 1.001 / 0.995 / 0.999 | 0.992 [0.963..1.019] | 1.007 / 0.985 / 0.994 |
| Small_1Item | chunked | 0.903 [0.884..0.920] | 0.903 / 0.911 / 0.895 | 0.993 [0.979..1.011] | 0.999 / 0.992 / 0.993 | 0.997 [0.976..1.017] | 0.991 / 0.988 / 1.006 |
| Large_1000Items | fixed | 0.701 [0.680..0.720] | 0.681 / 0.724 / 0.691 | 0.994 [0.981..1.010] | 0.988 / 0.994 / 1.002 | 0.998 [0.985..1.008] | 0.995 / 0.999 / 0.999 |
| Large_1000Items | chunked | 0.682 [0.658..0.707] | 0.681 / 0.720 / 0.657 | 0.994 [0.981..1.007] | 0.994 / 0.994 / 0.995 | 1.000 [0.984..1.018] | 0.999 / 1.000 / 1.002 |

Absolute (shows the cross-process drift that the pairing cancels):

| Payload | Request | A median per seed (1/2/3) | C median per seed |
|---|---|---|---|
| Small_1Item | fixed | 51.2 us / 57.3 us / 52.0 us | 45.0 us / 50.7 us / 45.9 us |
| Small_1Item | chunked | 54.0 us / 66.8 us / 52.1 us | 48.3 us / 60.8 us / 46.6 us |
| Large_1000Items | fixed | 622.8 us / 777.4 us / 608.3 us | 423.3 us / 565.0 us / 420.5 us |
| Large_1000Items | chunked | 661.9 us / 826.1 us / 630.5 us | 444.6 us / 588.7 us / 417.1 us |

### Concurrent (64 clients; requests completed in a fixed 200 ms slice; ratio = host/A, above 1 = more throughput than A)

| Payload | Request | C/A median [p25..p75] (pooled 3 seeds x 41 rounds) | C/A per seed (1/2/3) | B/A median [p25..p75] | B/A per seed | A2/A (floor) median [p25..p75] | A2/A per seed |
|---|---|---|---|---|---|---|---|
| Small_1Item | fixed | 1.056 [1.024..1.101] | 1.042 / 1.056 / 1.068 | 1.002 [0.974..1.039] | 1.000 / 1.002 / 1.019 | 1.008 [0.979..1.047] | 0.989 / 1.020 / 1.020 |
| Small_1Item | chunked | 1.054 [1.023..1.076] | 1.052 / 1.056 / 1.049 | 1.003 [0.964..1.028] | 1.015 / 0.995 / 1.005 | 1.004 [0.980..1.026] | 1.002 / 1.000 / 1.010 |
| Large_1000Items | fixed | 1.490 [1.439..1.560] | 1.484 / 1.485 / 1.498 | 0.977 [0.938..1.017] | 0.990 / 0.973 / 0.977 | 0.993 [0.955..1.036] | 0.987 / 0.994 / 0.998 |
| Large_1000Items | chunked | 1.486 [1.397..1.583] | 1.548 / 1.477 / 1.463 | 0.968 [0.915..1.025] | 0.951 / 0.968 / 0.988 | 0.983 [0.923..1.050] | 1.017 / 0.979 / 0.969 |

Absolute:

| Payload | Request | A median per seed (1/2/3) | C median per seed |
|---|---|---|---|
| Small_1Item | fixed | 57895 req/s / 75255 req/s / 46010 req/s | 59300 req/s / 78775 req/s / 49545 req/s |
| Small_1Item | chunked | 85680 req/s / 63835 req/s / 57100 req/s | 89965 req/s / 67045 req/s / 58565 req/s |
| Large_1000Items | fixed | 2750 req/s / 2505 req/s / 2700 req/s | 3925 req/s / 3850 req/s / 4020 req/s |
| Large_1000Items | chunked | 2150 req/s / 1845 req/s / 1770 req/s | 3320 req/s / 2660 req/s / 2545 req/s |
