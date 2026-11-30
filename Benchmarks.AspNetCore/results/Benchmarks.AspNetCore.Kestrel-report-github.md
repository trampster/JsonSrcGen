```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                                    | Payload         | Chunked | Mean       | Error     | StdDev    | Ratio | RatioSD | Gen0    | Gen1    | Gen2    | Allocated | Alloc Ratio |
|------------------------------------------ |---------------- |-------- |-----------:|----------:|----------:|------:|--------:|--------:|--------:|--------:|----------:|------------:|
| **STJ_Reflection**                            | **Small_1Item**     | **False**   |   **126.7 μs** |  **12.75 μs** |  **18.69 μs** |  **1.02** |    **0.20** |  **0.4883** |       **-** |       **-** |   **7.35 KB** |        **1.00** |
| STJ_SourceGen                             | Small_1Item     | False   |   132.0 μs |  13.77 μs |  20.60 μs |  1.06 |    0.21 |  0.4883 |       - |       - |   7.35 KB |        1.00 |
| JsonSrcGen_Shipped                        | Small_1Item     | False   |   115.9 μs |   9.93 μs |  14.56 μs |  0.93 |    0.17 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Hand_Read_Hand_Write                      | Small_1Item     | False   |   110.0 μs |   5.37 μs |   8.04 μs |  0.88 |    0.13 |  0.4883 |       - |       - |   7.11 KB |        0.97 |
| Hand_Read_Shipped_Write                   | Small_1Item     | False   |   115.0 μs |   8.11 μs |  12.14 μs |  0.92 |    0.15 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Shipped_Read_Hand_Write                   | Small_1Item     | False   |   106.3 μs |   4.39 μs |   6.43 μs |  0.85 |    0.12 |  0.4883 |       - |       - |   7.11 KB |        0.97 |
| Shipped_Read_PipeWrite_WithContentLength  | Small_1Item     | False   |   107.6 μs |   3.77 μs |   5.52 μs |  0.87 |    0.12 |  0.4883 |       - |       - |   6.99 KB |        0.95 |
| Shipped_Read_PipeWrite_NoContentLength    | Small_1Item     | False   |   119.7 μs |  11.56 μs |  16.94 μs |  0.96 |    0.18 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item     | False   |   108.5 μs |   5.58 μs |   8.17 μs |  0.87 |    0.13 |  0.4883 |       - |       - |   7.05 KB |        0.96 |
|                                           |                 |         |            |           |           |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Small_1Item**     | **True**    |   **135.4 μs** |  **13.97 μs** |  **20.48 μs** |  **1.02** |    **0.20** |  **0.4883** |       **-** |       **-** |   **8.48 KB** |        **1.00** |
| STJ_SourceGen                             | Small_1Item     | True    |   134.9 μs |  12.26 μs |  17.58 μs |  1.02 |    0.19 |  0.4883 |       - |       - |   8.46 KB |        1.00 |
| JsonSrcGen_Shipped                        | Small_1Item     | True    |   114.6 μs |   5.29 μs |   7.41 μs |  0.86 |    0.13 |  0.4883 |       - |       - |   8.04 KB |        0.95 |
| Hand_Read_Hand_Write                      | Small_1Item     | True    |   116.7 μs |   9.28 μs |  13.60 μs |  0.88 |    0.15 |  0.4883 |       - |       - |   8.24 KB |        0.97 |
| Hand_Read_Shipped_Write                   | Small_1Item     | True    |   120.2 μs |  10.39 μs |  14.91 μs |  0.90 |    0.16 |  0.4883 |       - |       - |   8.04 KB |        0.95 |
| Shipped_Read_Hand_Write                   | Small_1Item     | True    |   112.8 μs |   8.46 μs |  12.14 μs |  0.85 |    0.14 |  0.4883 |       - |       - |   8.23 KB |        0.97 |
| Shipped_Read_PipeWrite_WithContentLength  | Small_1Item     | True    |   113.3 μs |   8.19 μs |  11.48 μs |  0.85 |    0.14 |  0.4883 |       - |       - |    8.1 KB |        0.96 |
| Shipped_Read_PipeWrite_NoContentLength    | Small_1Item     | True    |   120.4 μs |  10.07 μs |  14.76 μs |  0.91 |    0.16 |  0.4883 |       - |       - |   8.04 KB |        0.95 |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item     | True    |   115.4 μs |   9.04 μs |  12.37 μs |  0.87 |    0.15 |  0.4883 |       - |       - |   8.18 KB |        0.97 |
|                                           |                 |         |            |           |           |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Large_1000Items** | **False**   | **1,562.3 μs** | **131.56 μs** | **192.83 μs** |  **1.01** |    **0.17** | **46.8750** | **35.1563** | **35.1563** | **377.93 KB** |        **1.00** |
| STJ_SourceGen                             | Large_1000Items | False   | 1,450.6 μs |  78.95 μs | 115.72 μs |  0.94 |    0.13 | 50.7813 | 39.0625 | 39.0625 | 377.98 KB |        1.00 |
| JsonSrcGen_Shipped                        | Large_1000Items | False   | 1,396.4 μs | 301.20 μs | 431.98 μs |  0.91 |    0.30 | 46.8750 | 35.1563 | 35.1563 | 375.79 KB |        0.99 |
| Hand_Read_Hand_Write                      | Large_1000Items | False   | 3,234.7 μs | 639.56 μs | 957.26 μs |  2.10 |    0.66 | 66.4063 | 54.6875 | 54.6875 | 489.12 KB |        1.29 |
| Hand_Read_Shipped_Write                   | Large_1000Items | False   | 1,154.6 μs | 109.31 μs | 163.61 μs |  0.75 |    0.13 | 46.8750 | 35.1563 | 35.1563 | 375.71 KB |        0.99 |
| Shipped_Read_Hand_Write                   | Large_1000Items | False   | 2,778.1 μs | 387.13 μs | 579.43 μs |  1.80 |    0.42 | 62.5000 | 54.6875 | 50.7813 | 489.23 KB |        1.29 |
| Shipped_Read_PipeWrite_WithContentLength  | Large_1000Items | False   | 2,664.7 μs | 444.58 μs | 651.66 μs |  1.73 |    0.46 | 46.8750 | 35.1563 | 35.1563 | 376.02 KB |        0.99 |
| Shipped_Read_PipeWrite_NoContentLength    | Large_1000Items | False   | 1,324.0 μs | 312.14 μs | 467.20 μs |  0.86 |    0.32 | 46.8750 | 35.1563 | 35.1563 | 375.95 KB |        0.99 |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items | False   | 1,703.8 μs | 399.47 μs | 597.91 μs |  1.11 |    0.40 | 62.5000 | 54.6875 | 50.7813 | 488.83 KB |        1.29 |
|                                           |                 |         |            |           |           |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Large_1000Items** | **True**    | **1,384.6 μs** |  **35.42 μs** |  **51.92 μs** |  **1.00** |    **0.05** | **46.8750** | **35.1563** | **35.1563** | **382.33 KB** |        **1.00** |
| STJ_SourceGen                             | Large_1000Items | True    | 1,347.7 μs |  24.71 μs |  34.64 μs |  0.97 |    0.04 | 46.8750 | 39.0625 | 35.1563 | 382.21 KB |        1.00 |
| JsonSrcGen_Shipped                        | Large_1000Items | True    |   960.3 μs |  37.83 μs |  56.62 μs |  0.69 |    0.05 | 42.9688 | 31.2500 | 31.2500 | 379.29 KB |        0.99 |
| Hand_Read_Hand_Write                      | Large_1000Items | True    | 1,748.7 μs | 185.85 μs | 272.41 μs |  1.26 |    0.20 | 58.5938 | 46.8750 | 46.8750 | 491.22 KB |        1.28 |
| Hand_Read_Shipped_Write                   | Large_1000Items | True    |   952.4 μs |  30.01 μs |  44.92 μs |  0.69 |    0.04 | 46.8750 | 39.0625 | 35.1563 | 379.58 KB |        0.99 |
| Shipped_Read_Hand_Write                   | Large_1000Items | True    | 1,465.6 μs | 159.51 μs | 238.74 μs |  1.06 |    0.17 | 54.6875 | 42.9688 | 42.9688 | 491.12 KB |        1.28 |
| Shipped_Read_PipeWrite_WithContentLength  | Large_1000Items | True    | 1,447.4 μs | 177.01 μs | 248.15 μs |  1.05 |    0.18 | 42.9688 | 35.1563 | 31.2500 | 378.24 KB |        0.99 |
| Shipped_Read_PipeWrite_NoContentLength    | Large_1000Items | True    |   923.4 μs |  34.44 μs |  50.49 μs |  0.67 |    0.04 | 42.9688 | 31.2500 | 31.2500 | 378.91 KB |        0.99 |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items | True    |   978.0 μs |  39.42 μs |  57.77 μs |  0.71 |    0.05 | 58.5938 | 46.8750 | 46.8750 | 492.53 KB |        1.29 |
