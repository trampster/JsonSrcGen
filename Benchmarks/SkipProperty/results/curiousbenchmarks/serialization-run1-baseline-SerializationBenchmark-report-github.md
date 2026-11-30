```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                | CollectionSize | Mean          | Error         | StdDev        | StdErr       | Min           | Q1            | Median        | Q3            | Max           | Op/s         | Gen0    | Gen1    | Gen2    | Allocated |
|----------------- |-------------------------- |--------------- |--------------:|--------------:|--------------:|-------------:|--------------:|--------------:|--------------:|--------------:|--------------:|-------------:|--------:|--------:|--------:|----------:|
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      85.06 ns |      1.591 ns |      2.381 ns |     0.435 ns |      79.96 ns |      84.64 ns |      85.45 ns |      86.67 ns |      88.53 ns | 11,755,740.7 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,730.77 ns |    106.954 ns |    156.771 ns |    29.112 ns |   6,116.96 ns |   6,709.86 ns |   6,771.19 ns |   6,826.64 ns |   6,884.21 ns |    148,571.5 |  0.5417 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  83,939.76 ns |    468.390 ns |    671.751 ns |   126.949 ns |  82,665.92 ns |  83,428.52 ns |  83,850.01 ns |  84,294.02 ns |  85,465.25 ns |     11,913.3 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |               |               |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      63.96 ns |      1.447 ns |      2.028 ns |     0.390 ns |      56.45 ns |      63.10 ns |      64.46 ns |      65.47 ns |      66.77 ns | 15,635,742.5 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   6,050.03 ns |     91.171 ns |    130.754 ns |    24.710 ns |   5,780.60 ns |   5,949.28 ns |   6,072.05 ns |   6,155.15 ns |   6,267.45 ns |    165,288.4 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 212,528.27 ns | 10,039.114 ns | 13,741.653 ns | 2,694.960 ns | 183,356.34 ns | 201,712.08 ns | 210,809.22 ns | 222,674.18 ns | 238,401.12 ns |      4,705.3 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
