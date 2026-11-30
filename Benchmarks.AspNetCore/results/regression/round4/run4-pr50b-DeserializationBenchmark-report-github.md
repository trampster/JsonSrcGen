```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error       | StdDev      | StdErr    | Min           | Q1           | Median       | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|------------:|------------:|----------:|--------------:|-------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     107.6 ns |     1.56 ns |     2.13 ns |   0.42 ns |      99.40 ns |     107.6 ns |     107.9 ns |     108.5 ns |     110.0 ns | 9,294,367.0 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,757.5 ns |   296.29 ns |   434.29 ns |  80.65 ns |   9,021.78 ns |  10,695.4 ns |  10,858.2 ns |  11,013.7 ns |  11,283.0 ns |    92,958.2 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 115,712.8 ns | 1,435.91 ns | 2,059.34 ns | 389.18 ns | 108,497.17 ns | 115,366.3 ns | 115,947.5 ns | 116,709.9 ns | 118,712.4 ns |     8,642.1 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     114.6 ns |     2.21 ns |     3.10 ns |   0.60 ns |     110.67 ns |     111.5 ns |     114.7 ns |     117.9 ns |     118.7 ns | 8,722,244.9 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,302.7 ns |   280.44 ns |   402.19 ns |  76.01 ns |   9,608.01 ns |  11,203.7 ns |  11,400.5 ns |  11,552.1 ns |  11,593.9 ns |    88,474.8 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 122,941.0 ns | 1,073.39 ns | 1,469.27 ns | 288.15 ns | 118,079.83 ns | 122,463.8 ns | 123,237.4 ns | 123,892.0 ns | 124,948.4 ns |     8,134.0 | 7.3242 | 0.8545 |   92048 B |
