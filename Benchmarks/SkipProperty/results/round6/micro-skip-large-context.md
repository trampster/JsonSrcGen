```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=10  LaunchCount=2  
WarmupCount=5  

```
| Method     | In           | Mean      | Error     | StdDev     | Ratio | RatioSD |
|----------- |------------- |----------:|----------:|-----------:|------:|--------:|
| **CharMaster** | **Scalar**       |  **6.476 μs** | **0.1613 μs** |  **0.1793 μs** |  **1.00** |    **0.04** |
| CharB      | Scalar       |  6.139 μs | 0.0537 μs |  0.0528 μs |  0.95 |    0.03 |
| CharC      | Scalar       |  5.959 μs | 0.1266 μs |  0.1458 μs |  0.92 |    0.03 |
| ByteMaster | Scalar       |  5.770 μs | 0.0534 μs |  0.0615 μs |  0.89 |    0.03 |
| ByteB      | Scalar       |  5.628 μs | 0.1010 μs |  0.1122 μs |  0.87 |    0.03 |
|            |              |           |           |            |       |         |
| **CharMaster** | **IntArray**     |  **3.542 μs** | **0.1337 μs** |  **0.1373 μs** |  **1.00** |    **0.05** |
| CharB      | IntArray     | 10.253 μs | 0.2221 μs |  0.2377 μs |  2.90 |    0.12 |
| CharC      | IntArray     | 11.965 μs | 0.7240 μs |  0.7746 μs |  3.38 |    0.25 |
| ByteMaster | IntArray     |  3.907 μs | 0.2447 μs |  0.2720 μs |  1.10 |    0.09 |
| ByteB      | IntArray     | 11.241 μs | 1.0811 μs |  1.1568 μs |  3.18 |    0.34 |
|            |              |           |           |            |       |         |
| **CharMaster** | **NestedObject** | **28.320 μs** | **4.5339 μs** |  **5.2212 μs** |  **1.03** |    **0.24** |
| CharB      | NestedObject | 39.422 μs | 9.6057 μs | 11.0620 μs |  1.43 |    0.44 |
| CharC      | NestedObject | 37.544 μs | 4.4635 μs |  5.1402 μs |  1.36 |    0.27 |
| ByteMaster | NestedObject | 29.445 μs | 1.4382 μs |  1.6563 μs |  1.07 |    0.16 |
| ByteB      | NestedObject | 28.302 μs | 2.4361 μs |  2.8054 μs |  1.03 |    0.18 |
