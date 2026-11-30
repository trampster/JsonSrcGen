```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method       | In            | Mean         | Error        | StdDev      | Median       | Ratio | RatioSD |
|------------- |-------------- |-------------:|-------------:|------------:|-------------:|------:|--------:|
| **Master**       | **Scalar**        |     **6.361 ns** |    **12.638 ns** |   **0.6927 ns** |     **6.613 ns** |  **1.01** |    **0.14** |
| Current      | Scalar        |     6.398 ns |     5.235 ns |   0.2869 ns |     6.302 ns |  1.01 |    0.11 |
| IndexOfAnySV | Scalar        |     9.325 ns |    14.904 ns |   0.8169 ns |     9.747 ns |  1.48 |    0.19 |
| MaskV128     | Scalar        |     2.603 ns |     3.934 ns |   0.2156 ns |     2.479 ns |  0.41 |    0.05 |
|              |               |              |              |             |              |       |         |
| **Master**       | **EscapedString** |    **16.281 ns** |    **92.767 ns** |   **5.0849 ns** |    **14.558 ns** |  **1.06** |    **0.39** |
| Current      | EscapedString |    52.077 ns |   132.544 ns |   7.2652 ns |    56.140 ns |  3.39 |    0.92 |
| IndexOfAnySV | EscapedString |    36.440 ns |   145.434 ns |   7.9718 ns |    40.487 ns |  2.38 |    0.74 |
| MaskV128     | EscapedString |    23.296 ns |    12.465 ns |   0.6833 ns |    23.607 ns |  1.52 |    0.37 |
|              |               |              |              |             |              |       |         |
| **Master**       | **IntArray**      |     **4.166 ns** |    **33.111 ns** |   **1.8150 ns** |     **3.328 ns** |  **1.11** |    **0.56** |
| Current      | IntArray      |    14.897 ns |    19.319 ns |   1.0589 ns |    14.519 ns |  3.99 |    1.26 |
| IndexOfAnySV | IntArray      |    43.696 ns |    35.396 ns |   1.9402 ns |    42.617 ns | 11.69 |    3.64 |
| MaskV128     | IntArray      |    11.683 ns |    24.493 ns |   1.3425 ns |    11.346 ns |  3.13 |    1.02 |
|              |               |              |              |             |              |       |         |
| **Master**       | **ObjectArray**   |    **18.041 ns** |    **25.875 ns** |   **1.4183 ns** |    **17.570 ns** |  **1.00** |    **0.10** |
| Current      | ObjectArray   |    57.541 ns |    27.402 ns |   1.5020 ns |    57.809 ns |  3.20 |    0.22 |
| IndexOfAnySV | ObjectArray   |   173.859 ns |    43.288 ns |   2.3728 ns |   173.079 ns |  9.68 |    0.65 |
| MaskV128     | ObjectArray   |    42.643 ns |     4.403 ns |   0.2414 ns |    42.730 ns |  2.37 |    0.16 |
|              |               |              |              |             |              |       |         |
| **Master**       | **NestedObject**  |    **29.074 ns** |     **9.522 ns** |   **0.5219 ns** |    **29.239 ns** |  **1.00** |    **0.02** |
| Current      | NestedObject  |    46.295 ns |    25.710 ns |   1.4093 ns |    46.736 ns |  1.59 |    0.05 |
| IndexOfAnySV | NestedObject  |   139.079 ns |   182.851 ns |  10.0227 ns |   144.494 ns |  4.78 |    0.31 |
| MaskV128     | NestedObject  |    29.107 ns |    37.558 ns |   2.0587 ns |    29.869 ns |  1.00 |    0.06 |
|              |               |              |              |             |              |       |         |
| **Master**       | **LongString**    |   **356.946 ns** |   **343.838 ns** |  **18.8469 ns** |   **360.830 ns** |  **1.00** |    **0.07** |
| Current      | LongString    |   444.892 ns |   196.153 ns |  10.7518 ns |   442.529 ns |  1.25 |    0.06 |
| IndexOfAnySV | LongString    |   150.385 ns |    67.474 ns |   3.6985 ns |   148.569 ns |  0.42 |    0.02 |
| MaskV128     | LongString    |   111.412 ns |   262.635 ns |  14.3959 ns |   109.680 ns |  0.31 |    0.04 |
|              |               |              |              |             |              |       |         |
| **Master**       | **BigNested**     |    **80.501 ns** |   **237.980 ns** |  **13.0445 ns** |    **75.066 ns** |  **1.02** |    **0.20** |
| Current      | BigNested     | 1,792.100 ns | 1,415.915 ns |  77.6111 ns | 1,766.633 ns | 22.63 |    3.06 |
| IndexOfAnySV | BigNested     | 3,724.398 ns | 7,889.399 ns | 432.4446 ns | 3,578.552 ns | 47.03 |    7.75 |
| MaskV128     | BigNested     |   889.271 ns |   979.075 ns |  53.6664 ns |   862.408 ns | 11.23 |    1.57 |
