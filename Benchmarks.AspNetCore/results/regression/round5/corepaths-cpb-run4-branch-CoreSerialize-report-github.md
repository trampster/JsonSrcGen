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
| **ToJsonUtf8_Steady** | **Small_1**    | **Ascii**    |     **223.0 ns** |     **15.27 ns** |     **22.39 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Small_1**    | **Cyrillic** |     **338.8 ns** |     **17.74 ns** |     **24.87 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Ascii**    | **309,300.7 ns** | **22,790.19 ns** | **33,405.56 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Cyrillic** | **468,880.4 ns** | **54,827.97 ns** | **82,063.94 ns** |         **-** |
