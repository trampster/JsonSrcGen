```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method     | Payload    | Mean         | Error        | StdDev       | Median       | Allocated |
|----------- |----------- |-------------:|-------------:|-------------:|-------------:|----------:|
| **ToJsonUtf8** | **Small_1**    |     **160.8 ns** |     **11.47 ns** |     **16.07 ns** |     **173.1 ns** |         **-** |
| **ToJsonUtf8** | **Large_1000** | **164,883.8 ns** | **11,452.95 ns** | **16,425.49 ns** | **175,787.4 ns** |         **-** |
