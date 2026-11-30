```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                | CollectionSize | Mean          | Error        | StdDev       | StdErr       | Min           | Q1            | Median        | Q3            | Max           | Op/s         | Gen0    | Gen1    | Gen2    | Allocated |
|----------------- |-------------------------- |--------------- |--------------:|-------------:|-------------:|-------------:|--------------:|--------------:|--------------:|--------------:|--------------:|-------------:|--------:|--------:|--------:|----------:|
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      83.03 ns |     1.216 ns |     1.820 ns |     0.332 ns |      74.21 ns |      82.73 ns |      83.40 ns |      83.87 ns |      84.61 ns | 12,043,997.9 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,591.18 ns |    56.703 ns |    84.870 ns |    15.495 ns |   6,267.00 ns |   6,567.30 ns |   6,603.02 ns |   6,640.07 ns |   6,720.00 ns |    151,717.9 |  0.5455 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  82,692.14 ns |   450.687 ns |   631.800 ns |   121.590 ns |  81,524.19 ns |  82,227.03 ns |  82,585.58 ns |  83,223.05 ns |  84,012.39 ns |     12,093.0 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      63.50 ns |     1.307 ns |     1.915 ns |     0.356 ns |      56.31 ns |      62.78 ns |      63.54 ns |      64.52 ns |      67.45 ns | 15,747,496.7 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   5,913.84 ns |    98.125 ns |   137.558 ns |    26.473 ns |   5,525.82 ns |   5,849.14 ns |   5,906.30 ns |   6,009.76 ns |   6,123.27 ns |    169,094.9 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 212,443.41 ns | 5,312.732 ns | 7,951.848 ns | 1,451.802 ns | 195,891.46 ns | 205,525.10 ns | 213,123.78 ns | 218,800.35 ns | 226,243.70 ns |      4,707.1 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
