```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method               | Payload         | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD | Gen0    | Gen1    | Gen2    | Allocated | Alloc Ratio |
|--------------------- |---------------- |------------:|----------:|----------:|------------:|------:|--------:|--------:|--------:|--------:|----------:|------------:|
| **STJ_Reflection**       | **Small_1Item**     |   **119.02 μs** |  **27.81 μs** |  **41.63 μs** |   **114.01 μs** |  **1.11** |    **0.52** |  **0.9766** |       **-** |       **-** |  **14.66 KB** |        **1.00** |
| STJ_SourceGen        | Small_1Item     |   109.12 μs |  21.42 μs |  32.06 μs |   100.94 μs |  1.02 |    0.43 |  0.9766 |       - |       - |  14.65 KB |        1.00 |
| JsonSrcGen_Formatter | Small_1Item     |    53.14 μs |  17.24 μs |  25.81 μs |    39.37 μs |  0.49 |    0.29 |  0.9766 |       - |       - |  14.46 KB |        0.99 |
|                      |                 |             |           |           |             |       |         |         |         |         |           |             |
| **STJ_Reflection**       | **Large_1000Items** | **1,669.14 μs** | **200.48 μs** | **287.52 μs** | **1,612.78 μs** |  **1.03** |    **0.25** | **54.6875** | **46.8750** | **46.8750** | **381.41 KB** |        **1.00** |
| STJ_SourceGen        | Large_1000Items | 1,178.37 μs |  34.54 μs |  50.63 μs | 1,163.76 μs |  0.73 |    0.13 | 66.4063 | 54.6875 | 54.6875 | 381.62 KB |        1.00 |
| JsonSrcGen_Formatter | Large_1000Items |   764.46 μs |  77.63 μs | 113.79 μs |   717.16 μs |  0.47 |    0.11 | 62.5000 | 54.6875 | 50.7813 | 380.66 KB |        1.00 |

**Contention:** an unrelated BenchmarkDotNet session in `C:\repos\.local\cb-paper` ran on the same machine. Other benchmark work also overlapped; treat timing and ratios as directional. See the [benchmark README](../README.md#environment).
