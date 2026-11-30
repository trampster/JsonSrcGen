```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method | Size       | Extra        | Mean          | Error        | StdDev       | Median        | Gen0   | Gen1   | Allocated |
|------- |----------- |------------- |--------------:|-------------:|-------------:|--------------:|-------:|-------:|----------:|
| **String** | **Small_1**    | **None_Control** |      **82.84 ns** |     **5.250 ns** |     **7.858 ns** |      **80.15 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **NestedObject** |     **119.37 ns** |     **5.855 ns** |     **8.764 ns** |     **115.64 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Large_1000** | **None_Control** | **102,420.15 ns** | **4,774.145 ns** | **7,145.716 ns** |  **98,065.83 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **NestedObject** | **134,371.44 ns** | **3,118.138 ns** | **4,570.527 ns** | **132,946.85 ns** | **8.9111** | **2.1973** |  **112520 B** |
