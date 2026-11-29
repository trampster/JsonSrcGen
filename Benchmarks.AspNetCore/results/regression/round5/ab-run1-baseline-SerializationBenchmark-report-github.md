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
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      83.09 ns |     1.241 ns |     1.779 ns |   0.336 ns |      76.19 ns |      82.34 ns |      83.04 ns |      84.10 ns |      85.63 ns | 12,035,592.5 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,705.67 ns |    73.510 ns |   107.750 ns |  20.009 ns |   6,435.41 ns |   6,654.05 ns |   6,717.09 ns |   6,768.25 ns |   6,902.21 ns |    149,127.5 |  0.5455 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  83,205.40 ns | 2,498.217 ns | 3,502.151 ns | 673.989 ns |  70,478.93 ns |  82,837.88 ns |  83,573.35 ns |  85,495.27 ns |  87,069.18 ns |     12,018.5 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |            |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      63.83 ns |     1.325 ns |     1.900 ns |   0.359 ns |      55.74 ns |      63.95 ns |      64.18 ns |      64.58 ns |      65.62 ns | 15,666,622.3 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   5,881.79 ns |   137.171 ns |   205.311 ns |  37.484 ns |   4,982.60 ns |   5,824.54 ns |   5,903.96 ns |   6,004.07 ns |   6,111.91 ns |    170,016.3 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 221,219.22 ns | 2,906.346 ns | 4,350.082 ns | 794.213 ns | 209,306.42 ns | 218,702.26 ns | 221,534.68 ns | 223,984.16 ns | 228,815.55 ns |      4,520.4 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
