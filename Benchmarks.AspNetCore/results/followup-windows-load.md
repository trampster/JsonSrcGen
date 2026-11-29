Load: 64 concurrent workers, 15 s measured (+5 s warm-up) per row, server in a separate process; Microsoft Windows NT 10.0.26200.0, .NET 10.0.15, 20 logical cores.

| Payload | Protocol | Host | Run | Req/s | p50 ms | p90 ms | p99 ms | max ms | Alloc B/req (server) | Server CPU us/req | GC 0/1/2 | Errors |
|---|---|---|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| large | HTTP/1.1 (64 conns) | STJ reflection | 1 | 1,430 | 42.15 | 71.46 | 89.64 | 130.8 | 152,302 | 3804 | 269/260/0 | 0 |
| large | HTTP/1.1 (64 conns) | STJ reflection | 2 | 264 | 202.08 | 446.06 | 656.66 | 856.7 | 152,309 | 7944 | 50/50/0 | 0 |
| large | HTTP/1.1 (64 conns) | STJ source-gen | 1 | 1,420 | 36.14 | 85.56 | 109.09 | 147.4 | 152,328 | 3964 | 268/258/1 | 0 |
| large | HTTP/1.1 (64 conns) | STJ source-gen | 2 | 270 | 209.31 | 388.25 | 498.35 | 622.7 | 152,428 | 8453 | 52/52/0 | 0 |
| large | HTTP/1.1 (64 conns) | AddJsonSrcGen | 1 | 2,244 | 26.71 | 47.16 | 65.41 | 105.8 | 150,088 | 1973 | 418/389/2 | 0 |
| large | HTTP/1.1 (64 conns) | AddJsonSrcGen | 2 | 475 | 121.25 | 225.92 | 355.98 | 476.4 | 150,183 | 3960 | 89/88/1 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ reflection | 1 | 1,024 | 57.39 | 107.85 | 140.67 | 171.5 | 160,982 | 4081 | 206/206/12 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ reflection | 2 | 352 | 163.56 | 307.09 | 566.78 | 698.5 | 160,531 | 8132 | 73/72/5 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 1 | 886 | 67.92 | 117.13 | 187.73 | 249.3 | 161,051 | 4486 | 182/181/14 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 2 | 650 | 92.37 | 145.13 | 316.65 | 502.2 | 160,732 | 5462 | 134/134/8 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 1 | 1,013 | 61.24 | 103.80 | 159.95 | 255.7 | 152,320 | 3362 | 191/182/2 | 0 |
| large | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 2 | 715 | 80.14 | 161.65 | 237.07 | 350.4 | 152,207 | 3172 | 136/130/3 | 0 |
| small | HTTP/1.1 (64 conns) | STJ reflection | 1 | 5,284 | 8.51 | 23.40 | 56.70 | 225.8 | 4,603 | 320 | 29/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ reflection | 2 | 36,782 | 1.56 | 2.42 | 4.92 | 30.8 | 4,559 | 111 | 202/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ source-gen | 1 | 13,634 | 3.97 | 7.76 | 14.97 | 42.0 | 4,583 | 191 | 76/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | STJ source-gen | 2 | 33,515 | 1.62 | 3.08 | 6.04 | 22.6 | 4,565 | 125 | 184/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | AddJsonSrcGen | 1 | 14,447 | 3.68 | 7.16 | 16.22 | 94.0 | 4,135 | 132 | 72/1/1 | 0 |
| small | HTTP/1.1 (64 conns) | AddJsonSrcGen | 2 | 42,258 | 1.36 | 2.12 | 3.90 | 19.2 | 4,125 | 97 | 210/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ reflection | 1 | 36,580 | 1.24 | 3.23 | 7.12 | 26.3 | 4,805 | 91 | 212/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ reflection | 2 | 61,683 | 0.87 | 1.47 | 3.72 | 11.6 | 5,009 | 69 | 373/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 1 | 56,206 | 0.92 | 1.79 | 3.78 | 11.1 | 4,891 | 71 | 331/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | STJ source-gen | 2 | 69,040 | 0.72 | 1.45 | 3.35 | 9.0 | 5,026 | 65 | 419/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 1 | 46,869 | 0.91 | 2.87 | 5.42 | 22.2 | 4,331 | 59 | 245/1/1 | 0 |
| small | HTTP/2 (1 conn, 64 streams) | AddJsonSrcGen | 2 | 80,978 | 0.66 | 0.99 | 3.28 | 9.3 | 4,565 | 50 | 446/1/1 | 0 |
