```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                            | Payload         | Mean       | Error      | StdDev     | Ratio | RatioSD | Gen0    | Gen1    | Gen2    | Allocated | Alloc Ratio |
|---------------------------------- |---------------- |-----------:|-----------:|-----------:|------:|--------:|--------:|--------:|--------:|----------:|------------:|
| **Shipped_JsonSrcGenOutputFormatter** | **Small_1Item**     |   **1.640 μs** |  **0.0581 μs** |  **0.0852 μs** |  **1.00** |    **0.07** |       **-** |       **-** |       **-** |         **-** |          **NA** |
| Hand_ToArray_BodyWriteAsync       | Small_1Item     |   1.607 μs |  0.0318 μs |  0.0477 μs |  0.98 |    0.05 |  0.0095 |       - |       - |     136 B |          NA |
| Hand_PipeWrite_NoContentLength    | Small_1Item     |   1.642 μs |  0.0199 μs |  0.0285 μs |  1.00 |    0.05 |       - |       - |       - |         - |          NA |
| STJ_OutputFormatter_Reflection    | Small_1Item     |   2.022 μs |  0.0419 μs |  0.0627 μs |  1.24 |    0.07 |  0.0076 |       - |       - |     136 B |          NA |
| STJ_OutputFormatter_SourceGen     | Small_1Item     |   1.958 μs |  0.0451 μs |  0.0675 μs |  1.20 |    0.07 |       - |       - |       - |         - |          NA |
|                                   |                 |            |            |            |       |         |         |         |         |           |             |
| **Shipped_JsonSrcGenOutputFormatter** | **Large_1000Items** | **245.302 μs** | **12.2970 μs** | **18.4056 μs** |  **1.01** |    **0.11** |       **-** |       **-** |       **-** |     **160 B** |        **1.00** |
| Hand_ToArray_BodyWriteAsync       | Large_1000Items | 340.208 μs | 14.0947 μs | 20.6598 μs |  1.39 |    0.13 | 35.6445 | 35.6445 | 35.6445 |  115758 B |      723.49 |
| Hand_PipeWrite_NoContentLength    | Large_1000Items | 256.473 μs | 11.2767 μs | 16.8784 μs |  1.05 |    0.10 |       - |       - |       - |     123 B |        0.77 |
| STJ_OutputFormatter_Reflection    | Large_1000Items | 332.884 μs | 19.1771 μs | 28.1096 μs |  1.36 |    0.15 |       - |       - |       - |     490 B |        3.06 |
| STJ_OutputFormatter_SourceGen     | Large_1000Items | 337.752 μs |  7.0168 μs | 10.0633 μs |  1.38 |    0.11 |       - |       - |       - |     452 B |        2.83 |
