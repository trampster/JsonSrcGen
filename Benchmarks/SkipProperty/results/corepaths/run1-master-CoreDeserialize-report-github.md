```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  Affinity=00000000111111111111  IterationCount=15  
LaunchCount=2  WarmupCount=10  

```
| Method | Size       | Extra         | Mean          | Error         | StdDev        | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |--------------:|--------------:|--------------:|-------:|-------:|----------:|
| **Utf8**   | **Small_1**    | **None_Control**  |      **56.88 ns** |      **1.626 ns** |      **2.280 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |      57.44 ns |      1.057 ns |      1.516 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |      **68.85 ns** |      **2.220 ns** |      **3.184 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |      64.97 ns |      0.450 ns |      0.645 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |      **69.10 ns** |      **2.188 ns** |      **3.275 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | EscapedString |      73.20 ns |      0.956 ns |      1.371 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **IntArray**      |      **66.18 ns** |      **1.352 ns** |      **1.939 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |      69.77 ns |      1.364 ns |      1.999 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |      **41.26 ns** |      **1.261 ns** |      **1.768 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | ObjectArray   |      41.83 ns |      0.939 ns |      1.406 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **NestedObject**  |      **80.26 ns** |      **0.719 ns** |      **1.031 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |      73.44 ns |      0.480 ns |      0.688 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  |  **73,666.85 ns** |    **896.172 ns** |  **1,341.348 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  |  68,986.43 ns |  1,483.438 ns |  2,127.503 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        |  **84,296.40 ns** |    **908.331 ns** |  **1,359.547 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | Scalar        | 115,391.58 ns | 10,647.505 ns | 15,936.686 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** |  **84,051.53 ns** |  **2,283.217 ns** |  **3,200.752 ns** | **4.3945** | **0.6104** |   **56600 B** |
| String | Large_1000 | EscapedString |  85,899.18 ns |    837.428 ns |  1,146.281 ns | 4.3945 | 0.6104 |   56600 B |
| **Utf8**   | **Large_1000** | **IntArray**      |  **85,270.44 ns** |    **691.750 ns** |    **992.087 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      |  82,886.88 ns |    860.549 ns |  1,288.029 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   |      **62.37 ns** |      **0.677 ns** |      **0.992 ns** | **0.0101** |      **-** |     **128 B** |
| String | Large_1000 | ObjectArray   |      68.19 ns |      0.919 ns |      1.257 ns | 0.0101 |      - |     128 B |
| **Utf8**   | **Large_1000** | **NestedObject**  |  **95,029.04 ns** |  **1,021.503 ns** |  **1,528.938 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  |  92,168.53 ns |  1,401.634 ns |  1,964.895 ns | 8.9111 | 2.1973 |  112520 B |
