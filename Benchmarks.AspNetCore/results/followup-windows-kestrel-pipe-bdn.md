```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2
WarmupCount=10

```
| Method                                   | Payload         | Chunked | Mean       | Error     | StdDev      | Gen0    | Gen1    | Gen2    | Allocated |
|----------------------------------------- |---------------- |-------- |-----------:|----------:|------------:|--------:|--------:|--------:|----------:|
| **Shipped_Read_PipeWrite_WithContentLength** | **Small_1Item**     | **False**   |   **114.1 μs** |   **6.11 μs** |     **8.76 μs** |  **0.4883** |       **-** |       **-** |   **6.98 KB** |
| Shipped_Read_PipeWrite_NoContentLength   | Small_1Item     | False   |   146.1 μs |  20.10 μs |    28.83 μs |  0.4883 |       - |       - |   6.93 KB |
| **Shipped_Read_PipeWrite_WithContentLength** | **Small_1Item**     | **True**    |   **176.4 μs** |  **32.13 μs** |    **47.10 μs** |  **0.4883** |       **-** |       **-** |   **8.15 KB** |
| Shipped_Read_PipeWrite_NoContentLength   | Small_1Item     | True    |   214.3 μs |  75.27 μs |   105.51 μs |  0.4883 |       - |       - |   8.06 KB |
| **Shipped_Read_PipeWrite_WithContentLength** | **Large_1000Items** | **False**   | **2,346.9 μs** | **381.14 μs** |   **570.47 μs** | **46.8750** | **35.1563** | **35.1563** | **376.12 KB** |
| Shipped_Read_PipeWrite_NoContentLength   | Large_1000Items | False   | 1,984.3 μs | 110.43 μs |   161.87 μs | 39.0625 | 31.2500 | 31.2500 | 375.93 KB |
| **Shipped_Read_PipeWrite_WithContentLength** | **Large_1000Items** | **True**    | **3,056.7 μs** | **798.97 μs** | **1,195.86 μs** | **42.9688** | **35.1563** | **31.2500** | **378.59 KB** |
| Shipped_Read_PipeWrite_NoContentLength   | Large_1000Items | True    | 1,194.9 μs |  73.84 μs |   108.23 μs | 42.9688 | 31.2500 | 31.2500 | 378.55 KB |
