```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                | CollectionSize | Mean          | Error        | StdDev       | StdErr     | Min           | Q1            | Median        | Q3            | Max           | Op/s         | Gen0    | Gen1    | Gen2    | Allocated |
|----------------- |-------------------------- |--------------- |--------------:|-------------:|-------------:|-----------:|--------------:|--------------:|--------------:|--------------:|--------------:|-------------:|--------:|--------:|--------:|----------:|
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      82.09 ns |     3.494 ns |     5.121 ns |   0.951 ns |      66.30 ns |      82.20 ns |      83.78 ns |      84.64 ns |      86.31 ns | 12,182,163.8 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,692.80 ns |   103.442 ns |   145.011 ns |  27.907 ns |   6,188.61 ns |   6,628.20 ns |   6,702.13 ns |   6,776.64 ns |   6,946.74 ns |    149,414.4 |  0.5417 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  81,727.55 ns |   802.193 ns | 1,150.481 ns | 217.420 ns |  77,022.33 ns |  81,495.82 ns |  81,960.82 ns |  82,293.93 ns |  83,298.48 ns |     12,235.8 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |            |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      63.52 ns |     1.343 ns |     1.968 ns |   0.365 ns |      57.59 ns |      63.23 ns |      64.20 ns |      64.62 ns |      66.36 ns | 15,744,060.2 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   5,978.14 ns |   172.792 ns |   253.276 ns |  47.032 ns |   4,958.11 ns |   6,015.56 ns |   6,036.99 ns |   6,083.60 ns |   6,195.95 ns |    167,276.2 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 217,535.16 ns | 1,746.939 ns | 2,614.736 ns | 477.383 ns | 211,433.30 ns | 215,942.89 ns | 217,430.07 ns | 219,330.18 ns | 223,162.50 ns |      4,597.0 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
