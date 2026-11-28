```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                           | N  | Pos   | Mean       | Error       | StdDev    | Ratio | RatioSD |
|--------------------------------- |--- |------ |-----------:|------------:|----------:|------:|--------:|
| SingleFormatter_IfChain          | 1  | First |   661.7 ns |   987.12 ns |  54.11 ns |  1.00 |    0.10 |
| SingleFormatter_FrozenDictionary | 1  | First |   612.6 ns | 1,630.35 ns |  89.36 ns |  0.93 |    0.14 |
| N_GenericFormatters              | 1  | First |   837.6 ns | 1,928.95 ns | 105.73 ns |  1.27 |    0.17 |
|                                  |    |       |            |             |           |       |         |
| SingleFormatter_IfChain          | 1  | Last  |   594.9 ns |   627.79 ns |  34.41 ns |  1.00 |    0.07 |
| SingleFormatter_FrozenDictionary | 1  | Last  |   602.4 ns |    75.10 ns |   4.12 ns |  1.01 |    0.05 |
| N_GenericFormatters              | 1  | Last  |   835.5 ns |   586.83 ns |  32.17 ns |  1.41 |    0.08 |
|                                  |    |       |            |             |           |       |         |
| SingleFormatter_IfChain          | 8  | First | 1,012.6 ns |    53.58 ns |   2.94 ns |  1.00 |    0.00 |
| SingleFormatter_FrozenDictionary | 8  | First |   915.4 ns |   477.58 ns |  26.18 ns |  0.90 |    0.02 |
| N_GenericFormatters              | 8  | First |   960.5 ns |    49.90 ns |   2.74 ns |  0.95 |    0.00 |
|                                  |    |       |            |             |           |       |         |
| SingleFormatter_IfChain          | 8  | Last  |   968.0 ns |   136.04 ns |   7.46 ns |  1.00 |    0.01 |
| SingleFormatter_FrozenDictionary | 8  | Last  |   543.7 ns |   192.06 ns |  10.53 ns |  0.56 |    0.01 |
| N_GenericFormatters              | 8  | Last  | 1,191.5 ns | 3,712.95 ns | 203.52 ns |  1.23 |    0.18 |
|                                  |    |       |            |             |           |       |         |
| SingleFormatter_IfChain          | 32 | First |   656.2 ns |   680.35 ns |  37.29 ns |  1.00 |    0.07 |
| SingleFormatter_FrozenDictionary | 32 | First |   768.5 ns | 1,615.58 ns |  88.56 ns |  1.17 |    0.13 |
| N_GenericFormatters              | 32 | First |   712.6 ns | 2,652.16 ns | 145.37 ns |  1.09 |    0.20 |
|                                  |    |       |            |             |           |       |         |
| SingleFormatter_IfChain          | 32 | Last  |   669.3 ns |   404.84 ns |  22.19 ns |  1.00 |    0.04 |
| SingleFormatter_FrozenDictionary | 32 | Last  |   629.4 ns |   561.01 ns |  30.75 ns |  0.94 |    0.05 |
| N_GenericFormatters              | 32 | Last  | 1,610.4 ns | 4,531.97 ns | 248.41 ns |  2.41 |    0.33 |

**Contention:** an unrelated BenchmarkDotNet session in `C:\repos\.local\cb-paper` was running on the same machine. Treat timing and ratios as directional; see the [benchmark README](../README.md#environment).
