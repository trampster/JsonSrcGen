```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  Affinity=00000000111111111111  IterationCount=15  
LaunchCount=2  WarmupCount=10  

```
| Method | Size       | Extra         | Mean          | Error         | StdDev        | Median        | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |--------------:|--------------:|--------------:|--------------:|-------:|-------:|----------:|
| **Utf8**   | **Small_1**    | **None_Control**  |      **56.55 ns** |      **0.615 ns** |      **0.882 ns** |      **56.82 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | None_Control  |      54.97 ns |      0.764 ns |      1.046 ns |      54.70 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **Scalar**        |      **63.86 ns** |      **0.541 ns** |      **0.793 ns** |      **63.69 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | Scalar        |      86.29 ns |     12.001 ns |     16.824 ns |      79.76 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **EscapedString** |     **109.05 ns** |      **5.643 ns** |      **8.447 ns** |     **110.46 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | EscapedString |     119.96 ns |      6.596 ns |      9.872 ns |     117.30 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **IntArray**      |     **105.45 ns** |      **7.817 ns** |     **11.700 ns** |     **107.48 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | IntArray      |      91.95 ns |     10.144 ns |     15.183 ns |     100.90 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Small_1**    | **ObjectArray**   |      **39.32 ns** |      **0.979 ns** |      **1.340 ns** |      **38.93 ns** |      **-** |      **-** |         **-** |
| String | Small_1    | ObjectArray   |      42.86 ns |      2.234 ns |      3.344 ns |      41.86 ns |      - |      - |         - |
| **Utf8**   | **Small_1**    | **NestedObject**  |     **124.87 ns** |     **14.849 ns** |     **21.297 ns** |     **134.79 ns** | **0.0038** |      **-** |      **48 B** |
| String | Small_1    | NestedObject  |     127.34 ns |      3.326 ns |      4.662 ns |     128.08 ns | 0.0038 |      - |      48 B |
| **Utf8**   | **Large_1000** | **None_Control**  | **113,003.84 ns** |  **1,721.656 ns** |  **2,523.582 ns** | **111,836.55 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | None_Control  | 110,842.75 ns |  2,696.918 ns |  4,036.621 ns | 111,426.84 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **Scalar**        | **131,856.57 ns** |  **3,403.718 ns** |  **4,989.126 ns** | **132,180.00 ns** | **8.7891** | **1.9531** |  **112520 B** |
| String | Large_1000 | Scalar        | 108,741.42 ns |  9,034.850 ns | 13,522.939 ns | 105,793.62 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **EscapedString** | **114,890.84 ns** | **11,821.659 ns** | **17,694.104 ns** | **116,484.95 ns** | **4.3945** | **0.4883** |   **56600 B** |
| String | Large_1000 | EscapedString |  93,831.05 ns |  2,459.514 ns |  3,447.896 ns |  92,832.51 ns | 4.3945 | 0.6104 |   56600 B |
| **Utf8**   | **Large_1000** | **IntArray**      |  **88,684.77 ns** |  **1,593.137 ns** |  **2,284.830 ns** |  **88,605.75 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | IntArray      |  98,196.98 ns | 15,388.363 ns | 22,556.064 ns |  84,798.93 ns | 8.9111 | 2.1973 |  112520 B |
| **Utf8**   | **Large_1000** | **ObjectArray**   |      **74.62 ns** |     **10.278 ns** |     **15.066 ns** |      **71.81 ns** | **0.0101** |      **-** |     **128 B** |
| String | Large_1000 | ObjectArray   |      80.00 ns |     10.636 ns |     15.920 ns |      72.85 ns | 0.0101 |      - |     128 B |
| **Utf8**   | **Large_1000** | **NestedObject**  |  **99,572.01 ns** |  **1,637.916 ns** |  **2,349.050 ns** |  **99,194.71 ns** | **8.9111** | **2.1973** |  **112520 B** |
| String | Large_1000 | NestedObject  | 101,736.88 ns |  1,723.442 ns |  2,416.025 ns | 101,362.52 ns | 8.9111 | 2.1973 |  112520 B |
