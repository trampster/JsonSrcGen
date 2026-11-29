```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                            | Size       | Text     | Mean           | Error         | StdDev        | Median         | Gen0     | Gen1     | Gen2     | Allocated |
|---------------------------------- |----------- |--------- |---------------:|--------------:|--------------:|---------------:|---------:|---------:|---------:|----------:|
| **ToJsonUtf8_Steady**                 | **Small_1**    | **Ascii**    |       **224.7 ns** |      **36.71 ns** |      **51.47 ns** |       **209.6 ns** |        **-** |        **-** |        **-** |         **-** |
| ToJsonUtf8_FirstCallOnFreshThread | Small_1    | Ascii    |   521,841.0 ns | 188,554.38 ns | 276,380.58 ns |   366,045.5 ns |   0.4883 |        - |        - |    5080 B |
| **ToJsonUtf8_Steady**                 | **Small_1**    | **Cyrillic** |       **345.0 ns** |      **27.87 ns** |      **38.15 ns** |       **343.4 ns** |        **-** |        **-** |        **-** |         **-** |
| ToJsonUtf8_FirstCallOnFreshThread | Small_1    | Cyrillic | 1,658,378.1 ns | 226,983.77 ns | 332,709.90 ns | 1,671,639.9 ns |   0.7324 |   0.1221 |   0.1221 |    5680 B |
| **ToJsonUtf8_Steady**                 | **Large_1000** | **Ascii**    |   **289,067.3 ns** |   **4,067.31 ns** |   **5,961.81 ns** |   **288,582.2 ns** |        **-** |        **-** |        **-** |         **-** |
| ToJsonUtf8_FirstCallOnFreshThread | Large_1000 | Ascii    | 2,219,987.4 ns | 427,881.42 ns | 640,432.82 ns | 2,609,656.6 ns | 117.1875 | 117.1875 | 117.1875 |  520423 B |
| **ToJsonUtf8_Steady**                 | **Large_1000** | **Cyrillic** |   **612,590.4 ns** | **100,850.16 ns** | **147,824.87 ns** |   **585,104.2 ns** |        **-** |        **-** |        **-** |         **-** |
| ToJsonUtf8_FirstCallOnFreshThread | Large_1000 | Cyrillic | 2,059,908.6 ns | 348,260.53 ns | 499,464.88 ns | 1,871,664.8 ns | 220.7031 | 220.7031 | 220.7031 |  848098 B |
