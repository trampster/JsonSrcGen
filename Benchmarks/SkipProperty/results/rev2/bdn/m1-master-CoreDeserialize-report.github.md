```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  Affinity=00000000111111111111  IterationCount=15  
LaunchCount=2  WarmupCount=10  

```
| Method | Size       | Extra         | Mean         | Error        | StdDev       | Median       | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |-------------:|-------------:|-------------:|-------------:|-------:|-------:|----------:|
| **Utf8**   | **Small_1**    | **None_Control**  |     **57.70 ns** |     **0.983 ns** |     **1.345 ns** |     **57.36 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |     55.53 ns |     1.820 ns |     2.667 ns |     57.14 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |     **67.60 ns** |     **1.294 ns** |     **1.856 ns** |     **67.54 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |     64.75 ns |     1.385 ns |     2.030 ns |     64.71 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |     **72.22 ns** |     **3.128 ns** |     **4.282 ns** |     **73.37 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | EscapedString |     71.39 ns |     1.621 ns |     2.376 ns |     70.61 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **IntArray**      |     **66.57 ns** |     **1.311 ns** |     **1.880 ns** |     **66.85 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |     66.79 ns |     0.413 ns |     0.592 ns |     66.69 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |     **42.26 ns** |     **0.422 ns** |     **0.605 ns** |     **42.22 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | ObjectArray   |     44.72 ns |     0.281 ns |     0.394 ns |     44.71 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **NestedObject**  |     **81.14 ns** |     **2.557 ns** |     **3.667 ns** |     **81.45 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |     72.88 ns |     1.146 ns |     1.679 ns |     72.78 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  | **71,994.72 ns** |   **583.840 ns** |   **818.463 ns** | **72,001.78 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  | 69,255.01 ns |   749.355 ns | 1,000.367 ns | 69,256.27 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        | **82,123.02 ns** |   **503.397 ns** |   **705.692 ns** | **81,907.43 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        | 77,198.03 ns | 1,835.882 ns | 2,573.650 ns | 77,829.66 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** | **79,941.49 ns** |   **941.531 ns** | **1,319.895 ns** | **79,722.96 ns** | **4.3945** | **0.6104** |   **56600 B** |
| String | Large_1000 | EscapedString | 83,240.60 ns | 1,396.921 ns | 2,003.422 ns | 83,584.16 ns | 4.3945 | 0.6104 |   56600 B |
| **Utf8**   | **Large_1000** | **IntArray**      | **81,869.40 ns** |   **899.794 ns** | **1,346.770 ns** | **81,551.24 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      | 76,693.95 ns |   519.217 ns |   744.646 ns | 76,602.23 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   |     **63.23 ns** |     **0.716 ns** |     **1.050 ns** |     **63.36 ns** | **0.0101** |      **-** |     **128 B** |
| String | Large_1000 | ObjectArray   |     66.62 ns |     1.716 ns |     2.461 ns |     66.00 ns | 0.0101 |      - |     128 B |
| **Utf8**   | **Large_1000** | **NestedObject**  | **95,883.78 ns** | **3,770.165 ns** | **5,407.059 ns** | **98,935.70 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  | 99,367.28 ns | 1,684.534 ns | 2,469.168 ns | 98,847.69 ns | 8.9111 | 2.1973 |  112520 B |
