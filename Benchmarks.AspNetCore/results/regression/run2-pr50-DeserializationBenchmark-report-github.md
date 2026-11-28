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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     107.4 ns |     1.89 ns |     2.82 ns |   0.52 ns |      99.32 ns |     105.9 ns |     107.5 ns |     108.9 ns |     113.3 ns | 9,308,478.8 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,517.8 ns |   174.54 ns |   250.33 ns |  47.31 ns |  10,025.27 ns |  10,278.1 ns |  10,592.6 ns |  10,695.2 ns |  10,982.0 ns |    95,076.8 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 112,583.9 ns | 2,363.39 ns | 3,235.04 ns | 634.44 ns | 106,266.31 ns | 109,682.9 ns | 113,016.2 ns | 115,045.2 ns | 118,607.3 ns |     8,882.3 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     111.1 ns |     2.96 ns |     4.24 ns |   0.80 ns |     101.64 ns |     108.3 ns |     109.5 ns |     114.1 ns |     122.1 ns | 9,000,500.9 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,116.4 ns |   231.01 ns |   345.76 ns |  63.13 ns |   9,791.70 ns |  10,923.3 ns |  11,156.8 ns |  11,363.0 ns |  11,541.6 ns |    89,957.3 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 120,052.2 ns | 1,691.38 ns | 2,371.08 ns | 456.31 ns | 114,590.81 ns | 119,007.7 ns | 120,672.7 ns | 121,280.2 ns | 126,363.1 ns |     8,329.7 | 7.3242 | 0.8545 |   92048 B |
