Commit 23fc8cc (feature/aspnetcore-formatters-50, PR #76), working tree + uncommitted Benchmarks.AspNetCore/CorePaths. Run 2026-11-29.

Load: 64 concurrent workers, 15 s measured (+5 s warm-up) per row, server in a separate process; Microsoft Windows NT 10.0.26200.0, .NET 10.0.15, 20 logical cores.

| Payload | Protocol | Host | Run | Req/s | p50 ms | p90 ms | p99 ms | max ms | Alloc B/req (server) | Server CPU us/req | GC 0/1/2 | Errors |
|---|---|---|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| large | HTTP/1.1 (64 conns) | STJ reflection | 1 | 1,830 | 29.09 | 65.92 | 86.66 | 120.7 | 152,343 | 3152 | 345/337/0 | 0 |
| large | HTTP/1.1 (64 conns) | STJ reflection | 2 | 1,367 | 43.76 | 77.06 | 96.99 | 147.2 | 152,285 | 4330 | 258/257/1 | 0 |
| large | HTTP/1.1 (64 conns) | STJ source-gen | 1 | 2,070 | 26.19 | 60.40 | 79.06 | 121.6 | 152,337 | 2788 | 390/375/1 | 0 |
| large | HTTP/1.1 (64 conns) | STJ source-gen | 2 | 2,041 | 25.13 | 65.80 | 94.33 | 127.5 | 152,339 | 2864 | 385/364/1 | 0 |
| large | HTTP/1.1 (64 conns) | AddJsonSrcGen | 1 | 3,627 | 16.77 | 28.20 | 45.70 | 74.9 | 150,029 | 1337 | 673/609/1 | 0 |
| large | HTTP/1.1 (64 conns) | AddJsonSrcGen | 2 | 3,211 | 17.86 | 35.16 | 58.63 | 93.1 | 150,040 | 1565 | 597/550/2 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ reflection | 1 | 1,430 | 40.57 | 79.06 | 124.97 | 150.7 | 161,356 | 3294 | 295/294/19 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ reflection | 2 | 1,587 | 37.53 | 68.52 | 94.55 | 135.2 | 161,399 | 2919 | 323/323/19 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 1 | 1,440 | 39.79 | 79.62 | 118.28 | 333.9 | 161,409 | 3432 | 293/291/22 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 2 | 1,694 | 35.80 | 61.57 | 92.72 | 122.9 | 161,439 | 2694 | 348/347/29 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 1 | 1,525 | 43.05 | 65.45 | 88.84 | 102.7 | 151,986 | 2059 | 284/267/1 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 2 | 1,501 | 43.29 | 69.60 | 86.37 | 121.5 | 151,962 | 1736 | 280/267/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ reflection | 1 | 43,987 | 1.32 | 1.95 | 3.68 | 12.2 | 4,560 | 100 | 241/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ reflection | 2 | 43,267 | 1.33 | 2.07 | 3.74 | 12.6 | 4,559 | 100 | 238/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ source-gen | 1 | 34,700 | 1.63 | 2.61 | 5.76 | 34.8 | 4,561 | 115 | 190/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ source-gen | 2 | 42,925 | 1.33 | 2.10 | 3.78 | 19.8 | 4,562 | 102 | 235/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | AddJsonSrcGen | 1 | 49,972 | 1.16 | 1.71 | 3.28 | 15.7 | 4,125 | 82 | 249/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | AddJsonSrcGen | 2 | 49,151 | 1.23 | 1.58 | 3.28 | 13.3 | 4,123 | 85 | 245/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ reflection | 1 | 81,213 | 0.63 | 1.18 | 3.05 | 7.7 | 5,014 | 53 | 492/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ reflection | 2 | 69,512 | 0.69 | 1.55 | 3.46 | 13.2 | 4,993 | 64 | 419/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 1 | 81,657 | 0.63 | 1.14 | 3.09 | 9.1 | 5,005 | 52 | 493/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 2 | 72,221 | 0.72 | 1.24 | 3.37 | 8.6 | 5,015 | 62 | 437/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 1 | 90,516 | 0.58 | 0.89 | 2.99 | 37.3 | 4,634 | 45 | 506/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 2 | 82,143 | 0.64 | 0.97 | 3.25 | 9.8 | 4,614 | 49 | 458/1/1 | 0 |
