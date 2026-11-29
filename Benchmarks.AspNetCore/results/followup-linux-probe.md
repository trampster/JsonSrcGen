# Linux Kestrel stopwatch probe

Ubuntu 26.04.1 LTS, WSL2 kernel 6.18.58.1, .NET and ASP.NET Core 10.0.15. The .NET 10.0.404 SDK and ICU 78 were installed locally without sudo. Same framework-dependent benchmark DLL as the Windows probe, on the Linux runtime.

Each cell is p50/p90/p99 in milliseconds for 2,000 sequential echo round trips after 300 warm-up requests; all nine configured hosts passed the setup checks. “Fixed” vs “chunked” describes the **request**. Pipe +CL and Pipe −CL both use shipped input plus the same hand pipe output implementation; only the **response** header changes. The repeated passes ran later in the same process; run order was fixed, so warm-up and machine drift are confounded with host order.

| Payload/request | STJ reflection | STJ source-gen | Shipped | Pipe +CL | Pipe −CL | STJ reflection repeat | Shipped repeat | Pipe +CL repeat |
|---|---|---|---|---|---|---|---|---|
| Small fixed | 0.37/0.45/0.65 | 0.41/0.51/0.80 | 0.40/0.50/0.75 | 0.31/0.39/0.59 | 0.26/0.34/0.55 | 0.20/0.28/0.46 | 0.16/0.24/0.48 | 0.15/0.24/0.41 |
| Small chunked | 0.51/0.67/1.08 | 0.61/1.03/1.47 | 0.37/0.46/0.71 | 0.31/0.39/0.57 | 0.28/0.37/0.58 | 0.24/0.34/0.59 | 0.19/0.30/0.59 | 0.16/0.25/0.50 |
| Large fixed | 1.65/4.96/6.08 | 1.06/1.48/2.40 | 0.63/0.97/1.78 | 0.62/0.92/1.70 | 0.64/0.96/1.85 | 0.97/1.34/2.18 | 0.62/0.94/1.74 | 0.75/1.16/2.31 |
| Large chunked | 2.67/8.19/21.19 | 2.95/7.43/24.43 | 2.18/8.12/49.64 | 1.86/4.35/20.33 | 1.80/3.58/16.98 | 2.45/5.91/19.41 | 1.48/3.41/18.16 | 1.92/6.05/37.60 |
