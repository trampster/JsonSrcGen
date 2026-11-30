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
| **Utf8**   | **Small_1**    | **None_Control**  |     **55.19 ns** |     **0.279 ns** |     **0.391 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |     58.29 ns |     1.272 ns |     1.864 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |     **67.22 ns** |     **1.490 ns** |     **2.136 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |     62.35 ns |     0.780 ns |     1.118 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |     **67.28 ns** |     **1.063 ns** |     **1.558 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | EscapedString |     75.24 ns |     4.959 ns |     7.269 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **IntArray**      |     **66.00 ns** |     **1.661 ns** |     **2.434 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |     65.14 ns |     0.594 ns |     0.851 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |     **38.23 ns** |     **0.232 ns** |     **0.326 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | ObjectArray   |     43.14 ns |     0.523 ns |     0.734 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **NestedObject**  |     **76.85 ns** |     **1.148 ns** |     **1.683 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |     74.23 ns |     2.277 ns |     3.265 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  | **71,541.86 ns** |   **323.391 ns** |   **453.349 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  | 69,068.56 ns |   741.632 ns | 1,015.155 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        | **82,248.20 ns** |   **887.894 ns** | **1,328.957 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        | 83,795.69 ns | 3,138.928 ns | 4,601.000 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** | **79,195.24 ns** |   **599.397 ns** |   **820.461 ns** | **4.3945** | **0.6104** |   **56600 B** |
| String | Large_1000 | EscapedString | 83,104.12 ns | 1,468.181 ns | 2,105.622 ns | 4.3945 | 0.6104 |   56600 B |
| **Utf8**   | **Large_1000** | **IntArray**      | **83,045.10 ns** |   **514.778 ns** |   **754.556 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      | 78,185.35 ns |   967.858 ns | 1,324.815 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   |     **63.85 ns** |     **1.234 ns** |     **1.809 ns** | **0.0101** |      **-** |     **128 B** |
| String | Large_1000 | ObjectArray   |     67.54 ns |     2.939 ns |     4.120 ns | 0.0101 |      - |     128 B |
| **Utf8**   | **Large_1000** | **NestedObject**  | **96,263.01 ns** |   **671.488 ns** |   **984.259 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  | 93,164.12 ns | 2,341.711 ns | 3,504.963 ns | 8.9111 | 2.1973 |  112520 B |
