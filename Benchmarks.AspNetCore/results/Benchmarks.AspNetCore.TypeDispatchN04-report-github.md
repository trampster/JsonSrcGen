```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method               | Pos   | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD |
|--------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|
| **Dictionary**           | **First** |  **6.4690 ns** | **0.8348 ns** | **1.1703 ns** |  **6.8975 ns** |     **?** |       **?** |
| FrozenDictionary     | First |  3.6241 ns | 0.7544 ns | 1.1292 ns |  3.5343 ns |     ? |       ? |
| ConcurrentDictionary | First |  5.1340 ns | 1.1874 ns | 1.7772 ns |  4.3181 ns |     ? |       ? |
| PerTypeFormatterScan | First |  0.9899 ns | 0.0948 ns | 0.1420 ns |  1.0017 ns |     ? |       ? |
| IfChain              | First |  0.0287 ns | 0.0332 ns | 0.0466 ns |  0.0000 ns |     ? |       ? |
|                      |       |            |           |           |            |       |         |
| **Dictionary**           | **Last**  |  **7.6816 ns** | **1.1099 ns** | **1.6612 ns** |  **7.2834 ns** | **25.47** |   **40.69** |
| FrozenDictionary     | Last  |  5.9975 ns | 0.5151 ns | 0.7387 ns |  5.7063 ns | 19.89 |   31.12 |
| ConcurrentDictionary | Last  |  4.7479 ns | 0.3851 ns | 0.5399 ns |  4.7916 ns | 15.74 |   24.60 |
| PerTypeFormatterScan | Last  | 13.3372 ns | 1.2768 ns | 1.8716 ns | 13.1166 ns | 44.22 |   69.41 |
| IfChain              | Last  |  0.5079 ns | 0.1467 ns | 0.2150 ns |  0.5360 ns |  1.68 |    2.91 |
|                      |       |            |           |           |            |       |         |
| **Dictionary**           | **Miss**  |  **6.3191 ns** | **1.2023 ns** | **1.7243 ns** |  **5.5062 ns** |  **7.60** |    **3.59** |
| FrozenDictionary     | Miss  |  5.9883 ns | 0.3900 ns | 0.5838 ns |  5.8909 ns |  7.20 |    2.81 |
| ConcurrentDictionary | Miss  |  3.9429 ns | 0.8385 ns | 1.2550 ns |  3.4551 ns |  4.74 |    2.39 |
| PerTypeFormatterScan | Miss  | 12.1167 ns | 1.7642 ns | 2.4732 ns | 12.2828 ns | 14.57 |    6.31 |
| IfChain              | Miss  |  1.0256 ns | 0.3970 ns | 0.5693 ns |  0.7782 ns |  1.23 |    0.86 |
