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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     109.6 ns |     1.61 ns |     2.26 ns |   0.43 ns |     103.02 ns |     108.1 ns |     109.5 ns |     111.4 ns |     113.1 ns | 9,125,224.1 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,710.9 ns |   242.52 ns |   347.82 ns |  65.73 ns |   9,982.94 ns |  10,445.7 ns |  10,596.2 ns |  11,017.2 ns |  11,268.2 ns |    93,363.3 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 119,879.1 ns | 3,073.28 ns | 4,407.61 ns | 832.96 ns | 112,449.16 ns | 115,590.4 ns | 118,559.5 ns | 124,078.2 ns | 125,982.3 ns |     8,341.7 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     112.0 ns |     4.11 ns |     6.15 ns |   1.12 ns |      95.00 ns |     107.1 ns |     112.5 ns |     117.4 ns |     119.2 ns | 8,926,970.0 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,212.1 ns |   107.75 ns |   157.93 ns |  29.33 ns |  10,754.24 ns |  11,124.7 ns |  11,214.8 ns |  11,311.6 ns |  11,612.0 ns |    89,189.2 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 120,462.2 ns | 1,627.50 ns | 2,435.97 ns | 444.74 ns | 112,043.98 ns | 120,037.2 ns | 120,731.6 ns | 121,930.0 ns | 123,365.0 ns |     8,301.4 | 7.3242 | 0.8545 |   92048 B |
