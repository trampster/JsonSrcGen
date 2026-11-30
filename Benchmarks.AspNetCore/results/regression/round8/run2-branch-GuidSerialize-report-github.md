```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method     | Payload    | Mean         | Error       | StdDev      | Allocated |
|----------- |----------- |-------------:|------------:|------------:|----------:|
| **ToJsonUtf8** | **Small_1**    |     **147.4 ns** |     **3.76 ns** |     **5.27 ns** |         **-** |
| **ToJsonUtf8** | **Large_1000** | **150,434.2 ns** | **2,903.53 ns** | **4,255.96 ns** |         **-** |
