```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method               | Pos   | Mean       | Error      | StdDev    | Ratio | RatioSD |
|--------------------- |------ |-----------:|-----------:|----------:|------:|--------:|
| Dictionary           | First |  8.9362 ns | 12.0530 ns | 0.6607 ns | 15.05 |    8.24 |
| FrozenDictionary     | First | 11.2696 ns | 49.8527 ns | 2.7326 ns | 18.98 |   11.23 |
| ConcurrentDictionary | First |  6.4196 ns | 28.8730 ns | 1.5826 ns | 10.81 |    6.42 |
| PerTypeFormatterScan | First |  0.9080 ns |  3.4392 ns | 0.1885 ns |  1.53 |    0.89 |
| IfChain              | First |  0.7646 ns |  7.8839 ns | 0.4321 ns |  1.29 |    0.99 |
|                      |       |            |            |           |       |         |
| Dictionary           | Last  |  7.7190 ns | 10.4522 ns | 0.5729 ns |  1.97 |    0.16 |
| FrozenDictionary     | Last  |  9.1864 ns | 31.5561 ns | 1.7297 ns |  2.34 |    0.40 |
| ConcurrentDictionary | Last  |  4.3471 ns |  0.4510 ns | 0.0247 ns |  1.11 |    0.06 |
| PerTypeFormatterScan | Last  | 50.1456 ns |  3.4437 ns | 0.1888 ns | 12.77 |    0.63 |
| IfChain              | Last  |  3.9344 ns |  4.2455 ns | 0.2327 ns |  1.00 |    0.07 |
|                      |       |            |            |           |       |         |
| Dictionary           | Miss  |  7.1770 ns |  0.7954 ns | 0.0436 ns |  1.96 |    0.03 |
| FrozenDictionary     | Miss  |  6.8245 ns |  4.8581 ns | 0.2663 ns |  1.86 |    0.07 |
| ConcurrentDictionary | Miss  |  3.9318 ns |  4.1767 ns | 0.2289 ns |  1.07 |    0.06 |
| PerTypeFormatterScan | Miss  | 56.8794 ns | 13.7010 ns | 0.7510 ns | 15.51 |    0.32 |
| IfChain              | Miss  |  3.6678 ns |  1.3316 ns | 0.0730 ns |  1.00 |    0.02 |

**Contention:** an unrelated BenchmarkDotNet session in `C:\repos\.local\cb-paper` was running on the same machine. Treat timing and ratios as directional; see the [benchmark README](../README.md#environment).
