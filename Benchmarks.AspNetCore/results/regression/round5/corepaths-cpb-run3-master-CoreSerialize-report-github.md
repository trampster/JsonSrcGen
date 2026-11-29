```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method            | Size       | Text     | Mean         | Error       | StdDev      | Allocated |
|------------------ |----------- |--------- |-------------:|------------:|------------:|----------:|
| **ToJsonUtf8_Steady** | **Small_1**    | **Ascii**    |     **205.8 ns** |     **4.07 ns** |     **5.97 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Small_1**    | **Cyrillic** |     **330.9 ns** |     **4.80 ns** |     **6.72 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Ascii**    | **257,622.5 ns** | **4,415.41 ns** | **6,472.05 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Cyrillic** | **382,990.2 ns** | **3,657.90 ns** | **5,127.87 ns** |         **-** |
