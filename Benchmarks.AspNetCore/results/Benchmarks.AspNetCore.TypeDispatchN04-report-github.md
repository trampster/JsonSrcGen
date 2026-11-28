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
| Dictionary           | First |  8.7398 ns | 21.5931 ns | 1.1836 ns |     ? |       ? |
| FrozenDictionary     | First |  4.0651 ns | 16.6592 ns | 0.9131 ns |     ? |       ? |
| ConcurrentDictionary | First |  5.4026 ns |  1.3023 ns | 0.0714 ns |     ? |       ? |
| PerTypeFormatterScan | First |  1.1464 ns |  1.8410 ns | 0.1009 ns |     ? |       ? |
| IfChain              | First |  0.0928 ns |  1.8236 ns | 0.1000 ns |     ? |       ? |
|                      |       |            |            |           |       |         |
| Dictionary           | Last  |  8.5925 ns | 12.8131 ns | 0.7023 ns |  9.39 |    0.90 |
| FrozenDictionary     | Last  |  7.3010 ns |  2.3840 ns | 0.1307 ns |  7.98 |    0.53 |
| ConcurrentDictionary | Last  |  6.4699 ns |  3.1632 ns | 0.1734 ns |  7.07 |    0.48 |
| PerTypeFormatterScan | Last  | 14.5756 ns |  6.4757 ns | 0.3550 ns | 15.93 |    1.08 |
| IfChain              | Last  |  0.9186 ns |  1.2983 ns | 0.0712 ns |  1.00 |    0.09 |
|                      |       |            |            |           |       |         |
| Dictionary           | Miss  |  7.9084 ns |  2.4902 ns | 0.1365 ns |  8.38 |    0.82 |
| FrozenDictionary     | Miss  |  7.8054 ns |  0.3821 ns | 0.0209 ns |  8.27 |    0.80 |
| ConcurrentDictionary | Miss  |  5.2243 ns | 17.8244 ns | 0.9770 ns |  5.53 |    1.05 |
| PerTypeFormatterScan | Miss  | 14.5016 ns |  6.0301 ns | 0.3305 ns | 15.36 |    1.52 |
| IfChain              | Miss  |  0.9520 ns |  1.8931 ns | 0.1038 ns |  1.01 |    0.14 |

**Contention:** an unrelated BenchmarkDotNet session in `C:\repos\.local\cb-paper` was running on the same machine. Treat timing and ratios as directional; see the [benchmark README](../README.md#environment).
