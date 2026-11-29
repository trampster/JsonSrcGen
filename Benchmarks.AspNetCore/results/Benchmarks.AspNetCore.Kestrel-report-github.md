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
| **STJ_Reflection**                            | **Small_1Item**     | **False**   |   **135.6 μs** |  **17.65 μs** |  **26.41 μs** |  **1.03** |    **0.26** |  **0.4883** |       **-** |       **-** |   **7.36 KB** |        **1.00** |
| STJ_SourceGen                             | Small_1Item     | False   |   129.0 μs |  12.28 μs |  18.00 μs |  0.98 |    0.21 |  0.4883 |       - |       - |   7.35 KB |        1.00 |
| JsonSrcGen_Shipped                        | Small_1Item     | False   |   114.1 μs |   7.19 μs |  10.31 μs |  0.87 |    0.16 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Hand_Read_Hand_Write                      | Small_1Item     | False   |   106.2 μs |   4.11 μs |   5.62 μs |  0.81 |    0.14 |  0.4883 |       - |       - |   7.11 KB |        0.97 |
| Hand_Read_Shipped_Write                   | Small_1Item     | False   |   120.6 μs |  13.77 μs |  20.61 μs |  0.92 |    0.22 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Shipped_Read_Hand_Write                   | Small_1Item     | False   |   107.2 μs |   3.58 μs |   5.02 μs |  0.82 |    0.14 |  0.4883 |       - |       - |   7.13 KB |        0.97 |
| Shipped_Read_PipeWrite_WithContentLength  | Small_1Item     | False   |   106.9 μs |   3.72 μs |   5.34 μs |  0.81 |    0.14 |  0.4883 |       - |       - |   6.98 KB |        0.95 |
| Shipped_Read_PipeWrite_NoContentLength    | Small_1Item     | False   |   115.2 μs |  10.56 μs |  15.80 μs |  0.88 |    0.19 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item     | False   |   114.1 μs |   8.80 μs |  13.17 μs |  0.87 |    0.17 |  0.4883 |       - |       - |   7.05 KB |        0.96 |
|                                           |                 |         |            |           |           |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Small_1Item**     | **True**    |   **138.7 μs** |  **16.65 μs** |  **24.92 μs** |  **1.03** |    **0.24** |  **0.4883** |       **-** |       **-** |   **8.47 KB** |        **1.00** |
| STJ_SourceGen                             | Small_1Item     | True    |   132.6 μs |  13.37 μs |  19.60 μs |  0.98 |    0.21 |  0.4883 |       - |       - |   8.48 KB |        1.00 |
| JsonSrcGen_Shipped                        | Small_1Item     | True    |   116.1 μs |   7.61 μs |  10.91 μs |  0.86 |    0.15 |  0.4883 |       - |       - |   8.04 KB |        0.95 |
| Hand_Read_Hand_Write                      | Small_1Item     | True    |   117.9 μs |   7.47 μs |  10.47 μs |  0.87 |    0.15 |  0.4883 |       - |       - |   8.23 KB |        0.97 |
| Hand_Read_Shipped_Write                   | Small_1Item     | True    |   124.7 μs |  10.29 μs |  15.08 μs |  0.92 |    0.18 |  0.4883 |       - |       - |   8.04 KB |        0.95 |
| Shipped_Read_Hand_Write                   | Small_1Item     | True    |   120.6 μs |  10.38 μs |  15.22 μs |  0.89 |    0.18 |  0.4883 |       - |       - |   8.23 KB |        0.97 |
| Shipped_Read_PipeWrite_WithContentLength  | Small_1Item     | True    |   114.9 μs |   7.07 μs |  10.14 μs |  0.85 |    0.15 |  0.4883 |       - |       - |   8.11 KB |        0.96 |
| Shipped_Read_PipeWrite_NoContentLength    | Small_1Item     | True    |   116.5 μs |   6.49 μs |   9.10 μs |  0.86 |    0.15 |  0.4883 |       - |       - |   8.03 KB |        0.95 |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item     | True    |   118.0 μs |   8.63 μs |  12.65 μs |  0.87 |    0.16 |  0.4883 |       - |       - |   8.17 KB |        0.96 |
|                                           |                 |         |            |           |           |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Large_1000Items** | **False**   | **1,516.1 μs** |  **95.09 μs** | **142.32 μs** |  **1.01** |    **0.13** | **46.8750** | **39.0625** | **35.1563** |  **378.2 KB** |        **1.00** |
| STJ_SourceGen                             | Large_1000Items | False   | 1,563.9 μs | 128.59 μs | 180.26 μs |  1.04 |    0.15 | 50.7813 | 42.9688 | 39.0625 |    378 KB |        1.00 |
| JsonSrcGen_Shipped                        | Large_1000Items | False   | 1,221.5 μs | 134.80 μs | 197.58 μs |  0.81 |    0.15 | 46.8750 | 35.1563 | 35.1563 | 375.93 KB |        0.99 |
| Hand_Read_Hand_Write                      | Large_1000Items | False   | 2,810.4 μs | 556.99 μs | 833.67 μs |  1.87 |    0.57 | 62.5000 | 54.6875 | 50.7813 |  489.1 KB |        1.29 |
| Hand_Read_Shipped_Write                   | Large_1000Items | False   | 1,092.5 μs |  67.53 μs |  96.85 μs |  0.73 |    0.09 | 46.8750 | 35.1563 | 35.1563 | 375.91 KB |        0.99 |
| Shipped_Read_Hand_Write                   | Large_1000Items | False   | 2,708.8 μs | 483.99 μs | 709.42 μs |  1.80 |    0.49 | 66.4063 | 58.5938 | 54.6875 | 489.13 KB |        1.29 |
| Shipped_Read_PipeWrite_WithContentLength  | Large_1000Items | False   | 2,458.6 μs | 427.77 μs | 627.01 μs |  1.64 |    0.44 | 46.8750 | 35.1563 | 35.1563 | 375.98 KB |        0.99 |
| Shipped_Read_PipeWrite_NoContentLength    | Large_1000Items | False   | 1,218.4 μs | 148.93 μs | 222.91 μs |  0.81 |    0.16 | 46.8750 | 39.0625 | 35.1563 | 376.09 KB |        0.99 |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items | False   | 1,329.3 μs | 196.60 μs | 288.17 μs |  0.88 |    0.21 | 64.4531 | 56.6406 | 52.7344 | 488.88 KB |        1.29 |
|                                           |                 |         |            |           |           |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Large_1000Items** | **True**    | **1,497.2 μs** |  **40.09 μs** |  **57.49 μs** |  **1.00** |    **0.05** | **39.0625** | **31.2500** | **31.2500** | **382.24 KB** |        **1.00** |
| STJ_SourceGen                             | Large_1000Items | True    | 1,358.6 μs |  48.64 μs |  72.80 μs |  0.91 |    0.06 | 46.8750 | 35.1563 | 35.1563 | 382.14 KB |        1.00 |
| JsonSrcGen_Shipped                        | Large_1000Items | True    |   975.5 μs |  37.12 μs |  55.56 μs |  0.65 |    0.04 | 42.9688 | 31.2500 | 31.2500 | 379.39 KB |        0.99 |
| Hand_Read_Hand_Write                      | Large_1000Items | True    | 1,613.0 μs | 192.40 μs | 282.02 μs |  1.08 |    0.19 | 60.5469 | 50.7813 | 48.8281 | 491.23 KB |        1.29 |
| Hand_Read_Shipped_Write                   | Large_1000Items | True    |   948.5 μs |  44.39 μs |  65.07 μs |  0.63 |    0.05 | 42.9688 | 31.2500 | 31.2500 | 379.28 KB |        0.99 |
| Shipped_Read_Hand_Write                   | Large_1000Items | True    | 1,458.7 μs | 143.73 μs | 201.50 μs |  0.98 |    0.14 | 58.5938 | 46.8750 | 46.8750 | 491.08 KB |        1.28 |
| Shipped_Read_PipeWrite_WithContentLength  | Large_1000Items | True    | 1,342.2 μs | 156.60 μs | 229.54 μs |  0.90 |    0.15 | 50.7813 | 41.0156 | 39.0625 | 378.03 KB |        0.99 |
| Shipped_Read_PipeWrite_NoContentLength    | Large_1000Items | True    |   999.6 μs |  45.67 μs |  68.36 μs |  0.67 |    0.05 | 42.9688 | 31.2500 | 31.2500 |  379.4 KB |        0.99 |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items | True    |   978.4 μs |  36.33 μs |  54.37 μs |  0.65 |    0.04 | 58.5938 | 46.8750 | 46.8750 | 492.12 KB |        1.29 |
