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
| **STJ_Reflection**                            | **Small_1Item**     | **False**   |   **142.5 μs** |  **17.62 μs** |  **25.83 μs** |   **136.4 μs** |  **1.03** |    **0.25** |  **0.4883** |       **-** |       **-** |   **7.35 KB** |        **1.00** |
| STJ_SourceGen                             | Small_1Item     | False   |   144.7 μs |  22.53 μs |  32.32 μs |   134.6 μs |  1.05 |    0.29 |  0.4883 |       - |       - |   7.37 KB |        1.00 |
| JsonSrcGen_Shipped                        | Small_1Item     | False   |   119.8 μs |   8.44 μs |  11.27 μs |   120.3 μs |  0.87 |    0.16 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Hand_Read_Hand_Write                      | Small_1Item     | False   |   138.5 μs |  19.27 μs |  28.84 μs |   138.3 μs |  1.00 |    0.26 |  0.4883 |       - |       - |   7.12 KB |        0.97 |
| Hand_Read_Shipped_Write                   | Small_1Item     | False   |   115.5 μs |   6.04 μs |   9.05 μs |   115.7 μs |  0.83 |    0.15 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Shipped_Read_Hand_Write                   | Small_1Item     | False   |   121.5 μs |  14.60 μs |  20.94 μs |   115.5 μs |  0.88 |    0.21 |  0.4883 |       - |       - |   7.11 KB |        0.97 |
| Shipped_Read_PipeWrite_WithContentLength  | Small_1Item     | False   |   125.7 μs |  21.55 μs |  32.26 μs |   115.0 μs |  0.91 |    0.28 |  0.4883 |       - |       - |   6.99 KB |        0.95 |
| Shipped_Read_PipeWrite_NoContentLength    | Small_1Item     | False   |   117.1 μs |  13.71 μs |  19.66 μs |   112.6 μs |  0.85 |    0.20 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item     | False   |   197.6 μs |  74.05 μs |  98.86 μs |   118.2 μs |  1.43 |    0.75 |  0.4883 |       - |       - |    7.1 KB |        0.97 |
|                                           |                 |         |            |           |           |            |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Small_1Item**     | **True**    |   **251.7 μs** |  **58.62 μs** |  **82.17 μs** |   **211.6 μs** |  **1.10** |    **0.49** |       **-** |       **-** |       **-** |   **8.47 KB** |        **1.00** |
| STJ_SourceGen                             | Small_1Item     | True    |   155.8 μs |  14.27 μs |  20.47 μs |   151.4 μs |  0.68 |    0.22 |  0.4883 |       - |       - |   8.49 KB |        1.00 |
| JsonSrcGen_Shipped                        | Small_1Item     | True    |   150.2 μs |  16.76 μs |  25.09 μs |   144.9 μs |  0.66 |    0.23 |  0.4883 |       - |       - |   8.06 KB |        0.95 |
| Hand_Read_Hand_Write                      | Small_1Item     | True    |   144.2 μs |  16.07 μs |  23.56 μs |   138.9 μs |  0.63 |    0.22 |  0.4883 |       - |       - |   8.24 KB |        0.97 |
| Hand_Read_Shipped_Write                   | Small_1Item     | True    |   119.5 μs |   6.93 μs |   9.49 μs |   116.3 μs |  0.52 |    0.16 |  0.4883 |       - |       - |   8.04 KB |        0.95 |
| Shipped_Read_Hand_Write                   | Small_1Item     | True    |   117.7 μs |   7.24 μs |  10.16 μs |   115.1 μs |  0.52 |    0.16 |  0.4883 |       - |       - |   8.24 KB |        0.97 |
| Shipped_Read_PipeWrite_WithContentLength  | Small_1Item     | True    |   118.3 μs |   6.82 μs |   9.99 μs |   117.8 μs |  0.52 |    0.16 |  0.4883 |       - |       - |    8.1 KB |        0.96 |
| Shipped_Read_PipeWrite_NoContentLength    | Small_1Item     | True    |   120.3 μs |   8.90 μs |  13.05 μs |   116.7 μs |  0.53 |    0.17 |  0.4883 |       - |       - |   8.04 KB |        0.95 |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item     | True    |   119.8 μs |   8.53 μs |  11.96 μs |   115.7 μs |  0.52 |    0.17 |  0.4883 |       - |       - |   8.17 KB |        0.96 |
|                                           |                 |         |            |           |           |            |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Large_1000Items** | **False**   | **1,521.8 μs** | **128.83 μs** | **188.84 μs** | **1,488.7 μs** |  **1.01** |    **0.17** | **46.8750** | **39.0625** | **35.1563** | **378.69 KB** |        **1.00** |
| STJ_SourceGen                             | Large_1000Items | False   | 1,561.6 μs |  90.89 μs | 133.22 μs | 1,542.8 μs |  1.04 |    0.15 | 46.8750 | 39.0625 | 35.1563 | 378.18 KB |        1.00 |
| JsonSrcGen_Shipped                        | Large_1000Items | False   | 1,151.6 μs |  86.90 μs | 127.38 μs | 1,138.0 μs |  0.77 |    0.12 | 46.8750 | 35.1563 | 35.1563 | 375.79 KB |        0.99 |
| Hand_Read_Hand_Write                      | Large_1000Items | False   | 2,472.4 μs | 343.01 μs | 513.40 μs | 2,338.6 μs |  1.65 |    0.39 | 70.3125 | 58.5938 | 58.5938 | 489.13 KB |        1.29 |
| Hand_Read_Shipped_Write                   | Large_1000Items | False   | 1,115.7 μs |  69.45 μs | 101.79 μs | 1,092.8 μs |  0.74 |    0.11 | 46.8750 | 37.1094 | 35.1563 | 376.07 KB |        0.99 |
| Shipped_Read_Hand_Write                   | Large_1000Items | False   | 2,897.9 μs | 635.14 μs | 950.65 μs | 2,786.0 μs |  1.93 |    0.67 | 66.4063 | 54.6875 | 54.6875 | 489.05 KB |        1.29 |
| Shipped_Read_PipeWrite_WithContentLength  | Large_1000Items | False   | 3,661.0 μs | 603.04 μs | 883.93 μs | 3,672.2 μs |  2.44 |    0.65 | 54.6875 | 46.8750 | 42.9688 | 376.11 KB |        0.99 |
| Shipped_Read_PipeWrite_NoContentLength    | Large_1000Items | False   | 1,195.5 μs | 108.67 μs | 152.33 μs | 1,200.5 μs |  0.80 |    0.14 | 42.9688 | 35.1563 | 31.2500 | 375.91 KB |        0.99 |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items | False   | 1,112.5 μs | 111.61 μs | 156.46 μs | 1,077.0 μs |  0.74 |    0.13 | 58.5938 | 50.7813 | 46.8750 | 488.89 KB |        1.29 |
|                                           |                 |         |            |           |           |            |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Large_1000Items** | **True**    | **1,430.2 μs** |  **44.92 μs** |  **65.84 μs** | **1,430.9 μs** |  **1.00** |    **0.06** | **46.8750** | **35.1563** | **35.1563** | **381.99 KB** |        **1.00** |
| STJ_SourceGen                             | Large_1000Items | True    | 1,360.2 μs |  32.15 μs |  48.12 μs | 1,359.6 μs |  0.95 |    0.05 | 50.7813 | 42.9688 | 39.0625 | 382.51 KB |        1.00 |
| JsonSrcGen_Shipped                        | Large_1000Items | True    |   961.9 μs |  33.97 μs |  49.79 μs |   962.9 μs |  0.67 |    0.05 | 46.8750 | 35.1563 | 35.1563 | 379.47 KB |        0.99 |
| Hand_Read_Hand_Write                      | Large_1000Items | True    | 1,744.0 μs | 223.62 μs | 327.77 μs | 1,685.1 μs |  1.22 |    0.23 | 58.5938 | 46.8750 | 46.8750 | 491.04 KB |        1.29 |
| Hand_Read_Shipped_Write                   | Large_1000Items | True    |   994.0 μs |  46.80 μs |  70.05 μs | 1,001.2 μs |  0.70 |    0.06 | 46.8750 | 39.0625 | 35.1563 | 379.62 KB |        0.99 |
| Shipped_Read_Hand_Write                   | Large_1000Items | True    | 1,612.2 μs | 295.56 μs | 433.23 μs | 1,484.4 μs |  1.13 |    0.30 | 62.5000 | 54.6875 | 50.7813 |  491.3 KB |        1.29 |
| Shipped_Read_PipeWrite_WithContentLength  | Large_1000Items | True    | 1,643.8 μs | 283.69 μs | 415.84 μs | 1,534.3 μs |  1.15 |    0.29 | 50.7813 | 42.9688 | 39.0625 | 378.29 KB |        0.99 |
| Shipped_Read_PipeWrite_NoContentLength    | Large_1000Items | True    |   973.2 μs |  45.99 μs |  68.83 μs |   991.4 μs |  0.68 |    0.06 | 46.8750 | 35.1563 | 35.1563 | 379.21 KB |        0.99 |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items | True    |   951.2 μs |  39.17 μs |  57.41 μs |   926.3 μs |  0.67 |    0.05 | 62.5000 | 52.7344 | 50.7813 | 492.47 KB |        1.29 |
