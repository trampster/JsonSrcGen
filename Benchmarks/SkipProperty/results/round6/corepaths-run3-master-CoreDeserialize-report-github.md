```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method | Size       | Extra         | Mean          | Error        | StdDev        | Median        | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |--------------:|-------------:|--------------:|--------------:|-------:|-------:|----------:|
| **Utf8**   | **Small_1**    | **None_Control**  |      **84.52 ns** |     **0.898 ns** |      **1.344 ns** |      **84.35 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |      91.05 ns |    11.832 ns |     17.343 ns |      78.92 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |     **107.60 ns** |     **4.084 ns** |      **6.113 ns** |     **109.45 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |      93.56 ns |     2.437 ns |      3.572 ns |      92.42 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |     **104.65 ns** |     **4.542 ns** |      **6.658 ns** |     **101.33 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | EscapedString |      97.71 ns |     1.929 ns |      2.887 ns |      98.32 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **IntArray**      |     **107.09 ns** |     **5.390 ns** |      **8.068 ns** |     **101.77 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |     114.42 ns |     5.893 ns |      8.638 ns |     115.03 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |      **57.52 ns** |     **1.300 ns** |      **1.945 ns** |      **57.81 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | ObjectArray   |      56.06 ns |     1.916 ns |      2.867 ns |      56.28 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **NestedObject**  |     **124.97 ns** |     **6.659 ns** |      **9.967 ns** |     **121.69 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |     116.93 ns |     2.160 ns |      3.232 ns |     116.07 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  | **115,490.40 ns** | **5,284.259 ns** |  **7,909.231 ns** | **110,854.30 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  | 102,996.27 ns | 5,711.176 ns |  8,548.220 ns | 101,202.56 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        | **126,806.94 ns** | **5,625.489 ns** |  **8,245.770 ns** | **122,492.08 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        | 122,844.71 ns | 9,058.359 ns | 12,698.555 ns | 132,840.67 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** | **114,326.02 ns** | **1,604.951 ns** |  **2,352.517 ns** | **114,354.16 ns** | **4.4556** | **0.7324** |   **56600 B** |
| String | Large_1000 | EscapedString | 124,935.82 ns | 4,380.775 ns |  6,556.938 ns | 120,975.62 ns | 4.3945 | 0.6104 |   56600 B |
| **Utf8**   | **Large_1000** | **IntArray**      | **128,395.61 ns** | **8,584.599 ns** | **12,583.195 ns** | **125,736.02 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      | 115,159.80 ns | 3,536.733 ns |  5,293.616 ns | 117,108.43 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   |      **90.65 ns** |     **5.265 ns** |      **7.717 ns** |      **86.08 ns** | **0.0101** |      **-** |     **128 B** |
| String | Large_1000 | ObjectArray   |      92.27 ns |     1.251 ns |      1.872 ns |      92.56 ns | 0.0102 |      - |     128 B |
| **Utf8**   | **Large_1000** | **NestedObject**  | **143,672.97 ns** | **7,905.666 ns** | **11,588.024 ns** | **140,845.63 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  | 132,433.31 ns | 2,147.052 ns |  3,213.607 ns | 133,432.86 ns | 8.9111 | 2.1973 |  112520 B |
