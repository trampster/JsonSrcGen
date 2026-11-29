Load: 64 concurrent workers, 15 s measured (+5 s warm-up) per row, server in a separate process; Unix 6.18.58.1, .NET 10.0.15, 20 logical cores.

| Payload | Protocol | Host | Run | Req/s | p50 ms | p90 ms | p99 ms | max ms | Alloc B/req (server) | Server CPU us/req | GC 0/1/2 | Errors |
|---|---|---|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| large | HTTP/1.1 (64 conns) | STJ reflection | 1 | 1,704 | 27.72 | 72.35 | 170.77 | 434.6 | 152,523 | 5812 | 321/301/1 | 0 |
| large | HTTP/1.1 (64 conns) | STJ reflection | 2 | 2,220 | 23.76 | 46.95 | 129.73 | 284.0 | 152,518 | 4647 | 419/379/2 | 0 |
| large | HTTP/1.1 (64 conns) | STJ source-gen | 1 | 1,131 | 39.56 | 116.16 | 241.55 | 709.8 | 152,593 | 10405 | 214/190/1 | 0 |
| large | HTTP/1.1 (64 conns) | STJ source-gen | 2 | 1,294 | 36.53 | 96.07 | 188.53 | 361.3 | 152,564 | 9073 | 244/224/1 | 0 |
| large | HTTP/1.1 (64 conns) | AddJsonSrcGen | 1 | 1,829 | 22.93 | 71.52 | 195.56 | 435.1 | 150,856 | 4219 | 344/302/4 | 0 |
| large | HTTP/1.1 (64 conns) | AddJsonSrcGen | 2 | 2,583 | 17.99 | 47.24 | 130.08 | 291.5 | 150,836 | 2997 | 485/444/3 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ reflection | 1 | 249 | 57.80 | 88.73 | 195.26 | 60006.4 | 161,885 | 6217 | 210/210/5 | 1 |
| large | HTTP/2 (1 conn, 64 streams) | STJ reflection | 2 | 1,047 | 60.02 | 90.25 | 147.67 | 202.4 | 161,967 | 6027 | 212/211/7 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 1 | 1,129 | 55.66 | 79.68 | 123.59 | 317.4 | 162,048 | 5220 | 229/229/6 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 2 | 794 | 68.35 | 145.57 | 236.44 | 324.3 | 161,905 | 6850 | 161/161/4 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 1 | 1,398 | 48.19 | 64.62 | 86.71 | 202.9 | 152,882 | 3115 | 264/250/2 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 2 | 1,385 | 47.71 | 63.95 | 124.12 | 266.9 | 152,877 | 3292 | 261/240/2 | 0 |
| small | HTTP/1.1 (64 conns) | STJ reflection | 1 | 50,093 | 1.13 | 1.99 | 3.65 | 20.7 | 4,555 | 102 | 275/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ reflection | 2 | 59,811 | 0.97 | 1.66 | 3.27 | 14.2 | 4,555 | 91 | 328/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ source-gen | 1 | 47,872 | 1.09 | 2.35 | 4.68 | 28.3 | 4,554 | 105 | 262/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ source-gen | 2 | 57,858 | 0.97 | 1.78 | 3.64 | 16.2 | 4,553 | 92 | 316/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | AddJsonSrcGen | 1 | 54,609 | 1.01 | 1.94 | 3.82 | 17.6 | 4,120 | 83 | 271/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | AddJsonSrcGen | 2 | 65,091 | 0.90 | 1.47 | 3.19 | 17.2 | 4,121 | 76 | 323/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ reflection | 1 | 39,219 | 1.37 | 2.65 | 5.23 | 22.0 | 5,415 | 107 | 256/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ reflection | 2 | 41,447 | 1.27 | 2.52 | 5.20 | 23.4 | 5,473 | 107 | 274/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 1 | 36,377 | 1.47 | 2.89 | 5.74 | 27.6 | 5,421 | 120 | 238/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 2 | 43,664 | 1.26 | 2.21 | 4.72 | 14.2 | 5,446 | 102 | 287/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 1 | 40,745 | 1.34 | 2.53 | 4.99 | 20.1 | 4,652 | 94 | 229/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 2 | 48,076 | 1.17 | 1.87 | 4.30 | 18.7 | 4,678 | 79 | 272/1/1 | 0 |
