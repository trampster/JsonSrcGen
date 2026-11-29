```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                                    | Payload         | Chunked | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Gen0    | Gen1    | Gen2    | Allocated | Alloc Ratio |
|------------------------------------------ |---------------- |-------- |-----------:|----------:|----------:|-----------:|------:|--------:|--------:|--------:|--------:|----------:|------------:|
| **STJ_Reflection**                            | **Small_1Item**     | **False**   |   **179.9 μs** |  **28.21 μs** |  **41.36 μs** |   **186.8 μs** |  **1.06** |    **0.35** |  **0.4883** |       **-** |       **-** |   **7.35 KB** |        **1.00** |
| STJ_SourceGen                             | Small_1Item     | False   |   155.5 μs |  26.54 μs |  39.73 μs |   149.2 μs |  0.91 |    0.32 |  0.4883 |       - |       - |   7.35 KB |        1.00 |
| JsonSrcGen_Shipped                        | Small_1Item     | False   |   131.6 μs |  17.68 μs |  25.92 μs |   132.4 μs |  0.77 |    0.24 |  0.4883 |       - |       - |   6.94 KB |        0.94 |
| Hand_Read_Hand_Write                      | Small_1Item     | False   |   150.6 μs |  22.66 μs |  33.22 μs |   137.3 μs |  0.88 |    0.29 |  0.4883 |       - |       - |   7.13 KB |        0.97 |
| Hand_Read_Shipped_Write                   | Small_1Item     | False   |   130.0 μs |  10.18 μs |  15.24 μs |   125.8 μs |  0.76 |    0.21 |  0.4883 |       - |       - |   6.91 KB |        0.94 |
| Shipped_Read_Hand_Write                   | Small_1Item     | False   |   125.9 μs |   8.56 μs |  12.55 μs |   123.4 μs |  0.74 |    0.19 |  0.4883 |       - |       - |   7.12 KB |        0.97 |
| Shipped_Read_PipeWrite_WithContentLength  | Small_1Item     | False   |   111.4 μs |   5.82 μs |   8.15 μs |   111.9 μs |  0.65 |    0.17 |  0.4883 |       - |       - |   6.98 KB |        0.95 |
| Shipped_Read_PipeWrite_NoContentLength    | Small_1Item     | False   |   106.3 μs |   4.84 μs |   6.62 μs |   106.0 μs |  0.62 |    0.16 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item     | False   |   105.2 μs |   2.72 μs |   3.81 μs |   104.8 μs |  0.62 |    0.15 |  0.4883 |       - |       - |   7.05 KB |        0.96 |
|                                           |                 |         |            |           |           |            |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Small_1Item**     | **True**    |   **141.8 μs** |   **8.41 μs** |  **12.06 μs** |   **143.0 μs** |  **1.01** |    **0.12** |  **0.4883** |       **-** |       **-** |   **8.47 KB** |        **1.00** |
| STJ_SourceGen                             | Small_1Item     | True    |   130.5 μs |  13.48 μs |  20.17 μs |   120.3 μs |  0.93 |    0.16 |  0.4883 |       - |       - |   8.49 KB |        1.00 |
| JsonSrcGen_Shipped                        | Small_1Item     | True    |   112.5 μs |   6.74 μs |   9.45 μs |   109.0 μs |  0.80 |    0.10 |  0.4883 |       - |       - |   8.04 KB |        0.95 |
| Hand_Read_Hand_Write                      | Small_1Item     | True    |   110.9 μs |   5.56 μs |   7.61 μs |   110.0 μs |  0.79 |    0.09 |  0.4883 |       - |       - |   8.23 KB |        0.97 |
| Hand_Read_Shipped_Write                   | Small_1Item     | True    |   125.2 μs |  13.77 μs |  20.18 μs |   119.6 μs |  0.89 |    0.16 |  0.4883 |       - |       - |   8.06 KB |        0.95 |
| Shipped_Read_Hand_Write                   | Small_1Item     | True    |   128.2 μs |   7.68 μs |  11.02 μs |   129.8 μs |  0.91 |    0.11 |  0.4883 |       - |       - |   8.24 KB |        0.97 |
| Shipped_Read_PipeWrite_WithContentLength  | Small_1Item     | True    |   130.9 μs |   7.18 μs |  10.53 μs |   127.6 μs |  0.93 |    0.11 |  0.4883 |       - |       - |    8.1 KB |        0.96 |
| Shipped_Read_PipeWrite_NoContentLength    | Small_1Item     | True    |   126.5 μs |   7.91 μs |  11.09 μs |   124.0 μs |  0.90 |    0.11 |  0.4883 |       - |       - |   8.04 KB |        0.95 |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item     | True    |   162.7 μs |  19.19 μs |  28.13 μs |   158.8 μs |  1.16 |    0.22 |  0.4883 |       - |       - |   8.17 KB |        0.96 |
|                                           |                 |         |            |           |           |            |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Large_1000Items** | **False**   | **1,517.7 μs** | **121.38 μs** | **181.68 μs** | **1,523.0 μs** |  **1.02** |    **0.19** | **46.8750** | **35.1563** | **35.1563** | **378.02 KB** |        **1.00** |
| STJ_SourceGen                             | Large_1000Items | False   | 1,610.2 μs | 159.06 μs | 238.07 μs | 1,640.5 μs |  1.08 |    0.22 | 50.7813 | 42.9688 | 39.0625 | 378.35 KB |        1.00 |
| JsonSrcGen_Shipped                        | Large_1000Items | False   | 1,252.6 μs | 171.18 μs | 250.91 μs | 1,233.1 μs |  0.84 |    0.21 | 42.9688 | 31.2500 | 31.2500 |  375.9 KB |        0.99 |
| Hand_Read_Hand_Write                      | Large_1000Items | False   | 3,507.0 μs | 544.71 μs | 815.30 μs | 3,425.8 μs |  2.35 |    0.64 | 70.3125 | 62.5000 | 58.5938 | 489.33 KB |        1.29 |
| Hand_Read_Shipped_Write                   | Large_1000Items | False   | 1,313.0 μs | 114.08 μs | 170.75 μs | 1,321.6 μs |  0.88 |    0.17 | 46.8750 | 39.0625 | 35.1563 | 375.99 KB |        0.99 |
| Shipped_Read_Hand_Write                   | Large_1000Items | False   | 3,666.9 μs | 575.84 μs | 825.86 μs | 3,956.1 μs |  2.46 |    0.66 | 62.5000 | 54.6875 | 54.6875 | 488.77 KB |        1.29 |
| Shipped_Read_PipeWrite_WithContentLength  | Large_1000Items | False   | 2,746.4 μs | 395.43 μs | 579.61 μs | 2,646.0 μs |  1.84 |    0.47 | 46.8750 | 39.0625 | 35.1563 | 375.96 KB |        0.99 |
| Shipped_Read_PipeWrite_NoContentLength    | Large_1000Items | False   | 1,183.7 μs |  75.33 μs | 110.42 μs | 1,163.1 μs |  0.79 |    0.14 | 46.8750 | 39.0625 | 35.1563 | 375.91 KB |        0.99 |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items | False   | 1,281.6 μs | 106.38 μs | 149.13 μs | 1,290.4 μs |  0.86 |    0.16 | 62.5000 | 50.7813 | 50.7813 | 489.11 KB |        1.29 |
|                                           |                 |         |            |           |           |            |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Large_1000Items** | **True**    | **1,505.3 μs** |  **40.63 μs** |  **59.56 μs** | **1,498.1 μs** |  **1.00** |    **0.05** | **39.0625** | **31.2500** | **31.2500** | **382.09 KB** |        **1.00** |
| STJ_SourceGen                             | Large_1000Items | True    | 1,453.4 μs |  41.38 μs |  60.65 μs | 1,455.1 μs |  0.97 |    0.05 | 39.0625 | 31.2500 | 31.2500 | 381.96 KB |        1.00 |
| JsonSrcGen_Shipped                        | Large_1000Items | True    | 1,047.0 μs |  31.66 μs |  46.40 μs | 1,056.8 μs |  0.70 |    0.04 | 42.9688 | 31.2500 | 31.2500 | 379.28 KB |        0.99 |
| Hand_Read_Hand_Write                      | Large_1000Items | True    | 1,965.0 μs | 270.69 μs | 370.52 μs | 1,987.7 μs |  1.31 |    0.25 | 58.5938 | 46.8750 | 46.8750 | 491.39 KB |        1.29 |
| Hand_Read_Shipped_Write                   | Large_1000Items | True    | 1,026.0 μs |  27.28 μs |  39.12 μs | 1,019.4 μs |  0.68 |    0.04 | 46.8750 | 35.1563 | 35.1563 | 379.42 KB |        0.99 |
| Shipped_Read_Hand_Write                   | Large_1000Items | True    | 1,958.9 μs | 334.66 μs | 490.54 μs | 1,998.9 μs |  1.30 |    0.32 | 58.5938 | 46.8750 | 46.8750 |  491.6 KB |        1.29 |
| Shipped_Read_PipeWrite_WithContentLength  | Large_1000Items | True    | 1,648.1 μs | 339.33 μs | 497.39 μs | 1,623.8 μs |  1.10 |    0.33 | 46.8750 | 35.1563 | 35.1563 | 378.11 KB |        0.99 |
| Shipped_Read_PipeWrite_NoContentLength    | Large_1000Items | True    | 1,070.9 μs |  60.81 μs |  91.01 μs | 1,039.2 μs |  0.71 |    0.07 | 42.9688 | 31.2500 | 31.2500 | 379.29 KB |        0.99 |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items | True    | 1,049.9 μs |  71.57 μs | 104.91 μs | 1,051.4 μs |  0.70 |    0.07 | 58.5938 | 46.8750 | 46.8750 | 492.39 KB |        1.29 |
