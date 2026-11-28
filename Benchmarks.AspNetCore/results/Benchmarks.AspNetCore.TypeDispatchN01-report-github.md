```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method               | Pos   | Mean       | Error      | StdDev    | Median     | Ratio | RatioSD |
|--------------------- |------ |-----------:|-----------:|----------:|-----------:|------:|--------:|
| Dictionary           | First | 12.1594 ns | 18.8708 ns | 1.0344 ns | 12.6969 ns | 43.64 |   24.57 |
| FrozenDictionary     | First |  3.6879 ns |  3.5704 ns | 0.1957 ns |  3.7774 ns | 13.24 |    7.40 |
| ConcurrentDictionary | First |  5.0757 ns |  3.6525 ns | 0.2002 ns |  5.0228 ns | 18.22 |   10.17 |
| PerTypeFormatterScan | First |  1.0809 ns |  3.2829 ns | 0.1799 ns |  1.1759 ns |  3.88 |    2.25 |
| IfChain              | First |  0.3488 ns |  2.9845 ns | 0.1636 ns |  0.4413 ns |  1.25 |    0.90 |
|                      |       |            |            |           |            |       |         |
| Dictionary           | Last  | 12.2969 ns | 14.9038 ns | 0.8169 ns | 12.1817 ns | 38.79 |   35.62 |
| FrozenDictionary     | Last  |  3.1275 ns | 27.4008 ns | 1.5019 ns |  2.4495 ns |  9.87 |   10.53 |
| ConcurrentDictionary | Last  |  7.6793 ns | 20.2840 ns | 1.1118 ns |  7.1987 ns | 24.22 |   22.53 |
| PerTypeFormatterScan | Last  |  1.3821 ns |  5.6503 ns | 0.3097 ns |  1.2611 ns |  4.36 |    4.14 |
| IfChain              | Last  |  0.5992 ns |  7.5051 ns | 0.4114 ns |  0.7130 ns |  1.89 |    2.28 |
|                      |       |            |            |           |            |       |         |
| Dictionary           | Miss  |  8.3772 ns | 20.7450 ns | 1.1371 ns |  8.6828 ns | 37.08 |   26.37 |
| FrozenDictionary     | Miss  |  3.7128 ns |  6.4700 ns | 0.3546 ns |  3.6238 ns | 16.43 |   11.57 |
| ConcurrentDictionary | Miss  |  3.7214 ns |  2.4343 ns | 0.1334 ns |  3.6681 ns | 16.47 |   11.50 |
| PerTypeFormatterScan | Miss  |  1.4569 ns |  4.7236 ns | 0.2589 ns |  1.4089 ns |  6.45 |    4.65 |
| IfChain              | Miss  |  0.7408 ns | 18.2993 ns | 1.0030 ns |  0.1907 ns |  3.28 |    5.14 |

**Contention:** an unrelated BenchmarkDotNet session in `C:\repos\.local\cb-paper` was running on the same machine. Treat timing and ratios as directional; see the [benchmark README](../README.md#environment).
