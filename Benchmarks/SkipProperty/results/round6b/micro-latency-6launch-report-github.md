```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-HGGGLB : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

IterationCount=5  LaunchCount=6  WarmupCount=4  

```
| Method | In           | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD |
|------- |------------- |----------:|----------:|----------:|----------:|------:|--------:|
| **Master** | **Scalar**       |  **5.518 μs** | **0.0216 μs** | **0.0310 μs** |  **5.520 μs** |  **1.00** |    **0.01** |
| S1     | Scalar       |  6.393 μs | 0.0150 μs | 0.0224 μs |  6.393 μs |  1.16 |    0.01 |
| D5p    | Scalar       |  6.671 μs | 0.2737 μs | 0.4096 μs |  6.673 μs |  1.21 |    0.07 |
| D5q    | Scalar       |  6.794 μs | 0.0501 μs | 0.0750 μs |  6.843 μs |  1.23 |    0.02 |
|        |              |           |           |           |           |       |         |
| **Master** | **NestedObject** | **24.141 μs** | **1.3946 μs** | **2.0442 μs** | **25.025 μs** |  **1.01** |    **0.13** |
| S1     | NestedObject | 25.245 μs | 0.2017 μs | 0.2893 μs | 25.438 μs |  1.05 |    0.10 |
| D5p    | NestedObject | 31.607 μs | 2.2429 μs | 3.2167 μs | 33.691 μs |  1.32 |    0.18 |
| D5q    | NestedObject | 31.369 μs | 1.2891 μs | 1.9295 μs | 31.552 μs |  1.31 |    0.14 |
