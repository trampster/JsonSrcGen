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
| **Dictionary**           | **First** |  **6.4444 ns** | **0.5819 ns** | **0.8345 ns** |  **6.3512 ns** |     **?** |       **?** |
| FrozenDictionary     | First |  8.0616 ns | 0.8532 ns | 1.2237 ns |  7.9461 ns |     ? |       ? |
| ConcurrentDictionary | First |  5.2161 ns | 0.6086 ns | 0.8531 ns |  4.9591 ns |     ? |       ? |
| PerTypeFormatterScan | First |  1.2606 ns | 0.1710 ns | 0.2341 ns |  1.2592 ns |     ? |       ? |
| IfChain              | First |  0.0130 ns | 0.0236 ns | 0.0338 ns |  0.0000 ns |     ? |       ? |
|                      |       |            |           |           |            |       |         |
| **Dictionary**           | **Last**  |  **5.9801 ns** | **0.0664 ns** | **0.0952 ns** |  **5.9545 ns** |  **4.86** |    **0.71** |
| FrozenDictionary     | Last  |  6.8876 ns | 0.6045 ns | 0.9048 ns |  6.5509 ns |  5.60 |    1.10 |
| ConcurrentDictionary | Last  |  3.9902 ns | 0.0444 ns | 0.0623 ns |  3.9800 ns |  3.25 |    0.48 |
| PerTypeFormatterScan | Last  | 21.3208 ns | 0.3402 ns | 0.4768 ns | 21.2649 ns | 17.34 |    2.56 |
| IfChain              | Last  |  1.2543 ns | 0.1204 ns | 0.1765 ns |  1.2305 ns |  1.02 |    0.21 |
|                      |       |            |           |           |            |       |         |
| **Dictionary**           | **Miss**  |  **4.5532 ns** | **0.0789 ns** | **0.1107 ns** |  **4.5520 ns** |  **3.73** |    **0.38** |
| FrozenDictionary     | Miss  |  4.9581 ns | 0.0303 ns | 0.0424 ns |  4.9480 ns |  4.06 |    0.40 |
| ConcurrentDictionary | Miss  |  2.6110 ns | 0.0558 ns | 0.0818 ns |  2.6129 ns |  2.14 |    0.22 |
| PerTypeFormatterScan | Miss  | 21.0745 ns | 0.0863 ns | 0.1265 ns | 21.0452 ns | 17.26 |    1.70 |
| IfChain              | Miss  |  1.2322 ns | 0.0770 ns | 0.1129 ns |  1.2606 ns |  1.01 |    0.13 |
