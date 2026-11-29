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
| **Shipped_JsonSrcGenInputFormatter**       | **Small_1Item**     | **False**         |     **735.8 ns** |     **12.68 ns** |     **18.59 ns** |  **1.00** |    **0.04** |  **0.0610** |      **-** |     **776 B** |        **1.00** |
| Shipped_ValidateJson_True              | Small_1Item     | False         |     877.3 ns |     26.94 ns |     40.32 ns |  1.19 |    0.06 |  0.0610 |      - |     776 B |        1.00 |
| Shipped_ValidateJson_False             | Small_1Item     | False         |     733.0 ns |      9.56 ns |     13.40 ns |  1.00 |    0.03 |  0.0610 |      - |     776 B |        1.00 |
| Hand_StreamToContentLengthPooledBuffer | Small_1Item     | False         |     763.2 ns |      8.80 ns |     12.61 ns |  1.04 |    0.03 |  0.0610 |      - |     776 B |        1.00 |
| STJ_InputFormatter_Reflection          | Small_1Item     | False         |   1,579.5 ns |     43.03 ns |     61.72 ns |  2.15 |    0.10 |  0.0839 |      - |    1072 B |        1.38 |
| STJ_InputFormatter_SourceGen           | Small_1Item     | False         |   1,548.5 ns |     75.07 ns |    100.22 ns |  2.11 |    0.14 |  0.0839 |      - |    1072 B |        1.38 |
|                                        |                 |               |              |              |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Small_1Item**     | **True**          |     **782.7 ns** |      **9.39 ns** |     **13.76 ns** |  **1.00** |    **0.02** |  **0.0610** |      **-** |     **776 B** |        **1.00** |
| Shipped_ValidateJson_True              | Small_1Item     | True          |     980.1 ns |     29.02 ns |     42.53 ns |  1.25 |    0.06 |  0.0610 |      - |     776 B |        1.00 |
| Shipped_ValidateJson_False             | Small_1Item     | True          |     800.8 ns |     12.20 ns |     17.50 ns |  1.02 |    0.03 |  0.0610 |      - |     776 B |        1.00 |
| Hand_StreamToContentLengthPooledBuffer | Small_1Item     | True          |     716.0 ns |     14.43 ns |     21.14 ns |  0.91 |    0.03 |  0.0610 |      - |     776 B |        1.00 |
| STJ_InputFormatter_Reflection          | Small_1Item     | True          |   1,584.7 ns |     24.99 ns |     34.21 ns |  2.03 |    0.06 |  0.0839 |      - |    1072 B |        1.38 |
| STJ_InputFormatter_SourceGen           | Small_1Item     | True          |   1,561.7 ns |     71.38 ns |    100.07 ns |  2.00 |    0.13 |  0.0839 |      - |    1072 B |        1.38 |
|                                        |                 |               |              |              |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Large_1000Items** | **False**         | **199,507.2 ns** |  **5,763.06 ns** |  **8,265.21 ns** |  **1.00** |    **0.06** | **11.4746** | **4.1504** |  **145248 B** |        **1.00** |
| Shipped_ValidateJson_True              | Large_1000Items | False         | 328,569.9 ns |  6,034.88 ns |  8,845.85 ns |  1.65 |    0.09 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| Shipped_ValidateJson_False             | Large_1000Items | False         | 203,165.5 ns |  3,659.50 ns |  5,248.35 ns |  1.02 |    0.05 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| Hand_StreamToContentLengthPooledBuffer | Large_1000Items | False         | 202,657.8 ns |  3,256.56 ns |  4,234.45 ns |  1.02 |    0.05 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| STJ_InputFormatter_Reflection          | Large_1000Items | False         | 526,554.4 ns |  6,393.89 ns |  9,169.93 ns |  2.64 |    0.13 | 11.2305 | 4.8828 |  146743 B |        1.01 |
| STJ_InputFormatter_SourceGen           | Large_1000Items | False         | 510,453.0 ns | 18,580.19 ns | 25,432.78 ns |  2.56 |    0.17 | 11.2305 | 4.8828 |  146743 B |        1.01 |
|                                        |                 |               |              |              |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Large_1000Items** | **True**          | **200,596.8 ns** |  **5,583.18 ns** |  **8,183.75 ns** |  **1.00** |    **0.06** | **11.4746** | **4.1504** |  **145248 B** |        **1.00** |
| Shipped_ValidateJson_True              | Large_1000Items | True          | 326,364.1 ns |  3,223.86 ns |  4,725.49 ns |  1.63 |    0.07 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| Shipped_ValidateJson_False             | Large_1000Items | True          | 198,955.4 ns |  3,369.13 ns |  4,938.42 ns |  0.99 |    0.05 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| Hand_StreamToContentLengthPooledBuffer | Large_1000Items | True          | 196,564.3 ns |  6,381.82 ns |  9,152.61 ns |  0.98 |    0.06 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| STJ_InputFormatter_Reflection          | Large_1000Items | True          | 511,719.5 ns | 13,655.65 ns | 20,016.28 ns |  2.56 |    0.15 | 11.2305 | 4.8828 |  146743 B |        1.01 |
| STJ_InputFormatter_SourceGen           | Large_1000Items | True          | 507,167.8 ns | 10,956.33 ns | 14,997.15 ns |  2.53 |    0.13 |  9.7656 | 3.9063 |  146743 B |        1.01 |
