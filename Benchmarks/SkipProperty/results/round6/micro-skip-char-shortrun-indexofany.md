```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method       | In            | Mean         | Error         | StdDev      | Ratio | RatioSD |
|------------- |-------------- |-------------:|--------------:|------------:|------:|--------:|
| **Master**       | **Scalar**        |     **4.698 ns** |     **0.8130 ns** |   **0.0446 ns** |  **1.00** |    **0.01** |
| Current      | Scalar        |     7.404 ns |    11.2060 ns |   0.6142 ns |  1.58 |    0.11 |
| IndexOfAnySV | Scalar        |     5.626 ns |     1.9195 ns |   0.1052 ns |  1.20 |    0.02 |
| MaskV128     | Scalar        |     3.457 ns |     0.8960 ns |   0.0491 ns |  0.74 |    0.01 |
|              |               |              |               |             |       |         |
| **Master**       | **EscapedString** |    **14.236 ns** |     **1.2660 ns** |   **0.0694 ns** |  **1.00** |    **0.01** |
| Current      | EscapedString |    24.957 ns |     8.0609 ns |   0.4418 ns |  1.75 |    0.03 |
| IndexOfAnySV | EscapedString |    61.710 ns |     0.2026 ns |   0.0111 ns |  4.33 |    0.02 |
| MaskV128     | EscapedString |    25.462 ns |     5.4207 ns |   0.2971 ns |  1.79 |    0.02 |
|              |               |              |               |             |       |         |
| **Master**       | **IntArray**      |     **4.371 ns** |     **4.1615 ns** |   **0.2281 ns** |  **1.00** |    **0.06** |
| Current      | IntArray      |    14.307 ns |     6.0912 ns |   0.3339 ns |  3.28 |    0.16 |
| IndexOfAnySV | IntArray      |    53.642 ns |     0.5490 ns |   0.0301 ns | 12.29 |    0.54 |
| MaskV128     | IntArray      |    13.260 ns |    20.8718 ns |   1.1441 ns |  3.04 |    0.26 |
|              |               |              |               |             |       |         |
| **Master**       | **ObjectArray**   |    **18.823 ns** |     **0.8268 ns** |   **0.0453 ns** |  **1.00** |    **0.00** |
| Current      | ObjectArray   |    46.463 ns |     2.2454 ns |   0.1231 ns |  2.47 |    0.01 |
| IndexOfAnySV | ObjectArray   |   197.151 ns |     4.2772 ns |   0.2344 ns | 10.47 |    0.02 |
| MaskV128     | ObjectArray   |    40.103 ns |     6.1917 ns |   0.3394 ns |  2.13 |    0.02 |
|              |               |              |               |             |       |         |
| **Master**       | **NestedObject**  |    **26.611 ns** |    **39.3682 ns** |   **2.1579 ns** |  **1.00** |    **0.10** |
| Current      | NestedObject  |    42.470 ns |    67.7154 ns |   3.7117 ns |  1.60 |    0.16 |
| IndexOfAnySV | NestedObject  |   236.428 ns |   322.1863 ns |  17.6601 ns |  8.92 |    0.84 |
| MaskV128     | NestedObject  |    41.912 ns |    40.3519 ns |   2.2118 ns |  1.58 |    0.13 |
|              |               |              |               |             |       |         |
| **Master**       | **LongString**    |   **314.977 ns** |    **62.3949 ns** |   **3.4201 ns** |  **1.00** |    **0.01** |
| Current      | LongString    |   393.661 ns |    95.2605 ns |   5.2215 ns |  1.25 |    0.02 |
| IndexOfAnySV | LongString    |   179.258 ns |   175.4878 ns |   9.6191 ns |  0.57 |    0.03 |
| MaskV128     | LongString    |   146.776 ns |    68.3158 ns |   3.7446 ns |  0.47 |    0.01 |
|              |               |              |               |             |       |         |
| **Master**       | **BigNested**     |    **76.389 ns** |    **36.4162 ns** |   **1.9961 ns** |  **1.00** |    **0.03** |
| Current      | BigNested     | 1,859.369 ns |   980.0527 ns |  53.7200 ns | 24.35 |    0.82 |
| IndexOfAnySV | BigNested     | 5,133.867 ns | 4,434.8534 ns | 243.0893 ns | 67.24 |    3.14 |
| MaskV128     | BigNested     | 1,034.109 ns |   895.6890 ns |  49.0957 ns | 13.54 |    0.63 |
