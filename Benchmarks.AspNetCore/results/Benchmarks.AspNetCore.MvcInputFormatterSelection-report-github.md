```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                           | N  | Pos   | Mean     | Error      | StdDev   | Ratio | RatioSD |
|--------------------------------- |--- |------ |---------:|-----------:|---------:|------:|--------:|
| SingleFormatter_IfChain          | 1  | First | 378.7 ns |   219.2 ns | 12.02 ns |  1.00 |    0.04 |
| SingleFormatter_FrozenDictionary | 1  | First | 405.3 ns |   533.0 ns | 29.22 ns |  1.07 |    0.07 |
| N_GenericFormatters              | 1  | First | 313.0 ns |   573.6 ns | 31.44 ns |  0.83 |    0.08 |
|                                  |    |       |          |            |          |       |         |
| SingleFormatter_IfChain          | 1  | Last  | 298.2 ns |   686.8 ns | 37.65 ns |  1.01 |    0.15 |
| SingleFormatter_FrozenDictionary | 1  | Last  | 462.1 ns |   856.5 ns | 46.95 ns |  1.57 |    0.21 |
| N_GenericFormatters              | 1  | Last  | 339.8 ns |   259.2 ns | 14.21 ns |  1.15 |    0.13 |
|                                  |    |       |          |            |          |       |         |
| SingleFormatter_IfChain          | 8  | First | 273.8 ns |   216.2 ns | 11.85 ns |  1.00 |    0.05 |
| SingleFormatter_FrozenDictionary | 8  | First | 331.6 ns |   542.5 ns | 29.74 ns |  1.21 |    0.10 |
| N_GenericFormatters              | 8  | First | 431.4 ns | 1,304.1 ns | 71.48 ns |  1.58 |    0.23 |
|                                  |    |       |          |            |          |       |         |
| SingleFormatter_IfChain          | 8  | Last  | 297.4 ns |   161.5 ns |  8.85 ns |  1.00 |    0.04 |
| SingleFormatter_FrozenDictionary | 8  | Last  | 315.8 ns |   582.0 ns | 31.90 ns |  1.06 |    0.10 |
| N_GenericFormatters              | 8  | Last  | 544.7 ns |   492.2 ns | 26.98 ns |  1.83 |    0.09 |
|                                  |    |       |          |            |          |       |         |
| SingleFormatter_IfChain          | 32 | First | 485.2 ns |   140.3 ns |  7.69 ns |  1.00 |    0.02 |
| SingleFormatter_FrozenDictionary | 32 | First | 396.0 ns |   535.1 ns | 29.33 ns |  0.82 |    0.05 |
| N_GenericFormatters              | 32 | First | 341.9 ns |   674.4 ns | 36.97 ns |  0.70 |    0.07 |
|                                  |    |       |          |            |          |       |         |
| SingleFormatter_IfChain          | 32 | Last  | 306.6 ns |   269.2 ns | 14.76 ns |  1.00 |    0.06 |
| SingleFormatter_FrozenDictionary | 32 | Last  | 309.4 ns |   118.2 ns |  6.48 ns |  1.01 |    0.05 |
| N_GenericFormatters              | 32 | Last  | 587.1 ns |   381.7 ns | 20.92 ns |  1.92 |    0.10 |

**Contention:** an unrelated BenchmarkDotNet session in `C:\repos\.local\cb-paper` was running on the same machine. Treat timing and ratios as directional; see the [benchmark README](../README.md#environment).
