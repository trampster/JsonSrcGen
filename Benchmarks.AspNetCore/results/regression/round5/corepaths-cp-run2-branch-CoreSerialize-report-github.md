```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                            | Size       | Text     | Mean           | Error         | StdDev        | Gen0     | Gen1     | Gen2     | Allocated |
|---------------------------------- |----------- |--------- |---------------:|--------------:|--------------:|---------:|---------:|---------:|----------:|
| **ToJsonUtf8_Steady**                 | **Small_1**    | **Ascii**    |       **196.7 ns** |       **1.71 ns** |       **2.45 ns** |        **-** |        **-** |        **-** |         **-** |
| ToJsonUtf8_FirstCallOnFreshThread | Small_1    | Ascii    | 1,564,533.7 ns |  63,850.65 ns |  95,568.66 ns |   0.7324 |   0.1221 |   0.1221 |    5080 B |
| **ToJsonUtf8_Steady**                 | **Small_1**    | **Cyrillic** |       **320.7 ns** |       **7.75 ns** |      **10.86 ns** |        **-** |        **-** |        **-** |         **-** |
| ToJsonUtf8_FirstCallOnFreshThread | Small_1    | Cyrillic | 1,520,384.6 ns |  62,142.49 ns |  89,122.91 ns |   0.7324 |   0.1221 |   0.1221 |    5680 B |
| **ToJsonUtf8_Steady**                 | **Large_1000** | **Ascii**    |   **257,436.6 ns** |   **9,109.05 ns** |  **12,468.57 ns** |        **-** |        **-** |        **-** |         **-** |
| ToJsonUtf8_FirstCallOnFreshThread | Large_1000 | Ascii    | 2,422,497.6 ns | 114,707.76 ns | 171,689.19 ns | 117.1875 | 117.1875 | 117.1875 |  520423 B |
| **ToJsonUtf8_Steady**                 | **Large_1000** | **Cyrillic** |   **355,411.3 ns** |  **13,772.08 ns** |  **20,186.94 ns** |        **-** |        **-** |        **-** |         **-** |
| ToJsonUtf8_FirstCallOnFreshThread | Large_1000 | Cyrillic | 2,823,510.1 ns |  82,582.74 ns | 123,605.96 ns | 221.6797 | 221.6797 | 221.6797 |  848098 B |
