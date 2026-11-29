```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method            | Size       | Text     | Mean         | Error        | StdDev        | Median       | Allocated |
|------------------ |----------- |--------- |-------------:|-------------:|--------------:|-------------:|----------:|
| **ToJsonUtf8_Steady** | **Small_1**    | **Ascii**    |     **373.9 ns** |     **31.98 ns** |      **47.87 ns** |     **395.6 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Small_1**    | **Cyrillic** |     **620.9 ns** |     **23.34 ns** |      **34.93 ns** |     **640.2 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Ascii**    | **562,529.3 ns** | **38,119.42 ns** |  **57,055.36 ns** | **589,960.6 ns** |         **-** |
| **ToJsonUtf8_Steady** | **Large_1000** | **Cyrillic** | **673,826.2 ns** | **99,951.14 ns** | **149,602.18 ns** | **757,463.4 ns** |         **-** |
