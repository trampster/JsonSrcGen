```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                            | Size       | Text     | Mean           | Error        | StdDev        | Gen0     | Gen1     | Gen2     | Allocated |
|---------------------------------- |----------- |--------- |---------------:|-------------:|--------------:|---------:|---------:|---------:|----------:|
| **ToJsonUtf8_Steady**                 | **Small_1**    | **Ascii**    |       **198.5 ns** |      **2.18 ns** |       **3.19 ns** |        **-** |        **-** |        **-** |         **-** |
| ToJsonUtf8_FirstCallOnFreshThread | Small_1    | Ascii    | 1,543,890.8 ns | 93,814.78 ns | 140,417.56 ns |   0.7324 |   0.1221 |   0.1221 |    5080 B |
| **ToJsonUtf8_Steady**                 | **Small_1**    | **Cyrillic** |             **NA** |           **NA** |            **NA** |       **NA** |       **NA** |       **NA** |        **NA** |
| ToJsonUtf8_FirstCallOnFreshThread | Small_1    | Cyrillic |             NA |           NA |            NA |       NA |       NA |       NA |        NA |
| **ToJsonUtf8_Steady**                 | **Large_1000** | **Ascii**    |   **253,321.7 ns** |  **1,383.97 ns** |   **1,894.40 ns** |        **-** |        **-** |        **-** |         **-** |
| ToJsonUtf8_FirstCallOnFreshThread | Large_1000 | Ascii    | 2,413,826.0 ns | 66,242.76 ns |  99,149.05 ns | 117.1875 | 117.1875 | 117.1875 |  520423 B |
| **ToJsonUtf8_Steady**                 | **Large_1000** | **Cyrillic** |             **NA** |           **NA** |            **NA** |       **NA** |       **NA** |       **NA** |        **NA** |
| ToJsonUtf8_FirstCallOnFreshThread | Large_1000 | Cyrillic |             NA |           NA |            NA |       NA |       NA |       NA |        NA |

Benchmarks with issues:
  CoreSerialize.ToJsonUtf8_Steady: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Small_1, Text=Cyrillic]
  CoreSerialize.ToJsonUtf8_FirstCallOnFreshThread: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Small_1, Text=Cyrillic]
  CoreSerialize.ToJsonUtf8_Steady: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Large_1000, Text=Cyrillic]
  CoreSerialize.ToJsonUtf8_FirstCallOnFreshThread: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Large_1000, Text=Cyrillic]
