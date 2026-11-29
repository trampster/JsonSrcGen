```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2
WarmupCount=10

```
| Method                       | Payload         | Mean         | Error       | StdDev      | Median       | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|----------------------------- |---------------- |-------------:|------------:|------------:|-------------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Shipped_FixedReader_CopyPath** | **Small_1Item**     |     **980.0 ns** |    **127.7 ns** |    **187.3 ns** |   **1,079.3 ns** |  **1.05** |    **0.32** |  **0.0181** |      **-** |     **232 B** |        **1.00** |
| Shipped_FixedReader_ZeroCopy | Small_1Item     |     738.3 ns |    123.9 ns |    181.7 ns |     729.0 ns |  0.79 |    0.27 |  0.0181 |      - |     232 B |        1.00 |
|                              |                 |              |             |             |              |       |         |         |        |           |             |
| **Shipped_FixedReader_CopyPath** | **Large_1000Items** | **351,223.0 ns** | **27,460.5 ns** | **41,101.6 ns** | **362,696.3 ns** |  **1.02** |    **0.19** | **11.4746** | **3.6621** |  **144704 B** |        **1.00** |
| Shipped_FixedReader_ZeroCopy | Large_1000Items | 325,567.9 ns | 37,610.4 ns | 56,293.5 ns | 348,033.4 ns |  0.94 |    0.21 | 11.4746 | 3.6621 |  144704 B |        1.00 |
