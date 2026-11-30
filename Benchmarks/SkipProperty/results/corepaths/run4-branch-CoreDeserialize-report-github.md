```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  Affinity=00000000111111111111  IterationCount=15  
LaunchCount=2  WarmupCount=10  

```
| Method | Size       | Extra         | Mean          | Error        | StdDev       | Median        | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |--------------:|-------------:|-------------:|--------------:|-------:|-------:|----------:|
| **Utf8**   | **Small_1**    | **None_Control**  |      **56.64 ns** |     **0.663 ns** |     **0.972 ns** |      **56.66 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |      57.02 ns |     0.664 ns |     0.994 ns |      57.05 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |      **65.25 ns** |     **0.817 ns** |     **1.172 ns** |      **65.31 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |      69.74 ns |     0.746 ns |     1.070 ns |      69.88 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |      **79.57 ns** |     **0.754 ns** |     **1.105 ns** |      **79.68 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | EscapedString |      84.98 ns |     2.921 ns |     4.189 ns |      86.65 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **IntArray**      |      **68.17 ns** |     **0.877 ns** |     **1.229 ns** |      **68.85 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |      71.13 ns |     1.947 ns |     2.853 ns |      70.91 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |      **91.87 ns** |     **1.637 ns** |     **2.400 ns** |      **93.05 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | ObjectArray   |      81.11 ns |     1.126 ns |     1.614 ns |      80.69 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **NestedObject**  |      **81.25 ns** |     **2.621 ns** |     **3.923 ns** |      **81.89 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |      80.06 ns |     2.041 ns |     3.054 ns |      80.50 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  |  **73,831.40 ns** |   **642.010 ns** |   **920.751 ns** |  **73,624.63 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  |  69,458.17 ns |   832.347 ns | 1,220.044 ns |  69,667.42 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        |  **82,607.11 ns** |   **919.123 ns** | **1,318.179 ns** |  **82,249.19 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        |  80,949.64 ns |   727.307 ns | 1,066.077 ns |  80,927.14 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** |  **97,725.64 ns** |   **878.274 ns** | **1,202.191 ns** |  **97,770.96 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | EscapedString |  89,494.19 ns | 1,209.329 ns | 1,614.419 ns |  89,218.52 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **IntArray**      |  **86,971.54 ns** |   **880.681 ns** | **1,263.046 ns** |  **86,751.57 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      |  83,835.30 ns | 1,024.980 ns | 1,502.402 ns |  83,729.35 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   | **101,470.74 ns** |   **936.139 ns** | **1,372.180 ns** | **101,240.52 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | ObjectArray   |  95,251.73 ns |   896.008 ns | 1,313.358 ns |  95,182.81 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **NestedObject**  |  **97,272.05 ns** |   **977.930 ns** | **1,463.720 ns** |  **97,148.11 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  |  92,801.47 ns |   730.133 ns | 1,047.135 ns |  92,505.32 ns | 8.9111 | 2.1973 |  112520 B |
