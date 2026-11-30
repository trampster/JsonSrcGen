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
| **String** | **Small_1**    | **None_Control**  |      **75.88 ns** |     **0.306 ns** |     **0.448 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **Scalar**        |      **95.96 ns** |     **1.374 ns** |     **1.971 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **EscapedString** |     **104.07 ns** |     **2.804 ns** |     **4.110 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **IntArray**      |      **96.39 ns** |     **5.149 ns** |     **7.547 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **ObjectArray**   |     **123.15 ns** |     **1.868 ns** |     **2.738 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Small_1**    | **NestedObject**  |     **117.21 ns** |     **5.043 ns** |     **7.233 ns** | **0.0038** |      **-** |      **48 B** |
| **String** | **Large_1000** | **None_Control**  |  **96,399.68 ns** | **1,366.659 ns** | **2,003.231 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **Scalar**        | **119,231.97 ns** |   **877.656 ns** | **1,313.635 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **EscapedString** | **122,954.90 ns** | **2,587.218 ns** | **3,872.426 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **IntArray**      | **119,487.05 ns** |   **722.787 ns** | **1,059.451 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **ObjectArray**   | **145,354.70 ns** |   **845.649 ns** | **1,212.805 ns** | **8.9111** | **2.1973** |  **112520 B** |
| **String** | **Large_1000** | **NestedObject**  | **139,238.22 ns** | **1,284.535 ns** | **1,922.632 ns** | **8.9111** | **2.1973** |  **112520 B** |
