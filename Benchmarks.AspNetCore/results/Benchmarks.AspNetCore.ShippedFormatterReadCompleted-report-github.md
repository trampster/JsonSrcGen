```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                       | Payload         | Mean         | Error       | StdDev      | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|----------------------------- |---------------- |-------------:|------------:|------------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Shipped_FixedReader_CopyPath** | **Small_1Item**     |     **560.4 ns** |     **9.34 ns** |    **13.40 ns** |  **1.00** |    **0.03** |  **0.0181** |      **-** |     **232 B** |        **1.00** |
| Shipped_FixedReader_ZeroCopy | Small_1Item     |     501.5 ns |     8.16 ns |    12.21 ns |  0.90 |    0.03 |  0.0181 |      - |     232 B |        1.00 |
|                              |                 |              |             |             |       |         |         |        |           |             |
| **Shipped_FixedReader_CopyPath** | **Large_1000Items** | **191,339.6 ns** | **3,880.67 ns** | **5,688.24 ns** |  **1.00** |    **0.04** | **11.4746** | **3.6621** |  **144704 B** |        **1.00** |
| Shipped_FixedReader_ZeroCopy | Large_1000Items | 186,614.4 ns | 1,556.64 ns | 2,182.20 ns |  0.98 |    0.03 | 11.4746 | 3.9063 |  144704 B |        1.00 |
