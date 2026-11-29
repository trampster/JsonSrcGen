```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                                 | Payload         | ContentLength | Mean         | Error       | StdDev       | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|--------------------------------------- |---------------- |-------------- |-------------:|------------:|-------------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Shipped_JsonSrcGenInputFormatter**       | **Small_1Item**     | **False**         |     **729.2 ns** |     **7.75 ns** |     **10.86 ns** |  **1.00** |    **0.02** |  **0.0610** |      **-** |     **776 B** |        **1.00** |
| Shipped_ValidateJson_True              | Small_1Item     | False         |     882.4 ns |     7.12 ns |     10.44 ns |  1.21 |    0.02 |  0.0610 |      - |     776 B |        1.00 |
| Shipped_ValidateJson_False             | Small_1Item     | False         |     723.5 ns |     6.27 ns |      8.99 ns |  0.99 |    0.02 |  0.0610 |      - |     776 B |        1.00 |
| Hand_StreamToContentLengthPooledBuffer | Small_1Item     | False         |     763.9 ns |    10.37 ns |     14.20 ns |  1.05 |    0.02 |  0.0610 |      - |     776 B |        1.00 |
| STJ_InputFormatter_Reflection          | Small_1Item     | False         |   1,584.4 ns |    20.89 ns |     28.60 ns |  2.17 |    0.05 |  0.0839 |      - |    1072 B |        1.38 |
| STJ_InputFormatter_SourceGen           | Small_1Item     | False         |   1,616.3 ns |    41.09 ns |     58.93 ns |  2.22 |    0.09 |  0.0839 |      - |    1072 B |        1.38 |
|                                        |                 |               |              |             |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Small_1Item**     | **True**          |     **796.9 ns** |    **10.20 ns** |     **14.63 ns** |  **1.00** |    **0.03** |  **0.0610** |      **-** |     **776 B** |        **1.00** |
| Shipped_ValidateJson_True              | Small_1Item     | True          |     943.4 ns |     5.44 ns |      7.81 ns |  1.18 |    0.02 |  0.0610 |      - |     776 B |        1.00 |
| Shipped_ValidateJson_False             | Small_1Item     | True          |     782.1 ns |    15.79 ns |     23.14 ns |  0.98 |    0.03 |  0.0610 |      - |     776 B |        1.00 |
| Hand_StreamToContentLengthPooledBuffer | Small_1Item     | True          |     719.6 ns |    22.44 ns |     33.59 ns |  0.90 |    0.04 |  0.0610 |      - |     776 B |        1.00 |
| STJ_InputFormatter_Reflection          | Small_1Item     | True          |   1,653.0 ns |    59.16 ns |     84.85 ns |  2.08 |    0.11 |  0.0839 |      - |    1072 B |        1.38 |
| STJ_InputFormatter_SourceGen           | Small_1Item     | True          |   1,582.7 ns |    17.10 ns |     23.97 ns |  1.99 |    0.05 |  0.0839 |      - |    1072 B |        1.38 |
|                                        |                 |               |              |             |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Large_1000Items** | **False**         | **204,297.1 ns** |   **734.83 ns** |  **1,005.85 ns** |  **1.00** |    **0.01** | **11.4746** | **4.1504** |  **145248 B** |        **1.00** |
| Shipped_ValidateJson_True              | Large_1000Items | False         | 328,927.0 ns | 3,578.61 ns |  5,016.71 ns |  1.61 |    0.03 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| Shipped_ValidateJson_False             | Large_1000Items | False         | 205,304.5 ns | 2,572.72 ns |  3,771.06 ns |  1.00 |    0.02 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| Hand_StreamToContentLengthPooledBuffer | Large_1000Items | False         | 203,753.1 ns |   814.56 ns |  1,141.91 ns |  1.00 |    0.01 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| STJ_InputFormatter_Reflection          | Large_1000Items | False         | 519,010.6 ns | 3,934.74 ns |  5,643.09 ns |  2.54 |    0.03 | 11.2305 | 4.8828 |  146743 B |        1.01 |
| STJ_InputFormatter_SourceGen           | Large_1000Items | False         | 513,217.0 ns | 5,475.19 ns |  8,025.47 ns |  2.51 |    0.04 | 11.2305 | 4.8828 |  146743 B |        1.01 |
|                                        |                 |               |              |             |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Large_1000Items** | **True**          | **201,302.9 ns** | **6,043.40 ns** |  **8,272.27 ns** |  **1.00** |    **0.06** | **11.4746** | **4.1504** |  **145248 B** |        **1.00** |
| Shipped_ValidateJson_True              | Large_1000Items | True          | 327,610.1 ns | 2,721.31 ns |  3,902.83 ns |  1.63 |    0.08 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| Shipped_ValidateJson_False             | Large_1000Items | True          | 198,818.6 ns | 1,523.39 ns |  2,232.96 ns |  0.99 |    0.05 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| Hand_StreamToContentLengthPooledBuffer | Large_1000Items | True          | 196,997.0 ns | 3,379.85 ns |  4,847.28 ns |  0.98 |    0.05 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| STJ_InputFormatter_Reflection          | Large_1000Items | True          | 516,311.0 ns | 5,026.22 ns |  7,046.06 ns |  2.57 |    0.12 | 11.2305 | 4.8828 |  146743 B |        1.01 |
| STJ_InputFormatter_SourceGen           | Large_1000Items | True          | 506,407.5 ns | 7,807.63 ns | 11,686.09 ns |  2.52 |    0.13 | 11.2305 | 4.8828 |  146743 B |        1.01 |
