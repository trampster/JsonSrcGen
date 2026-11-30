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
| **Utf8**   | **Small_1**    | **None_Control**  |     **57.04 ns** |     **3.421 ns** |     **5.120 ns** |     **55.28 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |     56.19 ns |     0.957 ns |     1.402 ns |     56.30 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |     **66.62 ns** |     **3.073 ns** |     **4.206 ns** |     **63.75 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |     62.72 ns |     1.105 ns |     1.585 ns |     62.34 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |     **66.80 ns** |     **0.549 ns** |     **0.751 ns** |     **66.78 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | EscapedString |     71.70 ns |     0.866 ns |     1.269 ns |     71.71 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **IntArray**      |     **68.01 ns** |     **2.417 ns** |     **3.388 ns** |     **69.71 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |     64.75 ns |     1.649 ns |     2.311 ns |     64.68 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |     **40.69 ns** |     **1.095 ns** |     **1.570 ns** |     **41.23 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | ObjectArray   |     42.37 ns |     0.909 ns |     1.214 ns |     42.80 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **NestedObject**  |     **79.38 ns** |     **1.426 ns** |     **2.091 ns** |     **79.35 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |     73.27 ns |     0.996 ns |     1.460 ns |     72.62 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  | **73,122.46 ns** |   **359.916 ns** |   **527.561 ns** | **73,115.01 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  | 69,600.83 ns | 1,112.429 ns | 1,630.584 ns | 69,263.82 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        | **84,724.78 ns** | **1,067.163 ns** | **1,597.279 ns** | **84,602.23 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        | 80,354.80 ns | 1,240.364 ns | 1,778.893 ns | 80,082.85 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** | **83,068.52 ns** | **2,254.634 ns** | **3,233.529 ns** | **84,440.12 ns** | **4.3945** | **0.6104** |   **56600 B** |
| String | Large_1000 | EscapedString | 87,622.27 ns | 1,342.300 ns | 1,967.527 ns | 87,433.86 ns | 4.3945 | 0.6104 |   56600 B |
| **Utf8**   | **Large_1000** | **IntArray**      | **84,550.96 ns** |   **908.547 ns** | **1,359.870 ns** | **84,602.23 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      | 80,017.27 ns |   657.799 ns |   922.143 ns | 79,768.35 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   |     **63.28 ns** |     **0.712 ns** |     **1.065 ns** |     **63.05 ns** | **0.0101** |      **-** |     **128 B** |
| String | Large_1000 | ObjectArray   |     64.10 ns |     0.737 ns |     1.080 ns |     63.85 ns | 0.0101 |      - |     128 B |
| **Utf8**   | **Large_1000** | **NestedObject**  | **95,413.01 ns** | **3,108.790 ns** | **4,458.535 ns** | **95,739.84 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  | 97,528.54 ns |   924.498 ns | 1,355.118 ns | 97,324.55 ns | 8.9111 | 2.1973 |  112520 B |
