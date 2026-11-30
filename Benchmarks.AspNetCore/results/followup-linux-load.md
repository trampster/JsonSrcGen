Commit 23fc8cc (feature/aspnetcore-formatters-50, PR #76), working tree + uncommitted Benchmarks.AspNetCore/CorePaths. Run 2026-11-29.

Load: 64 concurrent workers, 15 s measured (+5 s warm-up) per row, server in a separate process; Unix 6.18.58.1, .NET 10.0.15, 20 logical cores.

| Payload | Protocol | Host | Run | Req/s | p50 ms | p90 ms | p99 ms | max ms | Alloc B/req (server) | Server CPU us/req | GC 0/1/2 | Errors |
|---|---|---|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| large | HTTP/1.1 (64 conns) | STJ reflection | 1 | 2,024 | 25.37 | 59.78 | 118.50 | 334.6 | 152,507 | 4784 | 383/347/2 | 0 |
| large | HTTP/1.1 (64 conns) | STJ reflection | 2 | 1,435 | 35.97 | 86.77 | 138.28 | 230.6 | 152,549 | 7975 | 272/254/2 | 0 |
| large | HTTP/1.1 (64 conns) | STJ source-gen | 1 | 1,967 | 23.53 | 61.95 | 175.02 | 541.6 | 152,566 | 6152 | 372/337/2 | 0 |
| large | HTTP/1.1 (64 conns) | STJ source-gen | 2 | 1,954 | 26.81 | 58.28 | 124.11 | 252.4 | 152,578 | 5296 | 371/355/4 | 0 |
| large | HTTP/1.1 (64 conns) | AddJsonSrcGen | 1 | 2,159 | 21.21 | 56.45 | 158.15 | 394.6 | 150,813 | 3508 | 403/373/2 | 0 |
| large | HTTP/1.1 (64 conns) | AddJsonSrcGen | 2 | 2,923 | 18.28 | 37.44 | 85.64 | 208.7 | 150,859 | 2534 | 547/476/3 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ reflection | 1 | 796 | 70.67 | 133.93 | 212.58 | 289.9 | 161,936 | 6310 | 160/160/3 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ reflection | 2 | 1,023 | 61.76 | 91.93 | 136.63 | 196.0 | 161,885 | 5700 | 206/205/6 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 1 | 413 | 137.25 | 265.36 | 418.36 | 464.8 | 161,630 | 14430 | 83/83/3 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 2 | 870 | 67.67 | 113.52 | 194.14 | 239.8 | 161,909 | 6995 | 175/175/3 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 1 | 694 | 70.66 | 177.92 | 319.26 | 404.7 | 153,332 | 6680 | 133/120/3 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 2 | 1,124 | 53.87 | 91.96 | 150.09 | 311.5 | 152,832 | 3457 | 212/184/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ reflection | 1 | 66,349 | 0.87 | 1.58 | 3.26 | 18.5 | 4,554 | 80 | 363/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ reflection | 2 | 15,465 | 1.93 | 6.21 | 52.66 | 179.7 | 4,566 | 333 | 85/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ source-gen | 1 | 60,667 | 0.93 | 1.74 | 3.63 | 42.1 | 4,554 | 88 | 332/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ source-gen | 2 | 12,924 | 2.05 | 7.96 | 69.56 | 235.1 | 4,564 | 448 | 71/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | AddJsonSrcGen | 1 | 73,188 | 0.82 | 1.28 | 2.85 | 13.5 | 4,121 | 68 | 363/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | AddJsonSrcGen | 2 | 13,051 | 1.81 | 8.37 | 66.42 | 301.2 | 4,129 | 397 | 65/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ reflection | 1 | 46,240 | 1.20 | 2.02 | 4.56 | 14.4 | 5,456 | 93 | 304/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ reflection | 2 | 27,637 | 1.65 | 3.92 | 12.46 | 60.7 | 5,254 | 139 | 175/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 1 | 39,863 | 1.39 | 2.49 | 4.91 | 20.1 | 5,480 | 110 | 263/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 2 | 20,749 | 1.90 | 5.44 | 21.79 | 64.4 | 5,082 | 173 | 128/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 1 | 47,359 | 1.17 | 2.02 | 4.34 | 18.0 | 4,675 | 76 | 267/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 2 | 24,398 | 1.82 | 4.23 | 16.45 | 51.3 | 4,414 | 128 | 130/1/1 | 0 |
