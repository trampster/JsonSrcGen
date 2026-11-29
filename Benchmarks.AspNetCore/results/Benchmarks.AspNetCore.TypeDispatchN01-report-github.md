```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method               | Pos   | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD |
|--------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|
| **Dictionary**           | **First** | **7.7430 ns** | **0.7903 ns** | **1.1335 ns** | **7.0008 ns** |     **?** |       **?** |
| FrozenDictionary     | First | 3.0738 ns | 0.1040 ns | 0.1491 ns | 3.0621 ns |     ? |       ? |
| ConcurrentDictionary | First | 5.2152 ns | 0.9419 ns | 1.3807 ns | 4.7861 ns |     ? |       ? |
| PerTypeFormatterScan | First | 1.1548 ns | 0.3145 ns | 0.4511 ns | 1.1421 ns |     ? |       ? |
| IfChain              | First | 0.1423 ns | 0.1019 ns | 0.1461 ns | 0.1138 ns |     ? |       ? |
|                      |       |           |           |           |           |       |         |
| **Dictionary**           | **Last**  | **6.5085 ns** | **0.1536 ns** | **0.2204 ns** | **6.5776 ns** | **32.41** |   **37.65** |
| FrozenDictionary     | Last  | 2.8815 ns | 0.0671 ns | 0.0962 ns | 2.8839 ns | 14.35 |   16.67 |
| ConcurrentDictionary | Last  | 4.7673 ns | 0.9892 ns | 1.4186 ns | 4.4676 ns | 23.74 |   29.53 |
| PerTypeFormatterScan | Last  | 1.2393 ns | 0.6343 ns | 0.9298 ns | 1.4162 ns |  6.17 |    9.99 |
| IfChain              | Last  | 0.3509 ns | 0.1325 ns | 0.1857 ns | 0.3691 ns |  1.75 |    2.46 |
|                      |       |           |           |           |           |       |         |
| **Dictionary**           | **Miss**  | **5.2776 ns** | **2.3997 ns** | **3.5175 ns** | **3.3375 ns** |     **?** |       **?** |
| FrozenDictionary     | Miss  | 1.0480 ns | 0.1758 ns | 0.2521 ns | 1.0041 ns |     ? |       ? |
| ConcurrentDictionary | Miss  | 3.1155 ns | 0.2232 ns | 0.3340 ns | 3.1147 ns |     ? |       ? |
| PerTypeFormatterScan | Miss  | 0.6244 ns | 0.3073 ns | 0.4407 ns | 0.4954 ns |     ? |       ? |
| IfChain              | Miss  | 0.3453 ns | 0.2366 ns | 0.3393 ns | 0.2129 ns |     ? |       ? |
