```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method            | Size       | Text     | Mean         | Error        | StdDev        | Allocated |
|------------------ |----------- |--------- |-------------:|-------------:|--------------:|----------:|
| **ToJsonUtf8_Steady** | **Small_1**    | **Ascii**    |     **279.3 ns** |     **45.26 ns** |      **64.91 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Small_1**    | **Cyrillic** |     **364.7 ns** |     **26.98 ns** |      **37.82 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Ascii**    | **370,116.6 ns** | **47,758.68 ns** |  **71,482.95 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Cyrillic** | **574,789.7 ns** | **67,390.30 ns** | **100,866.64 ns** |         **-** |
