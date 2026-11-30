```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean          | Error        | StdDev       | StdErr       | Median        | Min           | Q1            | Q3            | Max           | Op/s         | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |--------------:|-------------:|-------------:|-------------:|--------------:|--------------:|--------------:|--------------:|--------------:|-------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |      95.12 ns |     2.533 ns |     3.791 ns |     0.692 ns |      96.55 ns |      80.33 ns |      95.43 ns |      96.79 ns |      98.30 ns | 10,512,494.3 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,019.79 ns |   608.481 ns |   891.903 ns |   165.622 ns |   9,557.34 ns |   7,583.35 ns |   9,535.69 ns |  10,928.13 ns |  11,020.92 ns |     99,802.5 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 105,824.10 ns | 1,107.662 ns | 1,657.897 ns |   302.689 ns | 106,186.25 ns |  98,062.93 ns | 105,736.97 ns | 106,608.05 ns | 107,246.97 ns |      9,449.6 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |               |              |              |              |               |               |               |               |               |              |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     107.01 ns |     6.415 ns |     9.201 ns |     1.739 ns |     104.15 ns |      95.56 ns |      98.60 ns |     117.60 ns |     119.57 ns |  9,344,999.1 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |   9,945.69 ns |    38.692 ns |    57.912 ns |    10.573 ns |   9,962.97 ns |   9,784.95 ns |   9,940.69 ns |   9,974.63 ns |  10,017.00 ns |    100,546.1 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 110,903.09 ns | 5,274.465 ns | 7,894.571 ns | 1,441.345 ns | 107,093.40 ns | 104,018.71 ns | 105,489.77 ns | 110,026.54 ns | 126,775.60 ns |      9,016.9 | 7.3242 | 0.8545 |   92048 B |
