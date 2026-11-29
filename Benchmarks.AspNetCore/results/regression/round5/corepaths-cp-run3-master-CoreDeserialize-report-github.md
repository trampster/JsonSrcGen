```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method | Size       | Extra         | Mean          | Error        | StdDev       | Median        | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |--------------:|-------------:|-------------:|--------------:|-------:|-------:|----------:|
| **Utf8**   | **Small_1**    | **None_Control**  |      **94.70 ns** |     **0.664 ns** |     **0.931 ns** |      **94.96 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |      89.33 ns |     1.316 ns |     1.929 ns |      89.31 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |     **106.76 ns** |     **1.987 ns** |     **2.720 ns** |     **107.21 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |     103.83 ns |     1.894 ns |     2.776 ns |     104.70 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |     **106.26 ns** |     **0.946 ns** |     **1.415 ns** |     **106.37 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | EscapedString |     114.16 ns |     2.636 ns |     3.864 ns |     115.63 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **IntArray**      |     **113.77 ns** |     **0.907 ns** |     **1.271 ns** |     **113.71 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |     115.46 ns |     4.807 ns |     6.581 ns |     115.91 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |      **60.62 ns** |     **0.961 ns** |     **1.409 ns** |      **61.21 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | ObjectArray   |      65.24 ns |     2.398 ns |     3.362 ns |      67.57 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **NestedObject**  |     **130.35 ns** |     **3.489 ns** |     **5.222 ns** |     **132.82 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |     128.92 ns |     1.467 ns |     2.104 ns |     129.58 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  | **121,667.46 ns** | **1,148.683 ns** | **1,647.407 ns** | **121,658.01 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  | 116,507.36 ns | 1,406.538 ns | 1,971.771 ns | 116,874.74 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        | **135,598.30 ns** | **3,338.260 ns** | **4,893.179 ns** | **136,806.09 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        | 130,341.91 ns | 1,225.309 ns | 1,796.043 ns | 130,183.64 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** | **133,938.04 ns** | **4,050.568 ns** | **5,809.205 ns** | **135,007.46 ns** | **4.3945** | **0.6104** |   **56600 B** |
| String | Large_1000 | EscapedString | 131,898.52 ns | 3,810.725 ns | 5,585.712 ns | 132,882.75 ns | 4.3945 | 0.6104 |   56600 B |
| **Utf8**   | **Large_1000** | **IntArray**      | **138,693.18 ns** | **4,837.791 ns** | **6,938.216 ns** | **139,801.50 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      | 130,519.13 ns | 1,802.759 ns | 2,642.462 ns | 130,995.00 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   |      **96.71 ns** |     **1.602 ns** |     **2.348 ns** |      **96.93 ns** | **0.0101** |      **-** |     **128 B** |
| String | Large_1000 | ObjectArray   |     102.03 ns |     1.904 ns |     2.850 ns |     102.38 ns | 0.0101 |      - |     128 B |
| **Utf8**   | **Large_1000** | **NestedObject**  | **151,824.14 ns** | **2,593.203 ns** | **3,881.385 ns** | **153,063.47 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  | 149,879.89 ns | 3,709.446 ns | 5,319.977 ns | 151,324.64 ns | 8.9111 | 2.1973 |  112520 B |
