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
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      82.94 ns |     2.096 ns |     3.073 ns |     0.571 ns |      70.25 ns |      83.22 ns |      83.63 ns |      84.21 ns |      85.74 ns | 12,057,521.6 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,692.81 ns |    46.435 ns |    66.595 ns |    12.585 ns |   6,567.31 ns |   6,646.04 ns |   6,698.61 ns |   6,729.82 ns |   6,833.71 ns |    149,414.1 |  0.5417 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  81,931.01 ns | 1,250.180 ns | 1,871.211 ns |   341.635 ns |  75,361.67 ns |  81,518.21 ns |  82,260.28 ns |  83,010.68 ns |  84,578.85 ns |     12,205.4 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      63.56 ns |     1.315 ns |     1.755 ns |     0.351 ns |      58.21 ns |      63.92 ns |      64.10 ns |      64.31 ns |      65.21 ns | 15,732,223.3 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   5,919.35 ns |   116.342 ns |   166.854 ns |    31.532 ns |   5,456.44 ns |   5,897.49 ns |   5,953.89 ns |   6,028.16 ns |   6,102.74 ns |    168,937.5 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 208,223.46 ns | 6,218.960 ns | 9,115.672 ns | 1,692.738 ns | 195,409.30 ns | 199,232.91 ns | 204,273.14 ns | 216,771.29 ns | 220,997.88 ns |      4,802.5 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
