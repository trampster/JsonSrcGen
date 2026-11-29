```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method | Size       | Extra         | Mean          | Error        | StdDev       | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |--------------:|-------------:|-------------:|-------:|-------:|----------:|
| **Utf8**   | **Small_1**    | **None_Control**  |      **94.40 ns** |     **1.166 ns** |     **1.709 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |      91.84 ns |     2.764 ns |     3.874 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |     **108.26 ns** |     **1.347 ns** |     **1.888 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |     106.78 ns |     3.738 ns |     5.241 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |     **111.80 ns** |     **2.706 ns** |     **3.967 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | EscapedString |     116.63 ns |     4.500 ns |     6.596 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **IntArray**      |     **113.32 ns** |     **1.952 ns** |     **2.737 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |     113.62 ns |     1.259 ns |     1.845 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |      **66.73 ns** |     **1.622 ns** |     **2.327 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | ObjectArray   |      62.94 ns |     1.457 ns |     2.042 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **NestedObject**  |     **132.66 ns** |     **1.539 ns** |     **2.207 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |     130.41 ns |     1.111 ns |     1.520 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  | **120,670.68 ns** | **6,621.997 ns** | **9,706.439 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  | 116,646.16 ns | 4,179.601 ns | 5,859.218 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        | **136,367.85 ns** | **1,998.855 ns** | **2,668.415 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        | 131,725.95 ns | 2,148.508 ns | 2,940.902 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** | **130,606.31 ns** | **4,395.690 ns** | **6,443.145 ns** | **4.3945** | **0.6104** |   **56600 B** |
| String | Large_1000 | EscapedString | 135,668.27 ns | 3,703.899 ns | 5,192.349 ns | 4.3945 | 0.6104 |   56600 B |
| **Utf8**   | **Large_1000** | **IntArray**      | **143,966.00 ns** | **1,544.083 ns** | **2,263.297 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      | 132,943.39 ns |   844.447 ns | 1,237.780 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   |      **98.00 ns** |     **1.510 ns** |     **2.165 ns** | **0.0101** |      **-** |     **128 B** |
| String | Large_1000 | ObjectArray   |     104.25 ns |     1.753 ns |     2.623 ns | 0.0101 |      - |     128 B |
| **Utf8**   | **Large_1000** | **NestedObject**  | **153,908.22 ns** | **2,177.733 ns** | **3,192.093 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  | 149,339.56 ns | 3,205.159 ns | 4,797.331 ns | 8.9111 | 2.1973 |  112520 B |
