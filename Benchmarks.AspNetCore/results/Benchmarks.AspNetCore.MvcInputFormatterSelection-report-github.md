```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                           | N  | Pos   | Mean     | Error    | StdDev   | Median   | Ratio | RatioSD |
|--------------------------------- |--- |------ |---------:|---------:|---------:|---------:|------:|--------:|
| **SingleFormatter_IfChain**          | **1**  | **First** | **251.2 ns** |  **2.18 ns** |  **3.20 ns** | **250.8 ns** |  **1.00** |    **0.02** |
| SingleFormatter_FrozenDictionary | 1  | First | 260.3 ns |  5.33 ns |  7.81 ns | 260.9 ns |  1.04 |    0.03 |
| N_GenericFormatters              | 1  | First | 258.5 ns |  3.55 ns |  5.09 ns | 259.2 ns |  1.03 |    0.02 |
|                                  |    |       |          |          |          |          |       |         |
| **SingleFormatter_IfChain**          | **1**  | **Last**  | **251.9 ns** |  **2.46 ns** |  **3.61 ns** | **251.8 ns** |  **1.00** |    **0.02** |
| SingleFormatter_FrozenDictionary | 1  | Last  | 258.2 ns |  2.28 ns |  3.41 ns | 258.5 ns |  1.03 |    0.02 |
| N_GenericFormatters              | 1  | Last  | 257.7 ns |  3.75 ns |  5.26 ns | 258.2 ns |  1.02 |    0.03 |
|                                  |    |       |          |          |          |          |       |         |
| **SingleFormatter_IfChain**          | **8**  | **First** | **257.8 ns** |  **3.48 ns** |  **4.88 ns** | **258.9 ns** |  **1.00** |    **0.03** |
| SingleFormatter_FrozenDictionary | 8  | First | 258.9 ns |  5.19 ns |  7.61 ns | 260.3 ns |  1.00 |    0.03 |
| N_GenericFormatters              | 8  | First | 255.7 ns |  2.81 ns |  4.12 ns | 255.9 ns |  0.99 |    0.02 |
|                                  |    |       |          |          |          |          |       |         |
| **SingleFormatter_IfChain**          | **8**  | **Last**  | **259.7 ns** |  **3.55 ns** |  **5.21 ns** | **260.6 ns** |  **1.00** |    **0.03** |
| SingleFormatter_FrozenDictionary | 8  | Last  | 261.6 ns |  4.45 ns |  6.52 ns | 263.2 ns |  1.01 |    0.03 |
| N_GenericFormatters              | 8  | Last  | 306.8 ns |  7.62 ns | 11.40 ns | 310.8 ns |  1.18 |    0.05 |
|                                  |    |       |          |          |          |          |       |         |
| **SingleFormatter_IfChain**          | **32** | **First** | **258.5 ns** |  **3.30 ns** |  **4.62 ns** | **257.3 ns** |  **1.00** |    **0.02** |
| SingleFormatter_FrozenDictionary | 32 | First | 341.6 ns | 36.83 ns | 55.13 ns | 341.3 ns |  1.32 |    0.21 |
| N_GenericFormatters              | 32 | First | 271.2 ns | 17.94 ns | 25.73 ns | 258.6 ns |  1.05 |    0.10 |
|                                  |    |       |          |          |          |          |       |         |
| **SingleFormatter_IfChain**          | **32** | **Last**  | **297.2 ns** | **47.45 ns** | **68.05 ns** | **261.2 ns** |  **1.04** |    **0.29** |
| SingleFormatter_FrozenDictionary | 32 | Last  | 291.5 ns | 25.54 ns | 36.63 ns | 268.8 ns |  1.02 |    0.21 |
| N_GenericFormatters              | 32 | Last  | 512.1 ns |  6.82 ns |  9.78 ns | 511.5 ns |  1.79 |    0.30 |
