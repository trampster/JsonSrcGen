```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2
WarmupCount=10

```
| Method                  | Payload         | Chunked | Mean       | Error     | StdDev    | Gen0    | Gen1    | Gen2    | Allocated |
|------------------------ |---------------- |-------- |-----------:|----------:|----------:|--------:|--------:|--------:|----------:|
| **Hand_Read_Hand_Write**    | **Small_1Item**     | **False**   |   **274.4 μs** |  **38.74 μs** |  **57.99 μs** |  **0.4883** |       **-** |       **-** |   **7.16 KB** |
| Hand_Read_Shipped_Write | Small_1Item     | False   |   156.0 μs |  24.54 μs |  35.98 μs |  0.4883 |       - |       - |   6.94 KB |
| **Hand_Read_Hand_Write**    | **Small_1Item**     | **True**    |   **128.5 μs** |   **8.01 μs** |  **11.75 μs** |  **0.4883** |       **-** |       **-** |   **8.25 KB** |
| Hand_Read_Shipped_Write | Small_1Item     | True    |   177.3 μs |  44.80 μs |  62.81 μs |  0.4883 |       - |       - |   8.07 KB |
| **Hand_Read_Hand_Write**    | **Large_1000Items** | **False**   | **3,844.4 μs** | **551.35 μs** | **825.24 μs** | **70.3125** | **58.5938** | **58.5938** | **488.92 KB** |
| Hand_Read_Shipped_Write | Large_1000Items | False   | 1,161.6 μs |  76.48 μs | 109.69 μs | 42.9688 | 35.1563 | 31.2500 |  375.9 KB |
| **Hand_Read_Hand_Write**    | **Large_1000Items** | **True**    | **1,931.5 μs** | **177.90 μs** | **260.77 μs** | **58.5938** | **46.8750** | **46.8750** | **491.39 KB** |
| Hand_Read_Shipped_Write | Large_1000Items | True    |   980.4 μs |  35.81 μs |  52.49 μs | 48.8281 | 39.0625 | 37.1094 | 379.38 KB |
