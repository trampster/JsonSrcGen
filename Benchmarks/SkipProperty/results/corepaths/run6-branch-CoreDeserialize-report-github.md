```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  Affinity=00000000111111111111  IterationCount=15  
LaunchCount=2  WarmupCount=10  

```
| Method | Size       | Extra         | Mean         | Error        | StdDev       | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |-------------:|-------------:|-------------:|-------:|-------:|----------:|
| **Utf8**   | **Small_1**    | **None_Control**  |     **55.79 ns** |     **1.218 ns** |     **1.747 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |     57.69 ns |     0.675 ns |     0.946 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |     **62.88 ns** |     **0.783 ns** |     **1.098 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |     70.02 ns |     0.852 ns |     1.222 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |     **77.87 ns** |     **0.547 ns** |     **0.749 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | EscapedString |     80.39 ns |     2.855 ns |     3.812 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **IntArray**      |     **71.65 ns** |     **3.933 ns** |     **5.383 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |     72.32 ns |     1.016 ns |     1.425 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |     **87.82 ns** |     **2.050 ns** |     **2.873 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | ObjectArray   |     82.83 ns |     1.179 ns |     1.691 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **NestedObject**  |     **76.60 ns** |     **0.731 ns** |     **1.025 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |     88.24 ns |     2.182 ns |     3.266 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  | **75,432.69 ns** |   **770.023 ns** | **1,079.465 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  | 68,314.44 ns |   493.042 ns |   707.106 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        | **84,725.00 ns** | **1,016.785 ns** | **1,490.391 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        | 78,318.36 ns | 1,284.127 ns | 1,800.167 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** | **93,806.99 ns** | **1,275.218 ns** | **1,787.678 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | EscapedString | 94,013.62 ns | 2,355.254 ns | 3,377.835 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **IntArray**      | **87,794.96 ns** |   **564.628 ns** |   **791.530 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      | 80,099.88 ns | 1,085.261 ns | 1,624.367 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   | **99,538.90 ns** | **1,519.698 ns** | **2,227.554 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | ObjectArray   | 98,510.19 ns | 3,226.268 ns | 4,729.022 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **NestedObject**  | **93,757.06 ns** |   **876.281 ns** | **1,256.736 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  | 91,767.03 ns | 1,735.284 ns | 2,543.558 ns | 8.9111 | 2.1973 |  112520 B |
