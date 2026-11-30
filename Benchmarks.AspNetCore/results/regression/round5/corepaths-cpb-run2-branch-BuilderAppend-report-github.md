```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method            | Size       | Text     | Mean         | Error      | StdDev     | Allocated |
|------------------ |----------- |--------- |-------------:|-----------:|-----------:|----------:|
| **Warm_AppendString** | **Small_1**    | **Ascii**    |     **12.98 ns** |   **0.205 ns** |   **0.288 ns** |         **-** |
| **Warm_AppendString** | **Small_1**    | **Cyrillic** |     **49.14 ns** |   **1.437 ns** |   **2.106 ns** |         **-** |
| **Warm_AppendString** | **Large_1000** | **Ascii**    | **12,550.87 ns** | **127.861 ns** | **183.374 ns** |         **-** |
| **Warm_AppendString** | **Large_1000** | **Cyrillic** | **48,627.86 ns** | **593.150 ns** | **887.799 ns** |         **-** |
