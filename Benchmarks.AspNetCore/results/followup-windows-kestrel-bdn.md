```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2
WarmupCount=10

```
| Method             | Payload         | Chunked | Mean       | Error     | StdDev    | Gen0    | Gen1    | Gen2    | Allocated |
|------------------- |---------------- |-------- |-----------:|----------:|----------:|--------:|--------:|--------:|----------:|
| **JsonSrcGen_Shipped** | **Small_1Item**     | **False**   |   **301.5 μs** |  **28.86 μs** |  **42.30 μs** |  **0.4883** |       **-** |       **-** |   **6.95 KB** |
| **JsonSrcGen_Shipped** | **Small_1Item**     | **True**    |   **336.1 μs** |  **45.59 μs** |  **66.83 μs** |  **0.4883** |       **-** |       **-** |   **8.04 KB** |
| **JsonSrcGen_Shipped** | **Large_1000Items** | **False**   | **1,363.7 μs** | **264.82 μs** | **388.16 μs** | **46.8750** | **35.1563** | **35.1563** |  **376.1 KB** |
| **JsonSrcGen_Shipped** | **Large_1000Items** | **True**    | **1,023.1 μs** |  **49.62 μs** |  **74.26 μs** | **42.9688** | **31.2500** | **31.2500** | **379.18 KB** |
