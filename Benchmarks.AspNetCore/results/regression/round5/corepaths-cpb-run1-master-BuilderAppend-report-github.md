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
| **Warm_AppendString** | **Small_1**    | **Ascii**    |     **18.12 ns** |   **4.064 ns** |   **5.697 ns** |         **-** |
| **Warm_AppendString** | **Small_1**    | **Cyrillic** |     **50.38 ns** |   **2.026 ns** |   **2.970 ns** |         **-** |
| **Warm_AppendString** | **Large_1000** | **Ascii**    | **12,772.18 ns** | **222.994 ns** | **326.862 ns** |         **-** |
| **Warm_AppendString** | **Large_1000** | **Cyrillic** | **48,656.79 ns** | **639.371 ns** | **937.183 ns** |         **-** |
