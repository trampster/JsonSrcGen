```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method               | Pos   | Mean       | Error      | StdDev    | Ratio  | RatioSD |
|--------------------- |------ |-----------:|-----------:|----------:|-------:|--------:|
| Dictionary           | First |  8.8595 ns |  7.0857 ns | 0.3884 ns | 102.13 |   58.32 |
| FrozenDictionary     | First |  7.5310 ns |  8.2049 ns | 0.4497 ns |  86.81 |   49.69 |
| ConcurrentDictionary | First |  4.6202 ns |  1.3692 ns | 0.0750 ns |  53.26 |   30.34 |
| PerTypeFormatterScan | First |  1.1140 ns |  1.7221 ns | 0.0944 ns |  12.84 |    7.39 |
| IfChain              | First |  0.1174 ns |  1.3719 ns | 0.0752 ns |   1.35 |    1.15 |
|                      |       |            |            |           |        |         |
| Dictionary           | Last  |  8.1105 ns | 27.7656 ns | 1.5219 ns |   7.37 |    1.45 |
| FrozenDictionary     | Last  |  7.0785 ns |  2.9200 ns | 0.1601 ns |   6.43 |    0.71 |
| ConcurrentDictionary | Last  |  4.8248 ns |  5.2645 ns | 0.2886 ns |   4.38 |    0.53 |
| PerTypeFormatterScan | Last  | 24.3691 ns |  4.2037 ns | 0.2304 ns |  22.14 |    2.42 |
| IfChain              | Last  |  1.1116 ns |  2.3837 ns | 0.1307 ns |   1.01 |    0.15 |
|                      |       |            |            |           |        |         |
| Dictionary           | Miss  |  5.7575 ns | 13.0587 ns | 0.7158 ns |   2.32 |    0.81 |
| FrozenDictionary     | Miss  |  7.0290 ns | 11.7488 ns | 0.6440 ns |   2.83 |    0.97 |
| ConcurrentDictionary | Miss  |  2.9677 ns |  2.1268 ns | 0.1166 ns |   1.19 |    0.40 |
| PerTypeFormatterScan | Miss  | 24.2590 ns |  0.9100 ns | 0.0499 ns |   9.76 |    3.25 |
| IfChain              | Miss  |  2.7067 ns | 15.6643 ns | 0.8586 ns |   1.09 |    0.48 |

**Contention:** an unrelated BenchmarkDotNet session in `C:\repos\.local\cb-paper` was running on the same machine. Treat timing and ratios as directional; see the [benchmark README](../README.md#environment).
