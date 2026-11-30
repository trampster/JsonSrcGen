```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method               | Pos   | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD |
|--------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|
| **Dictionary**           | **First** |   **6.8672 ns** | **0.0437 ns** | **0.0598 ns** |   **6.8870 ns** | **27.36** |    **5.78** |
| FrozenDictionary     | First |   6.3430 ns | 0.1924 ns | 0.2880 ns |   6.2204 ns | 25.27 |    5.45 |
| ConcurrentDictionary | First |   5.2045 ns | 0.9341 ns | 1.3691 ns |   4.5494 ns | 20.74 |    7.01 |
| PerTypeFormatterScan | First |   1.1736 ns | 0.3242 ns | 0.4649 ns |   1.1250 ns |  4.68 |    2.11 |
| IfChain              | First |   0.2649 ns | 0.0475 ns | 0.0696 ns |   0.2482 ns |  1.06 |    0.36 |
|                      |       |             |           |           |             |       |         |
| **Dictionary**           | **Last**  |   **5.9153 ns** | **0.0628 ns** | **0.0901 ns** |   **5.9154 ns** |  **0.71** |    **0.12** |
| FrozenDictionary     | Last  |   7.3243 ns | 0.9689 ns | 1.3582 ns |   6.5561 ns |  0.88 |    0.22 |
| ConcurrentDictionary | Last  |   5.2708 ns | 1.0452 ns | 1.5320 ns |   4.5700 ns |  0.63 |    0.21 |
| PerTypeFormatterScan | Last  | 106.1816 ns | 6.5147 ns | 9.7509 ns | 106.1825 ns | 12.75 |    2.41 |
| IfChain              | Last  |   8.5365 ns | 0.8605 ns | 1.2880 ns |   8.8721 ns |  1.02 |    0.23 |
|                      |       |             |           |           |             |       |         |
| **Dictionary**           | **Miss**  |   **7.5650 ns** | **1.4519 ns** | **2.1282 ns** |   **7.4510 ns** |  **0.97** |    **0.31** |
| FrozenDictionary     | Miss  |   6.6440 ns | 0.9630 ns | 1.4413 ns |   6.2810 ns |  0.85 |    0.23 |
| ConcurrentDictionary | Miss  |   3.2448 ns | 0.8724 ns | 1.2512 ns |   3.0881 ns |  0.41 |    0.17 |
| PerTypeFormatterScan | Miss  |  95.0553 ns | 4.4859 ns | 6.4335 ns |  93.1519 ns | 12.15 |    2.12 |
| IfChain              | Miss  |   8.0537 ns | 1.0972 ns | 1.5019 ns |   7.8307 ns |  1.03 |    0.25 |
