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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     109.8 ns |     0.75 ns |     0.99 ns |   0.20 ns |     108.1 ns |     109.0 ns |     109.9 ns |     110.4 ns |     112.2 ns | 9,106,972.3 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  11,231.7 ns |   170.74 ns |   239.35 ns |  46.06 ns |  10,647.7 ns |  11,072.5 ns |  11,207.8 ns |  11,456.8 ns |  11,562.3 ns |    89,033.9 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 122,887.4 ns |   742.65 ns | 1,065.09 ns | 201.28 ns | 119,845.8 ns | 122,276.3 ns | 122,751.0 ns | 123,639.1 ns | 125,032.5 ns |     8,137.5 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     116.9 ns |     2.35 ns |     3.38 ns |   0.64 ns |     109.7 ns |     114.1 ns |     116.2 ns |     120.0 ns |     121.1 ns | 8,551,212.6 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,444.0 ns |   116.74 ns |   167.42 ns |  31.64 ns |  11,098.9 ns |  11,332.8 ns |  11,417.3 ns |  11,579.6 ns |  11,735.4 ns |    87,381.9 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 125,368.4 ns | 2,311.05 ns | 3,459.07 ns | 631.54 ns | 118,424.7 ns | 122,901.7 ns | 125,485.5 ns | 128,168.8 ns | 130,906.8 ns |     7,976.5 | 7.3242 | 0.8545 |   92048 B |
