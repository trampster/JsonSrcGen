```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                                 | Payload         | ContentLength | Mean         | Error        | StdDev       | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|--------------------------------------- |---------------- |-------------- |-------------:|-------------:|-------------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Shipped_JsonSrcGenInputFormatter**       | **Small_1Item**     | **False**         |     **727.7 ns** |      **4.91 ns** |      **6.88 ns** |  **1.00** |    **0.01** |  **0.0610** |      **-** |     **776 B** |        **1.00** |
| Shipped_ValidateJson_True              | Small_1Item     | False         |     885.3 ns |     19.51 ns |     27.35 ns |  1.22 |    0.04 |  0.0610 |      - |     776 B |        1.00 |
| Shipped_ValidateJson_False             | Small_1Item     | False         |     739.3 ns |      7.33 ns |     10.04 ns |  1.02 |    0.02 |  0.0610 |      - |     776 B |        1.00 |
| Hand_StreamToContentLengthPooledBuffer | Small_1Item     | False         |     770.6 ns |     10.18 ns |     14.61 ns |  1.06 |    0.02 |  0.0610 |      - |     776 B |        1.00 |
| STJ_InputFormatter_Reflection          | Small_1Item     | False         |   1,623.9 ns |     34.91 ns |     51.18 ns |  2.23 |    0.07 |  0.0839 |      - |    1072 B |        1.38 |
| STJ_InputFormatter_SourceGen           | Small_1Item     | False         |   1,625.9 ns |     27.36 ns |     37.45 ns |  2.23 |    0.05 |  0.0839 |      - |    1072 B |        1.38 |
|                                        |                 |               |              |              |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Small_1Item**     | **True**          |     **799.4 ns** |      **7.79 ns** |     **11.17 ns** |  **1.00** |    **0.02** |  **0.0610** |      **-** |     **776 B** |        **1.00** |
| Shipped_ValidateJson_True              | Small_1Item     | True          |     927.4 ns |     13.44 ns |     19.27 ns |  1.16 |    0.03 |  0.0610 |      - |     776 B |        1.00 |
| Shipped_ValidateJson_False             | Small_1Item     | True          |     783.4 ns |     10.75 ns |     15.42 ns |  0.98 |    0.02 |  0.0610 |      - |     776 B |        1.00 |
| Hand_StreamToContentLengthPooledBuffer | Small_1Item     | True          |     709.5 ns |      8.02 ns |     12.00 ns |  0.89 |    0.02 |  0.0610 |      - |     776 B |        1.00 |
| STJ_InputFormatter_Reflection          | Small_1Item     | True          |   1,578.2 ns |     52.69 ns |     72.13 ns |  1.97 |    0.09 |  0.0839 |      - |    1072 B |        1.38 |
| STJ_InputFormatter_SourceGen           | Small_1Item     | True          |   1,545.7 ns |     79.55 ns |    108.89 ns |  1.93 |    0.14 |  0.0839 |      - |    1072 B |        1.38 |
|                                        |                 |               |              |              |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Large_1000Items** | **False**         | **206,220.3 ns** |  **4,130.91 ns** |  **6,055.03 ns** |  **1.00** |    **0.04** | **11.4746** | **4.1504** |  **145248 B** |        **1.00** |
| Shipped_ValidateJson_True              | Large_1000Items | False         | 345,127.9 ns |  2,215.55 ns |  3,105.89 ns |  1.68 |    0.05 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| Shipped_ValidateJson_False             | Large_1000Items | False         | 210,286.0 ns |  2,337.58 ns |  3,199.70 ns |  1.02 |    0.03 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| Hand_StreamToContentLengthPooledBuffer | Large_1000Items | False         | 203,106.7 ns |  6,431.36 ns |  9,626.16 ns |  0.99 |    0.05 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| STJ_InputFormatter_Reflection          | Large_1000Items | False         | 516,080.9 ns |  9,837.59 ns | 13,790.93 ns |  2.50 |    0.10 | 11.2305 | 4.8828 |  146743 B |        1.01 |
| STJ_InputFormatter_SourceGen           | Large_1000Items | False         | 540,390.9 ns | 24,550.48 ns | 35,209.57 ns |  2.62 |    0.19 | 11.2305 | 4.8828 |  146743 B |        1.01 |
|                                        |                 |               |              |              |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Large_1000Items** | **True**          | **204,833.1 ns** |  **3,889.13 ns** |  **5,452.01 ns** |  **1.00** |    **0.04** | **11.4746** | **4.1504** |  **145248 B** |        **1.00** |
| Shipped_ValidateJson_True              | Large_1000Items | True          | 341,432.0 ns |  3,579.69 ns |  5,357.91 ns |  1.67 |    0.05 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| Shipped_ValidateJson_False             | Large_1000Items | True          | 203,418.5 ns |  3,855.84 ns |  5,529.93 ns |  0.99 |    0.04 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| Hand_StreamToContentLengthPooledBuffer | Large_1000Items | True          | 195,768.7 ns |  2,350.32 ns |  3,370.76 ns |  0.96 |    0.03 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| STJ_InputFormatter_Reflection          | Large_1000Items | True          | 519,413.3 ns |  4,381.45 ns |  6,283.75 ns |  2.54 |    0.08 | 11.2305 | 4.8828 |  146743 B |        1.01 |
| STJ_InputFormatter_SourceGen           | Large_1000Items | True          | 508,273.9 ns |  6,554.65 ns |  9,400.48 ns |  2.48 |    0.08 | 11.2305 | 4.8828 |  146743 B |        1.01 |
