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
| **Dictionary**           | **First** |  **7.6582 ns** | **0.0977 ns** | **0.1462 ns** |  **7.6060 ns** |     **?** |       **?** |
| FrozenDictionary     | First |  6.2623 ns | 0.0396 ns | 0.0593 ns |  6.2655 ns |     ? |       ? |
| ConcurrentDictionary | First |  4.1497 ns | 0.0266 ns | 0.0382 ns |  4.1433 ns |     ? |       ? |
| PerTypeFormatterScan | First |  0.9160 ns | 0.0523 ns | 0.0782 ns |  0.9266 ns |     ? |       ? |
| IfChain              | First |  0.0680 ns | 0.0406 ns | 0.0608 ns |  0.0386 ns |     ? |       ? |
|                      |       |            |           |           |            |       |         |
| **Dictionary**           | **Last**  |  **5.9010 ns** | **0.0213 ns** | **0.0298 ns** |  **5.8975 ns** |  **2.15** |    **0.10** |
| FrozenDictionary     | Last  |  6.2799 ns | 0.0465 ns | 0.0667 ns |  6.2612 ns |  2.28 |    0.11 |
| ConcurrentDictionary | Last  |  3.9262 ns | 0.1085 ns | 0.1591 ns |  3.9204 ns |  1.43 |    0.09 |
| PerTypeFormatterScan | Last  | 44.5431 ns | 1.0378 ns | 1.5533 ns | 43.9898 ns | 16.20 |    0.92 |
| IfChain              | Last  |  2.7560 ns | 0.0860 ns | 0.1260 ns |  2.7887 ns |  1.00 |    0.06 |
|                      |       |            |           |           |            |       |         |
| **Dictionary**           | **Miss**  |  **5.4849 ns** | **0.0628 ns** | **0.0920 ns** |  **5.4747 ns** |  **1.95** |    **0.07** |
| FrozenDictionary     | Miss  |  5.0222 ns | 0.0950 ns | 0.1392 ns |  4.9569 ns |  1.79 |    0.07 |
| ConcurrentDictionary | Miss  |  2.9222 ns | 0.0407 ns | 0.0596 ns |  2.9049 ns |  1.04 |    0.04 |
| PerTypeFormatterScan | Miss  | 43.8174 ns | 0.1624 ns | 0.2277 ns | 43.8247 ns | 15.57 |    0.48 |
| IfChain              | Miss  |  2.8161 ns | 0.0571 ns | 0.0855 ns |  2.8156 ns |  1.00 |    0.04 |
