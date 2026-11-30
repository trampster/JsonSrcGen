```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  Affinity=00000000111111111111  IterationCount=15  
LaunchCount=2  WarmupCount=10  

```
| Method | Size       | Extra         | Mean          | Error        | StdDev       | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |--------------:|-------------:|-------------:|-------:|-------:|----------:|
| **Utf8**   | **Small_1**    | **None_Control**  |      **56.91 ns** |     **0.756 ns** |     **1.084 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |      56.50 ns |     0.609 ns |     0.892 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |      **63.61 ns** |     **1.045 ns** |     **1.498 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |      70.55 ns |     1.316 ns |     1.845 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |      **79.41 ns** |     **0.925 ns** |     **1.327 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | EscapedString |      86.15 ns |     2.080 ns |     2.983 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **IntArray**      |      **70.77 ns** |     **1.835 ns** |     **2.573 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |      67.34 ns |     1.312 ns |     1.882 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |      **88.27 ns** |     **2.144 ns** |     **3.208 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | ObjectArray   |      81.41 ns |     1.346 ns |     1.931 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **NestedObject**  |      **77.69 ns** |     **0.986 ns** |     **1.415 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |      85.44 ns |     2.905 ns |     4.347 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  |  **74,800.33 ns** | **1,060.390 ns** | **1,554.306 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  |  67,698.83 ns |   689.805 ns | 1,011.108 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        |  **82,958.28 ns** |   **552.054 ns** |   **791.739 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        |  81,716.64 ns | 3,298.905 ns | 4,937.647 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** |  **97,765.20 ns** | **1,392.022 ns** | **2,083.513 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | EscapedString |  93,946.80 ns | 1,162.190 ns | 1,703.523 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **IntArray**      |  **86,509.00 ns** | **1,142.208 ns** | **1,638.120 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      |  81,730.82 ns |   888.908 ns | 1,302.949 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   | **103,430.55 ns** | **3,378.452 ns** | **4,845.276 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | ObjectArray   |  97,939.23 ns | 3,193.753 ns | 4,780.259 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **NestedObject**  |  **97,423.50 ns** |   **876.838 ns** | **1,285.258 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  |  89,356.51 ns | 1,447.646 ns | 2,029.398 ns | 8.9111 | 2.1973 |  112520 B |
