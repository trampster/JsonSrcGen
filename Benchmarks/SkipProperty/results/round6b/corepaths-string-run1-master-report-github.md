```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method | Size       | Extra         | Mean          | Error        | StdDev       | Gen0   | Gen1   | Allocated |
|------- |----------- |-------------- |--------------:|-------------:|-------------:|-------:|-------:|----------:|
| **String** | **Small_1**    | **None_Control**  |      **75.61 ns** |     **0.565 ns** |     **0.774 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **Scalar**        |      **92.45 ns** |     **4.206 ns** |     **5.896 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **EscapedString** |      **94.28 ns** |     **3.237 ns** |     **4.745 ns** |      **-** |      **-** |         **-** |
| **String** | **Small_1**    | **IntArray**      |     **100.52 ns** |     **4.506 ns** |     **6.462 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **ObjectArray**   |      **59.81 ns** |     **0.478 ns** |     **0.716 ns** |      **-** |      **-** |         **-** |
| **String** | **Small_1**    | **NestedObject**  |     **119.64 ns** |     **1.220 ns** |     **1.749 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Large_1000** | **None_Control**  |  **95,084.91 ns** | **2,109.137 ns** | **3,156.857 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **Scalar**        | **110,197.01 ns** | **1,449.406 ns** | **2,124.521 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **EscapedString** | **115,347.47 ns** | **3,574.937 ns** | **5,350.798 ns** | **4.3945** | **0.6104** |   **56600 B** |
| **String** | **Large_1000** | **IntArray**      | **110,584.67 ns** | **2,246.579 ns** | **3,221.977 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **ObjectArray**   |      **86.54 ns** |     **1.605 ns** |     **2.301 ns** | **0.0102** |      **-** |     **128 B** |
| **String** | **Large_1000** | **NestedObject**  | **129,453.43 ns** | **1,338.691 ns** | **2,003.690 ns** | **8.9111** | **2.1973** |  **112520 B** |
