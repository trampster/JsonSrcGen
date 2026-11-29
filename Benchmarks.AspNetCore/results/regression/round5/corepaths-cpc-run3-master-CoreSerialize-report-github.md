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
| **ToJsonUtf8_Steady** | **Small_1**    | **Ascii**    |     **220.7 ns** |     **15.41 ns** |     **23.06 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Small_1**    | **Cyrillic** |     **322.0 ns** |     **12.76 ns** |     **17.89 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Ascii**    | **274,898.8 ns** |  **9,841.47 ns** | **14,425.49 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Cyrillic** | **485,024.6 ns** | **33,548.20 ns** | **48,113.83 ns** |         **-** |
