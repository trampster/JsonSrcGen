```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method               | Pos   | Mean        | Error     | StdDev    | Ratio | RatioSD |
|--------------------- |------ |------------:|----------:|----------:|------:|--------:|
| **Dictionary**           | **First** |   **8.7181 ns** | **1.0015 ns** | **1.4990 ns** | **27.42** |    **7.55** |
| FrozenDictionary     | First |   6.1436 ns | 0.1300 ns | 0.1946 ns | 19.33 |    4.19 |
| ConcurrentDictionary | First |   4.2008 ns | 0.0281 ns | 0.0403 ns | 13.21 |    2.84 |
| PerTypeFormatterScan | First |   0.9243 ns | 0.0694 ns | 0.1018 ns |  2.91 |    0.70 |
| IfChain              | First |   0.3353 ns | 0.0564 ns | 0.0844 ns |  1.05 |    0.35 |
|                      |       |             |           |           |       |         |
| **Dictionary**           | **Last**  |   **6.5770 ns** | **0.5340 ns** | **0.7992 ns** |  **0.58** |    **0.08** |
| FrozenDictionary     | Last  |   6.2401 ns | 0.0637 ns | 0.0934 ns |  0.55 |    0.04 |
| ConcurrentDictionary | Last  |   3.9053 ns | 0.0940 ns | 0.1318 ns |  0.35 |    0.03 |
| PerTypeFormatterScan | Last  | 189.7547 ns | 2.7043 ns | 3.8784 ns | 16.83 |    1.25 |
| IfChain              | Last  |  11.3178 ns | 0.4099 ns | 0.6136 ns |  1.00 |    0.09 |
|                      |       |             |           |           |       |         |
| **Dictionary**           | **Miss**  |   **5.4406 ns** | **0.0355 ns** | **0.0486 ns** |  **0.40** |    **0.08** |
| FrozenDictionary     | Miss  |   4.7308 ns | 0.4607 ns | 0.6607 ns |  0.35 |    0.08 |
| ConcurrentDictionary | Miss  |   2.5677 ns | 0.0349 ns | 0.0490 ns |  0.19 |    0.04 |
| PerTypeFormatterScan | Miss  | 183.9661 ns | 1.1369 ns | 1.6664 ns | 13.55 |    2.59 |
| IfChain              | Miss  |  14.1715 ns | 2.2984 ns | 3.2963 ns |  1.04 |    0.31 |
