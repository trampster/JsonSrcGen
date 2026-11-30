```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method | Size       | Extra        | Mean          | Error        | StdDev       | Gen0   | Gen1   | Allocated |
|------- |----------- |------------- |--------------:|-------------:|-------------:|-------:|-------:|----------:|
| **String** | **Small_1**    | **None_Control** |      **77.21 ns** |     **2.206 ns** |     **3.234 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **NestedObject** |     **120.74 ns** |     **0.978 ns** |     **1.464 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Large_1000** | **None_Control** |  **95,690.10 ns** | **2,102.773 ns** | **3,147.332 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **NestedObject** | **142,915.20 ns** | **3,747.943 ns** | **5,609.744 ns** | **8.9111** | **2.1973** |  **112520 B** |
