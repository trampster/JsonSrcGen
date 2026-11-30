```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method            | Size       | Text     | Mean          | Error        | StdDev       | Gen0    | Gen1    | Gen2    | Allocated |
|------------------ |----------- |--------- |--------------:|-------------:|-------------:|--------:|--------:|--------:|----------:|
| **Cold_AppendString** | **Small_1**    | **Ascii**    |     **996.48 ns** |    **21.733 ns** |    **32.529 ns** |  **0.2947** |  **0.0029** |       **-** |    **3704 B** |
| Cold_AppendSpan   | Small_1    | Ascii    |     987.97 ns |    27.998 ns |    39.249 ns |  0.2947 |  0.0029 |       - |    3704 B |
| Warm_AppendString | Small_1    | Ascii    |      13.88 ns |     0.430 ns |     0.630 ns |       - |       - |       - |         - |
| **Cold_AppendString** | **Small_1**    | **Cyrillic** |   **1,049.12 ns** |    **20.775 ns** |    **28.437 ns** |  **0.2975** |  **0.0029** |       **-** |    **3744 B** |
| Cold_AppendSpan   | Small_1    | Cyrillic |   1,081.63 ns |    20.194 ns |    30.226 ns |  0.2975 |  0.0029 |       - |    3744 B |
| Warm_AppendString | Small_1    | Cyrillic |      50.14 ns |     0.400 ns |     0.574 ns |       - |       - |       - |         - |
| **Cold_AppendString** | **Large_1000** | **Ascii**    |  **22,240.50 ns** |   **701.909 ns** | **1,006.657 ns** |  **9.4299** |       **-** |       **-** |  **118520 B** |
| Cold_AppendSpan   | Large_1000 | Ascii    |  23,188.15 ns |   642.641 ns |   961.874 ns |  9.4299 |       - |       - |  118520 B |
| Warm_AppendString | Large_1000 | Ascii    |  12,413.27 ns |   147.764 ns |   211.919 ns |       - |       - |       - |         - |
| **Cold_AppendString** | **Large_1000** | **Cyrillic** | **129,315.93 ns** | **1,483.541 ns** | **2,220.495 ns** | **31.1279** | **31.1279** | **31.1279** |  **200410 B** |
| Cold_AppendSpan   | Large_1000 | Cyrillic | 131,043.26 ns | 1,307.725 ns | 1,957.342 ns | 31.1279 | 31.1279 | 31.1279 |  200410 B |
| Warm_AppendString | Large_1000 | Cyrillic |  49,559.30 ns |   999.508 ns | 1,433.465 ns |       - |       - |       - |         - |
