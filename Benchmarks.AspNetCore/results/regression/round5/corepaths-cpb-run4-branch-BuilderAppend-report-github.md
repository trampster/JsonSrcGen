```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method            | Size       | Text     | Mean         | Error        | StdDev       | Allocated |
|------------------ |----------- |--------- |-------------:|-------------:|-------------:|----------:|
| **Warm_AppendString** | **Small_1**    | **Ascii**    |     **13.66 ns** |     **0.889 ns** |     **1.275 ns** |         **-** |
| **Warm_AppendString** | **Small_1**    | **Cyrillic** |     **52.94 ns** |     **6.671 ns** |     **9.986 ns** |         **-** |
| **Warm_AppendString** | **Large_1000** | **Ascii**    | **13,883.91 ns** | **1,267.554 ns** | **1,897.215 ns** |         **-** |
| **Warm_AppendString** | **Large_1000** | **Cyrillic** | **53,411.55 ns** | **4,599.766 ns** | **6,742.278 ns** |         **-** |
