```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2
WarmupCount=10

```
| Method                           | Payload         | ContentLength | Mean       | Error      | StdDev     | Median      | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|--------------------------------- |---------------- |-------------- |-----------:|-----------:|-----------:|------------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Shipped_JsonSrcGenInputFormatter** | **Small_1Item**     | **False**         |   **1.225 μs** |  **0.2013 μs** |  **0.3014 μs** |   **1.4231 μs** |  **1.08** |    **0.41** |  **0.0610** |      **-** |     **776 B** |        **1.00** |
|                                  |                 |               |            |            |            |             |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter** | **Small_1Item**     | **True**          |   **1.176 μs** |  **0.2256 μs** |  **0.3306 μs** |   **0.9998 μs** |  **1.08** |    **0.42** |  **0.0610** |      **-** |     **776 B** |        **1.00** |
|                                  |                 |               |            |            |            |             |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter** | **Large_1000Items** | **False**         | **289.635 μs** | **42.6126 μs** | **63.7805 μs** | **284.2548 μs** |  **1.05** |    **0.32** | **11.4746** | **4.1504** |  **145248 B** |        **1.00** |
|                                  |                 |               |            |            |            |             |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter** | **Large_1000Items** | **True**          | **344.578 μs** | **41.3138 μs** | **61.8366 μs** | **361.3244 μs** |  **1.04** |    **0.28** | **11.2305** | **3.9063** |  **145248 B** |        **1.00** |
