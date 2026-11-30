```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method | Size       | Extra        | Mean          | Error        | StdDev        | Median        | Gen0   | Gen1   | Allocated |
|------- |----------- |------------- |--------------:|-------------:|--------------:|--------------:|-------:|-------:|----------:|
| **String** | **Small_1**    | **None_Control** |      **82.37 ns** |     **4.260 ns** |      **6.109 ns** |      **79.83 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **NestedObject** |     **121.30 ns** |     **2.170 ns** |      **3.181 ns** |     **122.37 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Large_1000** | **None_Control** | **107,644.36 ns** | **7,097.390 ns** | **10,178.865 ns** |  **99,166.23 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **NestedObject** | **142,274.26 ns** | **4,279.923 ns** |  **6,273.457 ns** | **144,888.62 ns** | **8.9111** | **2.1973** |  **112520 B** |
