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
| Dictionary           | First |   9.6179 ns |  0.6691 ns | 0.0367 ns | 20.76 |    3.31 |
| FrozenDictionary     | First |   7.9129 ns |  1.0335 ns | 0.0567 ns | 17.08 |    2.73 |
| ConcurrentDictionary | First |   6.5358 ns | 19.9480 ns | 1.0934 ns | 14.11 |    3.06 |
| PerTypeFormatterScan | First |   1.1635 ns |  0.5992 ns | 0.0328 ns |  2.51 |    0.41 |
| IfChain              | First |   0.4734 ns |  1.5064 ns | 0.0826 ns |  1.02 |    0.23 |
|                      |       |             |            |           |       |         |
| Dictionary           | Last  |   8.7738 ns |  1.3975 ns | 0.0766 ns |  0.67 |    0.02 |
| FrozenDictionary     | Last  |   7.2217 ns |  1.6634 ns | 0.0912 ns |  0.55 |    0.02 |
| ConcurrentDictionary | Last  |   4.4802 ns |  1.1665 ns | 0.0639 ns |  0.34 |    0.01 |
| PerTypeFormatterScan | Last  | 209.7929 ns | 44.1382 ns | 2.4194 ns | 15.98 |    0.59 |
| IfChain              | Last  |  13.1427 ns |  9.5873 ns | 0.5255 ns |  1.00 |    0.05 |
|                      |       |             |            |           |       |         |
| Dictionary           | Miss  |   6.1477 ns |  0.6667 ns | 0.0365 ns |  0.47 |    0.00 |
| FrozenDictionary     | Miss  |   5.5976 ns |  2.5156 ns | 0.1379 ns |  0.43 |    0.01 |
| ConcurrentDictionary | Miss  |   3.0947 ns |  3.3607 ns | 0.1842 ns |  0.24 |    0.01 |
| PerTypeFormatterScan | Miss  | 210.2118 ns | 46.4172 ns | 2.5443 ns | 16.11 |    0.19 |
| IfChain              | Miss  |  13.0469 ns |  1.4589 ns | 0.0800 ns |  1.00 |    0.01 |

**Contention:** an unrelated BenchmarkDotNet session in `C:\repos\.local\cb-paper` was running on the same machine. Treat timing and ratios as directional; see the [benchmark README](../README.md#environment).
