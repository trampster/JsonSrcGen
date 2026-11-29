```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2
WarmupCount=10

```
| Method                                    | Payload         | Chunked | Mean       | Error     | StdDev    | Gen0    | Gen1    | Gen2    | Allocated |
|------------------------------------------ |---------------- |-------- |-----------:|----------:|----------:|--------:|--------:|--------:|----------:|
| **Shipped_Read_Hand_Write**                   | **Small_1Item**     | **False**   |   **112.7 μs** |   **4.69 μs** |   **6.42 μs** |  **0.4883** |       **-** |       **-** |   **7.12 KB** |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item     | False   |   113.7 μs |   5.98 μs |   8.76 μs |  0.4883 |       - |       - |   7.05 KB |
| **Shipped_Read_Hand_Write**                   | **Small_1Item**     | **True**    |   **119.7 μs** |   **6.05 μs** |   **9.06 μs** |  **0.4883** |       **-** |       **-** |   **8.23 KB** |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item     | True    |   121.4 μs |   8.10 μs |  11.87 μs |  0.4883 |       - |       - |   8.17 KB |
| **Shipped_Read_Hand_Write**                   | **Large_1000Items** | **False**   | **3,247.1 μs** | **442.15 μs** | **648.10 μs** | **62.5000** | **50.7813** | **50.7813** |  **488.9 KB** |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items | False   | 1,183.8 μs |  78.01 μs | 114.34 μs | 62.5000 | 50.7813 | 50.7813 | 488.97 KB |
| **Shipped_Read_Hand_Write**                   | **Large_1000Items** | **True**    | **1,924.5 μs** | **197.07 μs** | **288.86 μs** | **58.5938** | **46.8750** | **46.8750** | **491.15 KB** |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items | True    | 1,019.6 μs |  42.49 μs |  63.60 μs | 58.5938 | 50.7813 | 46.8750 | 492.27 KB |
