```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                            | Size       | Text     | Mean           | Error        | StdDev       | Gen0     | Gen1     | Gen2     | Allocated |
|---------------------------------- |----------- |--------- |---------------:|-------------:|-------------:|---------:|---------:|---------:|----------:|
| **ToJsonUtf8_Steady**                 | **Small_1**    | **Ascii**    |       **196.6 ns** |      **3.19 ns** |      **4.67 ns** |        **-** |        **-** |        **-** |         **-** |
| ToJsonUtf8_FirstCallOnFreshThread | Small_1    | Ascii    | 1,371,197.7 ns | 51,371.65 ns | 76,890.67 ns |   0.7324 |   0.1221 |   0.1221 |    5080 B |
| **ToJsonUtf8_Steady**                 | **Small_1**    | **Cyrillic** |             **NA** |           **NA** |           **NA** |       **NA** |       **NA** |       **NA** |        **NA** |
| ToJsonUtf8_FirstCallOnFreshThread | Small_1    | Cyrillic |             NA |           NA |           NA |       NA |       NA |       NA |        NA |
| **ToJsonUtf8_Steady**                 | **Large_1000** | **Ascii**    |   **250,781.1 ns** |  **3,213.39 ns** |  **4,710.15 ns** |        **-** |        **-** |        **-** |         **-** |
| ToJsonUtf8_FirstCallOnFreshThread | Large_1000 | Ascii    | 2,264,811.6 ns | 51,896.65 ns | 77,676.47 ns | 117.1875 | 117.1875 | 117.1875 |  520423 B |
| **ToJsonUtf8_Steady**                 | **Large_1000** | **Cyrillic** |             **NA** |           **NA** |           **NA** |       **NA** |       **NA** |       **NA** |        **NA** |
| ToJsonUtf8_FirstCallOnFreshThread | Large_1000 | Cyrillic |             NA |           NA |           NA |       NA |       NA |       NA |        NA |

Benchmarks with issues:
  CoreSerialize.ToJsonUtf8_Steady: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Small_1, Text=Cyrillic]
  CoreSerialize.ToJsonUtf8_FirstCallOnFreshThread: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Small_1, Text=Cyrillic]
  CoreSerialize.ToJsonUtf8_Steady: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Large_1000, Text=Cyrillic]
  CoreSerialize.ToJsonUtf8_FirstCallOnFreshThread: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Large_1000, Text=Cyrillic]
