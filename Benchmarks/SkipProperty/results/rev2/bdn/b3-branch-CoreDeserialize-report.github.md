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
| **Utf8**   | **Small_1**    | **None_Control**  |     **55.98 ns** |     **0.570 ns** |     **0.818 ns** |     **55.83 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |     56.35 ns |     0.566 ns |     0.812 ns |     56.33 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |     **64.15 ns** |     **0.571 ns** |     **0.801 ns** |     **64.30 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |     65.22 ns |     2.364 ns |     3.236 ns |     67.13 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |     **76.83 ns** |     **0.687 ns** |     **0.964 ns** |     **77.03 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | EscapedString |     79.17 ns |     1.745 ns |     2.502 ns |     78.82 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **IntArray**      |     **64.61 ns** |     **1.196 ns** |     **1.754 ns** |     **64.47 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |     67.50 ns |     0.352 ns |     0.470 ns |     67.67 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |     **86.09 ns** |     **3.414 ns** |     **4.896 ns** |     **83.10 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | ObjectArray   |     78.82 ns |     1.413 ns |     2.026 ns |     78.87 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **NestedObject**  |     **74.43 ns** |     **1.802 ns** |     **2.526 ns** |     **73.73 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |     81.27 ns |     1.843 ns |     2.523 ns |     82.37 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  | **73,834.40 ns** |   **621.266 ns** |   **929.882 ns** | **73,676.34 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  | 66,903.78 ns |   670.042 ns |   982.139 ns | 67,122.96 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        | **83,148.26 ns** |   **512.553 ns** |   **701.589 ns** | **83,287.29 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        | 80,724.79 ns | 1,461.456 ns | 2,095.976 ns | 79,917.27 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** | **93,816.03 ns** |   **546.154 ns** |   **783.278 ns** | **93,767.61 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | EscapedString | 88,605.35 ns | 1,702.757 ns | 2,548.606 ns | 88,627.62 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **IntArray**      | **85,094.63 ns** |   **912.086 ns** | **1,336.923 ns** | **84,961.23 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      | 81,293.15 ns |   735.213 ns | 1,077.666 ns | 81,237.08 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   | **97,818.51 ns** | **1,138.740 ns** | **1,633.147 ns** | **98,112.02 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | ObjectArray   | 96,080.83 ns |   725.671 ns | 1,040.735 ns | 96,169.12 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **NestedObject**  | **95,821.11 ns** | **1,057.118 ns** | **1,582.245 ns** | **95,447.49 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  | 90,154.90 ns |   841.274 ns | 1,233.129 ns | 89,774.87 ns | 8.9111 | 2.1973 |  112520 B |
