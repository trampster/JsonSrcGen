```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method            | Size       | Text     | Mean         | Error      | StdDev     | Gen0   | Gen1   | Allocated |
|------------------ |----------- |--------- |-------------:|-----------:|-----------:|-------:|-------:|----------:|
| **Cold_AppendString** | **Small_1**    | **Ascii**    |    **995.04 ns** |  **24.083 ns** |  **35.300 ns** | **0.2947** | **0.0029** |    **3704 B** |
| Cold_AppendSpan   | Small_1    | Ascii    |    984.08 ns |  26.808 ns |  38.448 ns | 0.2947 | 0.0029 |    3704 B |
| Warm_AppendString | Small_1    | Ascii    |     14.18 ns |   0.455 ns |   0.652 ns |      - |      - |         - |
| **Cold_AppendString** | **Small_1**    | **Cyrillic** |           **NA** |         **NA** |         **NA** |     **NA** |     **NA** |        **NA** |
| Cold_AppendSpan   | Small_1    | Cyrillic |           NA |         NA |         NA |     NA |     NA |        NA |
| Warm_AppendString | Small_1    | Cyrillic |           NA |         NA |         NA |     NA |     NA |        NA |
| **Cold_AppendString** | **Large_1000** | **Ascii**    | **22,817.13 ns** | **338.480 ns** | **485.437 ns** | **9.4299** |      **-** |  **118520 B** |
| Cold_AppendSpan   | Large_1000 | Ascii    | 22,856.23 ns | 494.547 ns | 709.265 ns | 9.4299 |      - |  118520 B |
| Warm_AppendString | Large_1000 | Ascii    | 12,331.33 ns | 380.550 ns | 545.773 ns |      - |      - |         - |
| **Cold_AppendString** | **Large_1000** | **Cyrillic** |           **NA** |         **NA** |         **NA** |     **NA** |     **NA** |        **NA** |
| Cold_AppendSpan   | Large_1000 | Cyrillic |           NA |         NA |         NA |     NA |     NA |        NA |
| Warm_AppendString | Large_1000 | Cyrillic |           NA |         NA |         NA |     NA |     NA |        NA |

Benchmarks with issues:
  BuilderAppend.Cold_AppendString: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Small_1, Text=Cyrillic]
  BuilderAppend.Cold_AppendSpan: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Small_1, Text=Cyrillic]
  BuilderAppend.Warm_AppendString: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Small_1, Text=Cyrillic]
  BuilderAppend.Cold_AppendString: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Large_1000, Text=Cyrillic]
  BuilderAppend.Cold_AppendSpan: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Large_1000, Text=Cyrillic]
  BuilderAppend.Warm_AppendString: MediumRun(IterationCount=15, LaunchCount=2, WarmupCount=10) [Size=Large_1000, Text=Cyrillic]
