```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method | Size       | Extra         | Mean          | Error         | StdDev        | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |--------------:|--------------:|--------------:|-------:|-------:|----------:|
| **String** | **Small_1**    | **None_Control**  |      **93.52 ns** |      **1.818 ns** |      **2.426 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **Scalar**        |     **148.63 ns** |     **24.411 ns** |     **36.538 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **EscapedString** |     **135.32 ns** |     **11.730 ns** |     **17.556 ns** |      **-** |      **-** |         **-** |
| **String** | **Small_1**    | **IntArray**      |     **121.28 ns** |      **4.023 ns** |      **5.896 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **ObjectArray**   |      **70.75 ns** |      **5.000 ns** |      **7.484 ns** |      **-** |      **-** |         **-** |
| **String** | **Small_1**    | **NestedObject**  |     **160.47 ns** |     **17.957 ns** |     **26.322 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Large_1000** | **None_Control**  | **134,386.05 ns** | **10,854.017 ns** | **16,245.783 ns** | **8.7891** | **1.9531** |  **112520 B** |
| **String** | **Large_1000** | **Scalar**        | **144,278.98 ns** |  **7,535.120 ns** | **11,044.882 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **EscapedString** | **142,065.97 ns** |  **3,837.267 ns** |  **5,252.495 ns** | **4.3945** | **0.6104** |   **56600 B** |
| **String** | **Large_1000** | **IntArray**      | **133,825.40 ns** |  **3,322.083 ns** |  **4,657.096 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **ObjectArray**   |     **105.28 ns** |      **2.316 ns** |      **3.322 ns** | **0.0101** |      **-** |     **128 B** |
| **String** | **Large_1000** | **NestedObject**  | **152,032.44 ns** |  **3,506.171 ns** |  **4,915.163 ns** | **8.9111** | **2.1973** |  **112520 B** |
