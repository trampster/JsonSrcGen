```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method            | Size       | Text     | Mean         | Error        | StdDev        | Allocated |
|------------------ |----------- |--------- |-------------:|-------------:|--------------:|----------:|
| **ToJsonUtf8_Steady** | **Small_1**    | **Ascii**    |     **210.7 ns** |      **4.70 ns** |       **6.74 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Small_1**    | **Cyrillic** |     **356.8 ns** |     **29.04 ns** |      **42.56 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Ascii**    | **246,199.6 ns** |  **7,556.64 ns** |  **10,837.51 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Cyrillic** | **611,495.6 ns** | **70,416.24 ns** | **105,395.73 ns** |         **-** |
