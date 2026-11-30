```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error       | StdDev      | StdErr    | Min          | Q1           | Median       | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|------------:|------------:|----------:|-------------:|-------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     108.6 ns |     0.83 ns |     1.22 ns |   0.23 ns |     106.6 ns |     107.6 ns |     108.2 ns |     109.6 ns |     110.6 ns | 9,209,548.4 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  11,063.5 ns |   170.65 ns |   233.59 ns |  45.81 ns |  10,262.7 ns |  11,028.4 ns |  11,115.7 ns |  11,205.2 ns |  11,289.3 ns |    90,387.3 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 120,976.4 ns | 1,192.07 ns | 1,747.33 ns | 324.47 ns | 113,260.8 ns | 120,732.8 ns | 121,253.4 ns | 121,738.4 ns | 123,300.5 ns |     8,266.1 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     121.7 ns |     2.95 ns |     4.42 ns |   0.81 ns |     102.5 ns |     120.1 ns |     121.6 ns |     124.8 ns |     126.4 ns | 8,215,006.2 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,311.9 ns |   193.95 ns |   271.89 ns |  52.33 ns |  10,446.9 ns |  11,290.2 ns |  11,362.0 ns |  11,402.8 ns |  11,794.4 ns |    88,402.3 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 125,818.2 ns | 1,190.28 ns | 1,707.07 ns | 322.61 ns | 120,983.3 ns | 124,738.9 ns | 125,930.5 ns | 127,059.4 ns | 128,933.7 ns |     7,948.0 | 7.3242 | 0.8545 |   92048 B |
