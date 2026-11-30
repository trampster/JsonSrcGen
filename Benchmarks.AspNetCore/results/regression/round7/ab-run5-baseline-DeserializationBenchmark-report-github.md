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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     110.2 ns |     1.62 ns |     2.33 ns |   0.44 ns |     100.9 ns |     109.5 ns |     110.1 ns |     111.0 ns |     115.0 ns | 9,076,680.8 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,707.2 ns |    87.89 ns |   128.83 ns |  23.92 ns |  10,435.9 ns |  10,612.6 ns |  10,722.4 ns |  10,791.2 ns |  10,982.4 ns |    93,395.0 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 119,318.1 ns | 1,188.42 ns | 1,704.40 ns | 322.10 ns | 116,071.2 ns | 118,177.3 ns | 119,666.9 ns | 120,531.8 ns | 121,966.7 ns |     8,381.0 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     120.4 ns |     0.88 ns |     1.29 ns |   0.24 ns |     118.5 ns |     119.0 ns |     120.0 ns |     121.6 ns |     122.7 ns | 8,305,973.7 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,278.8 ns |   180.17 ns |   264.09 ns |  49.04 ns |  10,624.1 ns |  11,117.0 ns |  11,246.4 ns |  11,398.9 ns |  11,945.9 ns |    88,661.6 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 123,299.6 ns | 1,624.24 ns | 2,380.79 ns | 442.10 ns | 114,122.4 ns | 123,312.3 ns | 123,733.9 ns | 124,507.0 ns | 126,327.4 ns |     8,110.3 | 7.3242 | 0.8545 |   92048 B |
