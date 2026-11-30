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
| **Cold_AppendString** | **Small_1**    | **Ascii**    |    **986.49 ns** |  **30.900 ns** |  **45.293 ns** | **0.2947** | **0.0029** |    **3704 B** |
| Cold_AppendSpan   | Small_1    | Ascii    |    994.77 ns |  29.391 ns |  42.151 ns | 0.2947 | 0.0029 |    3704 B |
| Warm_AppendString | Small_1    | Ascii    |     13.81 ns |   0.185 ns |   0.271 ns |      - |      - |         - |
| **Cold_AppendString** | **Small_1**    | **Cyrillic** |           **NA** |         **NA** |         **NA** |     **NA** |     **NA** |        **NA** |
| Cold_AppendSpan   | Small_1    | Cyrillic |           NA |         NA |         NA |     NA |     NA |        NA |
| Warm_AppendString | Small_1    | Cyrillic |           NA |         NA |         NA |     NA |     NA |        NA |
| **Cold_AppendString** | **Large_1000** | **Ascii**    | **22,718.64 ns** | **376.033 ns** | **551.185 ns** | **9.4299** |      **-** |  **118520 B** |
| Cold_AppendSpan   | Large_1000 | Ascii    | 22,438.07 ns | 636.323 ns | 871.007 ns | 9.4299 |      - |  118520 B |
| Warm_AppendString | Large_1000 | Ascii    | 12,392.56 ns | 180.962 ns | 270.856 ns |      - |      - |         - |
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
