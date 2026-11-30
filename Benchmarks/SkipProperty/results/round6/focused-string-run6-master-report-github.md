```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method | Size       | Extra        | Mean         | Error       | StdDev      | Gen0   | Gen1   | Allocated |
|------- |----------- |------------- |-------------:|------------:|------------:|-------:|-------:|----------:|
| **String** | **Small_1**    | **None_Control** |     **104.9 ns** |     **9.96 ns** |    **14.60 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **NestedObject** |     **141.2 ns** |     **6.36 ns** |     **9.51 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Large_1000** | **None_Control** | **119,419.2 ns** | **1,637.13 ns** | **2,399.68 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **NestedObject** | **153,756.6 ns** | **2,347.51 ns** | **3,440.95 ns** | **8.9111** | **2.1973** |  **112520 B** |
