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
| **Utf8**   | **Small_1**    | **None_Control**  |     **54.90 ns** |     **0.345 ns** |     **0.494 ns** |     **54.90 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |     55.24 ns |     0.630 ns |     0.884 ns |     55.17 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |     **65.32 ns** |     **2.781 ns** |     **4.076 ns** |     **63.93 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |     63.08 ns |     0.762 ns |     1.117 ns |     63.09 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |     **66.84 ns** |     **1.552 ns** |     **2.275 ns** |     **68.15 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | EscapedString |     70.97 ns |     1.364 ns |     1.957 ns |     71.09 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **IntArray**      |     **66.85 ns** |     **1.335 ns** |     **1.914 ns** |     **66.81 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |     70.11 ns |     2.920 ns |     4.371 ns |     70.68 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |     **41.00 ns** |     **1.467 ns** |     **2.150 ns** |     **40.64 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | ObjectArray   |     43.53 ns |     0.276 ns |     0.395 ns |     43.55 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **NestedObject**  |     **77.91 ns** |     **2.754 ns** |     **4.036 ns** |     **80.73 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |     72.70 ns |     1.793 ns |     2.684 ns |     72.69 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  | **72,517.08 ns** |   **750.205 ns** | **1,075.922 ns** | **72,490.45 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  | 67,629.22 ns |   585.340 ns |   820.566 ns | 67,484.59 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        | **82,161.29 ns** |   **802.360 ns** | **1,150.722 ns** | **82,291.32 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        | 78,083.05 ns | 1,003.560 ns | 1,502.081 ns | 77,822.92 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** | **79,720.52 ns** | **1,534.827 ns** | **2,297.257 ns** | **80,166.06 ns** | **4.3945** | **0.6104** |   **56600 B** |
| String | Large_1000 | EscapedString | 81,530.27 ns | 1,983.753 ns | 2,780.945 ns | 82,002.97 ns | 4.3945 | 0.6104 |   56600 B |
| **Utf8**   | **Large_1000** | **IntArray**      | **84,273.49 ns** |   **844.860 ns** | **1,211.673 ns** | **83,957.83 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      | 78,744.95 ns |   510.741 ns |   699.109 ns | 78,811.38 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   |     **61.03 ns** |     **1.284 ns** |     **1.801 ns** |     **60.84 ns** | **0.0101** |      **-** |     **128 B** |
| String | Large_1000 | ObjectArray   |     64.96 ns |     0.869 ns |     1.219 ns |     64.67 ns | 0.0101 |      - |     128 B |
| **Utf8**   | **Large_1000** | **NestedObject**  | **94,619.05 ns** | **1,373.993 ns** | **2,056.528 ns** | **94,483.62 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  | 96,614.15 ns | 1,121.966 ns | 1,679.306 ns | 96,501.34 ns | 8.9111 | 2.1973 |  112520 B |
