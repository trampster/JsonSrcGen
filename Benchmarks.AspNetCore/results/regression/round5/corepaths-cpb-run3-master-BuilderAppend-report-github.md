```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method            | Size       | Text     | Mean         | Error        | StdDev       | Median       | Allocated |
|------------------ |----------- |--------- |-------------:|-------------:|-------------:|-------------:|----------:|
| **Warm_AppendString** | **Small_1**    | **Ascii**    |     **14.35 ns** |     **0.917 ns** |     **1.344 ns** |     **13.61 ns** |         **-** |
| **Warm_AppendString** | **Small_1**    | **Cyrillic** |     **49.34 ns** |     **0.889 ns** |     **1.246 ns** |     **49.43 ns** |         **-** |
| **Warm_AppendString** | **Large_1000** | **Ascii**    | **12,677.69 ns** |   **160.936 ns** |   **225.610 ns** | **12,677.65 ns** |         **-** |
| **Warm_AppendString** | **Large_1000** | **Cyrillic** | **54,131.96 ns** | **2,603.267 ns** | **3,733.528 ns** | **53,088.03 ns** |         **-** |
