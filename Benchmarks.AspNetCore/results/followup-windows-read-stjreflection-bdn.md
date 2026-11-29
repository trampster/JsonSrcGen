```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2
WarmupCount=10

```
| Method                        | Payload         | ContentLength | Mean       | Error      | StdDev     | Gen0    | Gen1   | Allocated |
|------------------------------ |---------------- |-------------- |-----------:|-----------:|-----------:|--------:|-------:|----------:|
| **STJ_InputFormatter_Reflection** | **Small_1Item**     | **False**         |   **3.006 μs** |  **0.4807 μs** |  **0.7195 μs** |  **0.0839** |      **-** |   **1.05 KB** |
| **STJ_InputFormatter_Reflection** | **Small_1Item**     | **True**          |   **1.822 μs** |  **0.0823 μs** |  **0.1180 μs** |  **0.0839** |      **-** |   **1.05 KB** |
| **STJ_InputFormatter_Reflection** | **Large_1000Items** | **False**         | **583.699 μs** | **10.0898 μs** | **13.8110 μs** | **11.2305** | **4.8828** |  **143.3 KB** |
| **STJ_InputFormatter_Reflection** | **Large_1000Items** | **True**          | **578.210 μs** | **10.5675 μs** | **15.8170 μs** | **10.7422** | **4.8828** |  **143.3 KB** |
