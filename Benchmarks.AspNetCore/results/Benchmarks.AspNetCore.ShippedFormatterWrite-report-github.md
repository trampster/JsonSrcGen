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
| **Shipped_JsonSrcGenOutputFormatter** | **Small_1Item**     |   **1.702 μs** |  **0.0770 μs** |  **0.1129 μs** |  **1.00** |    **0.09** |       **-** |       **-** |       **-** |         **-** |          **NA** |
| Hand_ToArray_BodyWriteAsync       | Small_1Item     |   1.600 μs |  0.0269 μs |  0.0394 μs |  0.94 |    0.06 |  0.0076 |       - |       - |     136 B |          NA |
| Hand_PipeWrite_NoContentLength    | Small_1Item     |   1.667 μs |  0.0629 μs |  0.0942 μs |  0.98 |    0.08 |       - |       - |       - |         - |          NA |
| STJ_OutputFormatter_Reflection    | Small_1Item     |   1.992 μs |  0.0283 μs |  0.0423 μs |  1.17 |    0.08 |  0.0076 |       - |       - |     136 B |          NA |
| STJ_OutputFormatter_SourceGen     | Small_1Item     |   1.934 μs |  0.0506 μs |  0.0757 μs |  1.14 |    0.08 |       - |       - |       - |         - |          NA |
|                                   |                 |            |            |            |       |         |         |         |         |           |             |
| **Shipped_JsonSrcGenOutputFormatter** | **Large_1000Items** | **240.016 μs** | **11.3159 μs** | **16.9371 μs** |  **1.00** |    **0.10** |       **-** |       **-** |       **-** |     **120 B** |        **1.00** |
| Hand_ToArray_BodyWriteAsync       | Large_1000Items | 325.413 μs | 13.5308 μs | 20.2522 μs |  1.36 |    0.13 | 35.6445 | 35.6445 | 35.6445 |  115759 B |      964.66 |
| Hand_PipeWrite_NoContentLength    | Large_1000Items | 249.801 μs | 10.8316 μs | 16.2122 μs |  1.05 |    0.10 |       - |       - |       - |     120 B |        1.00 |
| STJ_OutputFormatter_Reflection    | Large_1000Items | 314.910 μs | 12.3991 μs | 16.9721 μs |  1.32 |    0.12 |       - |       - |       - |     455 B |        3.79 |
| STJ_OutputFormatter_SourceGen     | Large_1000Items | 330.072 μs |  9.8096 μs | 14.0686 μs |  1.38 |    0.11 |       - |       - |       - |     508 B |        4.23 |
