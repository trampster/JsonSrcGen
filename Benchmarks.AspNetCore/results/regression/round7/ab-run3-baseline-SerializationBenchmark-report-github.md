```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                | CollectionSize | Mean          | Error        | StdDev       | StdErr       | Median        | Min           | Q1            | Q3            | Max           | Op/s         | Gen0    | Gen1    | Gen2    | Allocated |
|----------------- |-------------------------- |--------------- |--------------:|-------------:|-------------:|-------------:|--------------:|--------------:|--------------:|--------------:|--------------:|-------------:|--------:|--------:|--------:|----------:|
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      83.16 ns |     1.605 ns |     2.302 ns |     0.435 ns |      83.69 ns |      75.74 ns |      83.07 ns |      84.28 ns |      85.35 ns | 12,024,620.3 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,739.43 ns |   120.050 ns |   175.968 ns |    32.676 ns |   6,757.14 ns |   5,938.99 ns |   6,718.08 ns |   6,827.58 ns |   6,931.80 ns |    148,380.6 |  0.5455 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  82,752.41 ns |   528.286 ns |   774.354 ns |   143.794 ns |  82,855.47 ns |  79,561.05 ns |  82,566.89 ns |  83,022.30 ns |  83,914.75 ns |     12,084.2 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      64.61 ns |     1.587 ns |     2.225 ns |     0.428 ns |      65.17 ns |      55.42 ns |      64.16 ns |      65.66 ns |      67.55 ns | 15,477,162.3 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   5,966.26 ns |   109.918 ns |   164.519 ns |    30.037 ns |   5,954.12 ns |   5,561.42 ns |   5,877.89 ns |   6,068.91 ns |   6,374.73 ns |    167,609.1 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 209,756.15 ns | 6,521.459 ns | 9,559.071 ns | 1,775.075 ns | 214,851.20 ns | 195,735.79 ns | 200,925.24 ns | 218,303.25 ns | 223,778.88 ns |      4,767.4 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
