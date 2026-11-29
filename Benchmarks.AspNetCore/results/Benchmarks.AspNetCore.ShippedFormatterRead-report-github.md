```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                                 | Payload         | ContentLength | Mean         | Error        | StdDev       | Median       | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|--------------------------------------- |---------------- |-------------- |-------------:|-------------:|-------------:|-------------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Shipped_JsonSrcGenInputFormatter**       | **Small_1Item**     | **False**         |     **887.0 ns** |    **105.05 ns** |    **147.26 ns** |     **785.0 ns** |  **1.02** |    **0.23** |  **0.0610** |      **-** |     **776 B** |        **1.00** |
| Hand_StreamToContentLengthPooledBuffer | Small_1Item     | False         |     875.2 ns |     70.86 ns |    103.87 ns |     809.5 ns |  1.01 |    0.19 |  0.0610 |      - |     776 B |        1.00 |
| STJ_InputFormatter_Reflection          | Small_1Item     | False         |   1,643.8 ns |     41.54 ns |     59.57 ns |   1,629.8 ns |  1.90 |    0.29 |  0.0839 |      - |    1072 B |        1.38 |
| STJ_InputFormatter_SourceGen           | Small_1Item     | False         |   1,595.4 ns |     22.49 ns |     32.96 ns |   1,590.0 ns |  1.84 |    0.28 |  0.0839 |      - |    1072 B |        1.38 |
|                                        |                 |               |              |              |              |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Small_1Item**     | **True**          |     **922.2 ns** |    **142.37 ns** |    **208.68 ns** |     **812.3 ns** |  **1.04** |    **0.29** |  **0.0610** |      **-** |     **776 B** |        **1.00** |
| Hand_StreamToContentLengthPooledBuffer | Small_1Item     | True          |     726.0 ns |     13.25 ns |     18.14 ns |     728.5 ns |  0.82 |    0.14 |  0.0610 |      - |     776 B |        1.00 |
| STJ_InputFormatter_Reflection          | Small_1Item     | True          |   1,658.4 ns |     21.37 ns |     30.65 ns |   1,661.3 ns |  1.87 |    0.31 |  0.0839 |      - |    1072 B |        1.38 |
| STJ_InputFormatter_SourceGen           | Small_1Item     | True          |   1,682.9 ns |     38.04 ns |     55.76 ns |   1,659.4 ns |  1.89 |    0.32 |  0.0839 |      - |    1072 B |        1.38 |
|                                        |                 |               |              |              |              |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Large_1000Items** | **False**         | **206,760.3 ns** |  **1,892.04 ns** |  **2,652.38 ns** | **206,010.3 ns** |  **1.00** |    **0.02** | **11.4746** | **4.1504** |  **145248 B** |        **1.00** |
| Hand_StreamToContentLengthPooledBuffer | Large_1000Items | False         | 207,508.7 ns |  2,575.07 ns |  3,609.89 ns | 206,571.6 ns |  1.00 |    0.02 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| STJ_InputFormatter_Reflection          | Large_1000Items | False         | 557,135.6 ns | 24,276.41 ns | 36,335.79 ns | 543,763.2 ns |  2.70 |    0.18 |  9.7656 | 3.9063 |  146743 B |        1.01 |
| STJ_InputFormatter_SourceGen           | Large_1000Items | False         | 520,994.0 ns |  7,228.87 ns | 10,819.83 ns | 521,943.9 ns |  2.52 |    0.06 | 11.2305 | 4.8828 |  146743 B |        1.01 |
|                                        |                 |               |              |              |              |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Large_1000Items** | **True**          | **200,385.6 ns** |  **4,479.80 ns** |  **6,280.05 ns** | **201,238.1 ns** |  **1.00** |    **0.05** | **11.4746** | **4.1504** |  **145248 B** |        **1.00** |
| Hand_StreamToContentLengthPooledBuffer | Large_1000Items | True          | 200,623.3 ns |  1,926.05 ns |  2,762.29 ns | 201,179.8 ns |  1.00 |    0.04 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| STJ_InputFormatter_Reflection          | Large_1000Items | True          | 527,881.7 ns |  5,930.00 ns |  8,504.63 ns | 528,866.0 ns |  2.64 |    0.10 | 11.2305 | 4.8828 |  146743 B |        1.01 |
| STJ_InputFormatter_SourceGen           | Large_1000Items | True          | 520,670.5 ns |  8,784.55 ns | 12,876.29 ns | 521,161.2 ns |  2.60 |    0.11 |  9.7656 | 3.9063 |  146743 B |        1.01 |
