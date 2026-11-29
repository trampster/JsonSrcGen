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
| **ToJsonUtf8_Steady** | **Small_1**    | **Ascii**    |     **292.9 ns** |     **30.98 ns** |     **45.42 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Small_1**    | **Cyrillic** |     **566.6 ns** |     **45.71 ns** |     **68.41 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Ascii**    | **552,190.0 ns** |  **7,618.29 ns** | **11,166.79 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Cyrillic** | **741,226.8 ns** | **28,791.37 ns** | **43,093.57 ns** |         **-** |
