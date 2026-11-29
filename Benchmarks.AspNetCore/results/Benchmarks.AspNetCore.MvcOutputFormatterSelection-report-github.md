```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                           | N  | Pos   | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD |
|--------------------------------- |--- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|
| **SingleFormatter_IfChain**          | **1**  | **First** |   **577.3 ns** | **42.94 ns** | **57.32 ns** |   **557.1 ns** |  **1.01** |    **0.14** |
| SingleFormatter_FrozenDictionary | 1  | First |   579.7 ns | 57.38 ns | 80.44 ns |   561.0 ns |  1.01 |    0.17 |
| N_GenericFormatters              | 1  | First |   517.1 ns |  9.97 ns | 14.30 ns |   520.4 ns |  0.90 |    0.09 |
|                                  |    |       |            |          |          |            |       |         |
| **SingleFormatter_IfChain**          | **1**  | **Last**  |   **507.8 ns** |  **6.51 ns** |  **9.12 ns** |   **509.0 ns** |  **1.00** |    **0.03** |
| SingleFormatter_FrozenDictionary | 1  | Last  |   505.5 ns |  5.50 ns |  7.71 ns |   505.0 ns |  1.00 |    0.02 |
| N_GenericFormatters              | 1  | Last  |   505.9 ns | 10.69 ns | 14.63 ns |   504.7 ns |  1.00 |    0.03 |
|                                  |    |       |            |          |          |            |       |         |
| **SingleFormatter_IfChain**          | **8**  | **First** |   **515.7 ns** |  **5.81 ns** |  **8.52 ns** |   **513.8 ns** |  **1.00** |    **0.02** |
| SingleFormatter_FrozenDictionary | 8  | First |   542.9 ns |  5.96 ns |  8.54 ns |   541.0 ns |  1.05 |    0.02 |
| N_GenericFormatters              | 8  | First |   516.7 ns |  8.95 ns | 12.54 ns |   516.8 ns |  1.00 |    0.03 |
|                                  |    |       |            |          |          |            |       |         |
| **SingleFormatter_IfChain**          | **8**  | **Last**  |   **524.9 ns** |  **6.75 ns** |  **9.89 ns** |   **528.5 ns** |  **1.00** |    **0.03** |
| SingleFormatter_FrozenDictionary | 8  | Last  |   589.1 ns | 57.57 ns | 82.57 ns |   549.0 ns |  1.12 |    0.16 |
| N_GenericFormatters              | 8  | Last  |   642.7 ns | 16.38 ns | 21.87 ns |   636.2 ns |  1.22 |    0.05 |
|                                  |    |       |            |          |          |            |       |         |
| **SingleFormatter_IfChain**          | **32** | **First** |   **522.4 ns** | **12.33 ns** | **18.08 ns** |   **518.7 ns** |  **1.00** |    **0.05** |
| SingleFormatter_FrozenDictionary | 32 | First |   621.3 ns | 55.28 ns | 79.28 ns |   574.1 ns |  1.19 |    0.15 |
| N_GenericFormatters              | 32 | First |   510.5 ns |  6.30 ns |  9.04 ns |   511.9 ns |  0.98 |    0.04 |
|                                  |    |       |            |          |          |            |       |         |
| **SingleFormatter_IfChain**          | **32** | **Last**  |   **530.5 ns** |  **4.19 ns** |  **5.59 ns** |   **531.0 ns** |  **1.00** |    **0.01** |
| SingleFormatter_FrozenDictionary | 32 | Last  |   545.9 ns | 14.25 ns | 20.44 ns |   546.8 ns |  1.03 |    0.04 |
| N_GenericFormatters              | 32 | Last  | 1,217.1 ns | 28.53 ns | 41.82 ns | 1,217.6 ns |  2.29 |    0.08 |
