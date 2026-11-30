```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method            | Size       | Text     | Mean         | Error        | StdDev       | Allocated |
|------------------ |----------- |--------- |-------------:|-------------:|-------------:|----------:|
| **ToJsonUtf8_Steady** | **Small_1**    | **Ascii**    |     **299.4 ns** |     **36.55 ns** |     **53.57 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Small_1**    | **Cyrillic** |     **499.7 ns** |     **57.44 ns** |     **82.37 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Ascii**    | **458,668.1 ns** | **60,960.44 ns** | **89,355.03 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Cyrillic** | **602,067.2 ns** | **63,914.40 ns** | **95,664.07 ns** |         **-** |
