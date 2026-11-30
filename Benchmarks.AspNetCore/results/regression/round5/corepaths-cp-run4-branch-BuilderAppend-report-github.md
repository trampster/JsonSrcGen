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
| **Cold_AppendString** | **Small_1**    | **Ascii**    |   **1,015.36 ns** |    **18.226 ns** |    **26.716 ns** |  **0.2947** |  **0.0029** |       **-** |    **3704 B** |
| Cold_AppendSpan   | Small_1    | Ascii    |     974.52 ns |    18.990 ns |    27.235 ns |  0.2947 |  0.0029 |       - |    3704 B |
| Warm_AppendString | Small_1    | Ascii    |      13.98 ns |     0.251 ns |     0.376 ns |       - |       - |       - |         - |
| **Cold_AppendString** | **Small_1**    | **Cyrillic** |   **1,031.50 ns** |    **51.629 ns** |    **75.678 ns** |  **0.2975** |  **0.0029** |       **-** |    **3744 B** |
| Cold_AppendSpan   | Small_1    | Cyrillic |   1,050.68 ns |    29.448 ns |    41.282 ns |  0.2975 |  0.0029 |       - |    3744 B |
| Warm_AppendString | Small_1    | Cyrillic |      49.26 ns |     0.731 ns |     1.048 ns |       - |       - |       - |         - |
| **Cold_AppendString** | **Large_1000** | **Ascii**    |  **22,922.78 ns** |   **516.997 ns** |   **773.817 ns** |  **9.4299** |       **-** |       **-** |  **118520 B** |
| Cold_AppendSpan   | Large_1000 | Ascii    |  22,749.94 ns |   517.543 ns |   758.608 ns |  9.4299 |       - |       - |  118520 B |
| Warm_AppendString | Large_1000 | Ascii    |  12,311.91 ns |    76.153 ns |   106.756 ns |       - |       - |       - |         - |
| **Cold_AppendString** | **Large_1000** | **Cyrillic** | **127,381.80 ns** | **1,652.075 ns** | **2,421.590 ns** | **31.1279** | **31.1279** | **31.1279** |  **200410 B** |
| Cold_AppendSpan   | Large_1000 | Cyrillic | 128,927.50 ns | 1,939.609 ns | 2,843.054 ns | 31.1279 | 31.1279 | 31.1279 |  200410 B |
| Warm_AppendString | Large_1000 | Cyrillic |  47,257.72 ns | 1,180.948 ns | 1,767.587 ns |       - |       - |       - |         - |
