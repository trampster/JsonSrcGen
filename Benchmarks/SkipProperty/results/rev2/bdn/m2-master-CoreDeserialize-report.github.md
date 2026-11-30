```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  Affinity=00000000111111111111  IterationCount=15  
LaunchCount=2  WarmupCount=10  

```
| Method | Size       | Extra         | Mean          | Error         | StdDev        | Median        | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |--------------:|--------------:|--------------:|--------------:|-------:|-------:|----------:|
| **Utf8**   | **Small_1**    | **None_Control**  |      **57.38 ns** |      **1.530 ns** |      **2.242 ns** |      **56.65 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |      67.83 ns |      6.472 ns |      9.487 ns |      64.25 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |      **71.08 ns** |      **5.727 ns** |      **8.572 ns** |      **68.81 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |      91.93 ns |      9.932 ns |     14.866 ns |      97.53 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |      **85.92 ns** |      **8.015 ns** |     **11.749 ns** |      **80.81 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | EscapedString |      73.11 ns |      1.425 ns |      1.951 ns |      72.52 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **IntArray**      |      **97.49 ns** |     **13.319 ns** |     **19.101 ns** |     **109.28 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |     108.24 ns |      5.857 ns |      8.584 ns |     110.20 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |      **48.60 ns** |      **6.235 ns** |      **9.332 ns** |      **47.20 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | ObjectArray   |      48.05 ns |      3.977 ns |      5.830 ns |      45.67 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **NestedObject**  |      **99.79 ns** |     **16.116 ns** |     **23.623 ns** |      **87.31 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |     125.18 ns |     15.148 ns |     22.672 ns |     130.45 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  |  **90,471.84 ns** |  **4,152.892 ns** |  **6,087.255 ns** |  **91,575.28 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  |  90,798.93 ns |  8,799.471 ns | 12,619.939 ns |  93,258.15 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        |  **86,858.93 ns** |  **2,851.864 ns** |  **4,180.226 ns** |  **87,710.29 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        |  94,752.71 ns |  5,322.149 ns |  7,632.868 ns |  96,741.51 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** |  **95,422.30 ns** |  **5,208.212 ns** |  **7,795.407 ns** |  **91,495.01 ns** | **4.3945** | **0.6104** |   **56600 B** |
| String | Large_1000 | EscapedString |  99,358.16 ns | 10,862.388 ns | 15,227.553 ns |  91,777.98 ns | 4.3945 | 0.6104 |   56600 B |
| **Utf8**   | **Large_1000** | **IntArray**      | **107,721.53 ns** | **10,302.055 ns** | **15,419.633 ns** | **103,642.72 ns** | **8.7891** | **1.9531** |  **112520 B** |
| String | Large_1000 | IntArray      |  89,144.38 ns |  4,483.334 ns |  6,571.614 ns |  85,441.99 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   |      **78.18 ns** |      **5.097 ns** |      **7.629 ns** |      **78.72 ns** | **0.0101** |      **-** |     **128 B** |
| String | Large_1000 | ObjectArray   |      80.49 ns |      7.781 ns |     11.405 ns |      75.33 ns | 0.0101 |      - |     128 B |
| **Utf8**   | **Large_1000** | **NestedObject**  | **149,759.62 ns** |  **3,237.058 ns** |  **4,845.076 ns** | **150,263.55 ns** | **8.7891** | **1.9531** |  **112520 B** |
| String | Large_1000 | NestedObject  | 132,516.51 ns | 15,995.162 ns | 23,940.807 ns | 134,219.86 ns | 8.7891 | 1.9531 |  112520 B |
