```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  Affinity=00000000111111111111  IterationCount=15  
LaunchCount=2  WarmupCount=10  

```
| Method | Size       | Extra         | Mean         | Error        | StdDev       | Median        | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |-------------:|-------------:|-------------:|--------------:|-------:|-------:|----------:|
| **Utf8**   | **Small_1**    | **None_Control**  |     **59.43 ns** |     **0.671 ns** |     **0.984 ns** |      **59.40 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |     54.85 ns |     1.285 ns |     1.843 ns |      55.32 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |     **65.84 ns** |     **1.260 ns** |     **1.807 ns** |      **66.33 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |     64.15 ns |     0.802 ns |     1.200 ns |      64.25 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |     **66.22 ns** |     **0.486 ns** |     **0.665 ns** |      **66.30 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | EscapedString |     71.88 ns |     2.068 ns |     3.032 ns |      71.21 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **IntArray**      |     **67.42 ns** |     **0.447 ns** |     **0.627 ns** |      **67.48 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |     75.38 ns |     1.261 ns |     1.768 ns |      75.19 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |     **42.04 ns** |     **2.648 ns** |     **3.712 ns** |      **39.19 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | ObjectArray   |     42.26 ns |     1.405 ns |     2.015 ns |      43.06 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **NestedObject**  |     **81.34 ns** |     **2.073 ns** |     **3.038 ns** |      **82.00 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |     75.54 ns |     1.358 ns |     1.903 ns |      74.99 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  | **74,528.96 ns** |   **932.117 ns** | **1,395.149 ns** |  **74,289.35 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  | 69,089.52 ns |   692.159 ns | 1,014.557 ns |  69,345.02 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        | **82,467.09 ns** | **1,098.725 ns** | **1,610.497 ns** |  **82,097.42 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        | 79,830.72 ns |   721.614 ns | 1,080.077 ns |  79,874.15 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** | **79,071.65 ns** | **1,248.846 ns** | **1,709.435 ns** |  **79,043.16 ns** | **4.3945** | **0.6104** |   **56600 B** |
| String | Large_1000 | EscapedString | 83,132.67 ns | 2,164.196 ns | 2,962.377 ns |  82,872.96 ns | 4.3945 | 0.6104 |   56600 B |
| **Utf8**   | **Large_1000** | **IntArray**      | **84,725.77 ns** |   **906.138 ns** | **1,240.332 ns** |  **84,661.29 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      | 79,984.81 ns | 1,431.445 ns | 2,142.519 ns |  80,366.76 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   |     **63.66 ns** |     **1.228 ns** |     **1.761 ns** |      **63.69 ns** | **0.0101** |      **-** |     **128 B** |
| String | Large_1000 | ObjectArray   |     66.75 ns |     0.699 ns |     1.025 ns |      66.43 ns | 0.0101 |      - |     128 B |
| **Utf8**   | **Large_1000** | **NestedObject**  | **95,136.95 ns** | **2,699.171 ns** | **3,871.071 ns** |  **94,558.61 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  | 98,750.43 ns | 4,917.596 ns | 7,208.148 ns | 104,097.78 ns | 8.9111 | 2.1973 |  112520 B |
