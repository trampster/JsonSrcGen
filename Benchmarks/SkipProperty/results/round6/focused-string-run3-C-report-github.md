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
| **String** | **Small_1**    | **None_Control** |      **78.94 ns** |     **1.829 ns** |     **2.738 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **NestedObject** |     **120.90 ns** |     **1.624 ns** |     **2.431 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Large_1000** | **None_Control** | **104,026.99 ns** | **1,748.416 ns** | **2,616.948 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **NestedObject** | **143,115.82 ns** | **2,286.045 ns** | **3,421.644 ns** | **8.9111** | **2.1973** |  **112520 B** |
