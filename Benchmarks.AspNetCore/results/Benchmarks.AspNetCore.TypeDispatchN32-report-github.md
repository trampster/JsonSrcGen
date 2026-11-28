```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method               | Pos   | Mean        | Error      | StdDev    | Ratio | RatioSD |
|--------------------- |------ |------------:|-----------:|----------:|------:|--------:|
| Dictionary           | First |   8.8747 ns |  1.7821 ns | 0.0977 ns | 55.50 |   20.26 |
| FrozenDictionary     | First |   8.0621 ns |  3.4904 ns | 0.1913 ns | 50.42 |   18.43 |
| ConcurrentDictionary | First |   6.0502 ns | 10.6115 ns | 0.5817 ns | 37.84 |   14.20 |
| PerTypeFormatterScan | First |   1.0485 ns |  0.4033 ns | 0.0221 ns |  6.56 |    2.40 |
| IfChain              | First |   0.1808 ns |  1.4004 ns | 0.0768 ns |  1.13 |    0.60 |
|                      |       |             |            |           |       |         |
| Dictionary           | Last  |   7.3073 ns |  0.6298 ns | 0.0345 ns |  0.76 |    0.03 |
| FrozenDictionary     | Last  |   9.9735 ns | 14.5536 ns | 0.7977 ns |  1.04 |    0.08 |
| ConcurrentDictionary | Last  |   4.9092 ns |  4.7108 ns | 0.2582 ns |  0.51 |    0.03 |
| PerTypeFormatterScan | Last  | 118.9474 ns | 18.0104 ns | 0.9872 ns | 12.38 |    0.43 |
| IfChain              | Last  |   9.6180 ns |  6.8098 ns | 0.3733 ns |  1.00 |    0.05 |
|                      |       |             |            |           |       |         |
| Dictionary           | Miss  |   9.0897 ns | 13.4839 ns | 0.7391 ns |  1.24 |    0.09 |
| FrozenDictionary     | Miss  |   6.2545 ns |  3.5051 ns | 0.1921 ns |  0.85 |    0.02 |
| ConcurrentDictionary | Miss  |   3.2440 ns |  0.6433 ns | 0.0353 ns |  0.44 |    0.01 |
| PerTypeFormatterScan | Miss  | 115.5192 ns | 27.9523 ns | 1.5322 ns | 15.70 |    0.22 |
| IfChain              | Miss  |   7.3605 ns |  1.2436 ns | 0.0682 ns |  1.00 |    0.01 |

**Contention:** an unrelated BenchmarkDotNet session in `C:\repos\.local\cb-paper` was running on the same machine. Treat timing and ratios as directional; see the [benchmark README](../README.md#environment).
