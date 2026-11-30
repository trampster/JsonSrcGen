```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method | Size       | Extra        | Mean          | Error        | StdDev        | Gen0   | Gen1   | Allocated |
|------- |----------- |------------- |--------------:|-------------:|--------------:|-------:|-------:|----------:|
| **String** | **Small_1**    | **None_Control** |      **90.90 ns** |     **1.883 ns** |      **2.700 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **NestedObject** |     **138.56 ns** |     **2.542 ns** |      **3.726 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Large_1000** | **None_Control** | **115,638.26 ns** | **7,969.754 ns** | **11,429.984 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **NestedObject** | **167,756.90 ns** | **8,295.880 ns** | **11,355.496 ns** | **8.9111** | **2.1973** |  **112520 B** |
