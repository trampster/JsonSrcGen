```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean          | Error        | StdDev       | StdErr     | Min          | Q1            | Median        | Q3            | Max           | Op/s         | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |--------------:|-------------:|-------------:|-----------:|-------------:|--------------:|--------------:|--------------:|--------------:|-------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |      91.59 ns |     4.224 ns |     5.922 ns |   1.140 ns |     62.34 ns |      91.86 ns |      92.69 ns |      93.11 ns |      94.90 ns | 10,917,892.0 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |   9,333.31 ns |   310.056 ns |   434.655 ns |  83.649 ns |  7,409.62 ns |   9,283.96 ns |   9,317.36 ns |   9,563.17 ns |   9,826.56 ns |    107,143.1 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 104,126.96 ns | 1,947.923 ns | 2,793.653 ns | 527.951 ns | 94,301.33 ns | 102,694.41 ns | 104,951.37 ns | 105,642.92 ns | 109,225.01 ns |      9,603.7 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |               |              |              |            |              |               |               |               |               |              |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     100.45 ns |     2.272 ns |     3.330 ns |   0.618 ns |     85.33 ns |     100.42 ns |     100.77 ns |     101.83 ns |     104.40 ns |  9,955,394.4 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |   9,913.69 ns |   191.969 ns |   262.769 ns |  51.533 ns |  9,421.59 ns |   9,681.31 ns |  10,021.22 ns |  10,141.83 ns |  10,335.36 ns |    100,870.6 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 103,942.12 ns | 2,177.930 ns | 3,192.382 ns | 592.810 ns | 95,530.74 ns | 101,416.43 ns | 103,671.37 ns | 106,816.67 ns | 108,608.26 ns |      9,620.7 | 7.3242 | 0.8545 |   92048 B |
