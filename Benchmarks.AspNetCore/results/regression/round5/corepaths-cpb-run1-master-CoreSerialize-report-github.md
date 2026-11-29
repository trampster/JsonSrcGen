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
| **ToJsonUtf8_Steady** | **Small_1**    | **Ascii**    |     **203.3 ns** |     **2.17 ns** |     **3.19 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Small_1**    | **Cyrillic** |     **330.6 ns** |     **3.30 ns** |     **4.83 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Ascii**    | **258,880.7 ns** | **3,124.70 ns** | **4,481.36 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Cyrillic** | **375,638.1 ns** | **5,110.62 ns** | **6,995.48 ns** |         **-** |
