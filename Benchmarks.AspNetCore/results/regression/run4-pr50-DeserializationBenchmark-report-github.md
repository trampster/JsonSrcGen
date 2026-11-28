```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean          | Error        | StdDev       | StdErr     | Min           | Q1            | Median        | Q3            | Max           | Op/s         | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |--------------:|-------------:|-------------:|-----------:|--------------:|--------------:|--------------:|--------------:|--------------:|-------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |      91.58 ns |     3.501 ns |     4.908 ns |   0.945 ns |      69.89 ns |      91.44 ns |      92.06 ns |      93.35 ns |      97.01 ns | 10,919,929.4 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |   9,436.38 ns |   187.815 ns |   281.113 ns |  51.324 ns |   9,031.59 ns |   9,214.01 ns |   9,393.25 ns |   9,530.08 ns |  10,065.81 ns |    105,972.8 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 101,844.79 ns | 1,050.514 ns | 1,539.830 ns | 285.939 ns |  98,169.73 ns | 100,809.46 ns | 101,883.45 ns | 103,016.47 ns | 104,418.81 ns |      9,818.9 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |               |              |              |            |               |               |               |               |               |              |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |      96.50 ns |     4.998 ns |     7.480 ns |   1.366 ns |      58.38 ns |      96.23 ns |      98.21 ns |      99.60 ns |     100.61 ns | 10,362,377.5 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  10,020.03 ns |   145.063 ns |   212.631 ns |  39.485 ns |   9,684.67 ns |   9,849.22 ns |  10,006.16 ns |  10,190.75 ns |  10,401.05 ns |     99,800.1 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 109,512.32 ns | 2,191.865 ns | 3,212.807 ns | 596.603 ns | 105,333.85 ns | 106,506.16 ns | 108,093.84 ns | 112,533.51 ns | 114,028.38 ns |      9,131.4 | 7.3242 | 0.8545 |   92048 B |
