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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |      95.41 ns |     1.226 ns |     1.834 ns |     0.335 ns |      96.01 ns |      88.98 ns |      95.15 ns |      96.37 ns |      97.09 ns | 10,481,361.9 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,341.68 ns |   460.989 ns |   689.987 ns |   125.974 ns |  10,610.13 ns |   9,328.72 ns |   9,747.37 ns |  10,891.65 ns |  11,359.21 ns |     96,696.1 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 108,069.94 ns |   816.847 ns | 1,222.619 ns |   223.219 ns | 108,465.74 ns | 104,049.27 ns | 108,112.52 ns | 108,796.50 ns | 109,188.50 ns |      9,253.3 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |               |              |              |              |               |               |               |               |               |              |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     112.48 ns |    10.951 ns |    15.351 ns |     2.954 ns |     100.11 ns |      93.28 ns |      99.08 ns |     129.02 ns |     131.21 ns |  8,890,642.6 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  10,167.74 ns |   155.546 ns |   232.813 ns |    42.506 ns |  10,108.21 ns |   9,583.35 ns |  10,074.16 ns |  10,373.47 ns |  10,395.96 ns |     98,350.2 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 117,333.68 ns | 5,172.382 ns | 7,741.778 ns | 1,413.449 ns | 116,268.84 ns | 108,300.30 ns | 109,912.72 ns | 124,890.71 ns | 126,310.77 ns |      8,522.7 | 7.3242 | 0.8545 |   92048 B |
