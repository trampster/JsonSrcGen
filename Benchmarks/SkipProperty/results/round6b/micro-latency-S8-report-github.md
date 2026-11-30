```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-XPHDOB : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

IterationCount=5  LaunchCount=4  WarmupCount=4  

```
| Method | In           | Mean       | Error     | StdDev     | Ratio | RatioSD |
|------- |------------- |-----------:|----------:|-----------:|------:|--------:|
| **Master** | **Scalar**       |   **5.535 μs** | **0.0189 μs** |  **0.0218 μs** |  **1.00** |    **0.01** |
| S1     | Scalar       |   6.403 μs | 0.0180 μs |  0.0207 μs |  1.16 |    0.01 |
| S8     | Scalar       |   4.988 μs | 0.2278 μs |  0.2437 μs |  0.90 |    0.04 |
|        |              |            |           |            |       |         |
| **Master** | **IntArray**     |   **3.352 μs** | **0.0020 μs** |  **0.0021 μs** |  **1.00** |    **0.00** |
| S1     | IntArray     |  12.848 μs | 0.1496 μs |  0.1723 μs |  3.83 |    0.05 |
| S8     | IntArray     |  11.146 μs | 0.1059 μs |  0.1219 μs |  3.33 |    0.04 |
|        |              |            |           |            |       |         |
| **Master** | **NestedObject** |  **22.364 μs** | **2.1637 μs** |  **2.4050 μs** |  **1.01** |    **0.15** |
| S1     | NestedObject |  25.444 μs | 0.0110 μs |  0.0118 μs |  1.15 |    0.12 |
| S8     | NestedObject |  27.487 μs | 1.7823 μs |  1.9810 μs |  1.24 |    0.15 |
|        |              |            |           |            |       |         |
| **Master** | **LongString**   | **313.125 μs** | **0.3274 μs** |  **0.3770 μs** |  **1.00** |    **0.00** |
| S1     | LongString   | 324.696 μs | 0.1142 μs |  0.1315 μs |  1.04 |    0.00 |
| S8     | LongString   | 320.775 μs | 9.4666 μs | 10.9017 μs |  1.02 |    0.03 |
