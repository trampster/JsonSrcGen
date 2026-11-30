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
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      83.76 ns |     5.503 ns |     7.714 ns |   1.485 ns |      51.12 ns |      84.47 ns |      85.21 ns |      86.85 ns |      88.85 ns | 11,939,360.6 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,849.81 ns |    97.307 ns |   145.645 ns |  26.591 ns |   6,702.45 ns |   6,761.82 ns |   6,790.28 ns |   6,889.82 ns |   7,253.28 ns |    145,989.6 |  0.5455 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  84,063.11 ns | 1,546.995 ns | 2,267.565 ns | 421.076 ns |  72,997.35 ns |  83,732.86 ns |  84,171.73 ns |  84,939.97 ns |  86,288.87 ns |     11,895.8 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |            |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      64.07 ns |     2.238 ns |     3.210 ns |   0.607 ns |      52.77 ns |      64.43 ns |      64.95 ns |      65.23 ns |      66.76 ns | 15,608,401.8 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   6,055.40 ns |    91.879 ns |   134.675 ns |  25.008 ns |   5,624.90 ns |   5,953.25 ns |   6,069.96 ns |   6,152.54 ns |   6,230.97 ns |    165,141.7 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 201,325.51 ns | 3,112.718 ns | 4,658.971 ns | 850.608 ns | 183,182.30 ns | 199,639.31 ns | 201,942.20 ns | 203,978.18 ns | 209,461.38 ns |      4,967.1 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
