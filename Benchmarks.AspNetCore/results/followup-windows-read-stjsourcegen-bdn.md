```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2
WarmupCount=10

```
| Method                       | Payload         | ContentLength | Mean       | Error       | StdDev      | Median     | Gen0    | Gen1   | Allocated |
|----------------------------- |---------------- |-------------- |-----------:|------------:|------------:|-----------:|--------:|-------:|----------:|
| **STJ_InputFormatter_SourceGen** | **Small_1Item**     | **False**         |   **1.620 μs** |   **0.0502 μs** |   **0.0720 μs** |   **1.591 μs** |  **0.0839** |      **-** |   **1.05 KB** |
| **STJ_InputFormatter_SourceGen** | **Small_1Item**     | **True**          |   **1.644 μs** |   **0.0238 μs** |   **0.0342 μs** |   **1.653 μs** |  **0.0839** |      **-** |   **1.05 KB** |
| **STJ_InputFormatter_SourceGen** | **Large_1000Items** | **False**         | **682.063 μs** | **149.2755 μs** | **223.4285 μs** | **556.266 μs** | **11.2305** | **4.8828** |  **143.3 KB** |
| **STJ_InputFormatter_SourceGen** | **Large_1000Items** | **True**          | **918.775 μs** |  **88.8430 μs** | **132.9761 μs** | **949.284 μs** |  **9.7656** | **3.9063** |  **143.3 KB** |
