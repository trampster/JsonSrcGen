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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     112.4 ns |     2.26 ns |     3.17 ns |   0.61 ns |     108.0 ns |     110.1 ns |     111.8 ns |     113.0 ns |     120.3 ns | 8,900,746.0 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,566.3 ns |   287.95 ns |   422.08 ns |  78.38 ns |   8,896.0 ns |  10,434.3 ns |  10,619.6 ns |  10,877.6 ns |  10,996.6 ns |    94,640.7 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 117,257.6 ns | 2,187.94 ns | 3,274.80 ns | 597.89 ns | 106,285.8 ns | 115,555.6 ns | 117,759.0 ns | 119,709.0 ns | 121,695.4 ns |     8,528.2 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     120.6 ns |     4.57 ns |     6.56 ns |   1.24 ns |     104.9 ns |     115.2 ns |     120.6 ns |     126.5 ns |     129.3 ns | 8,294,769.8 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,140.5 ns |   188.49 ns |   276.29 ns |  51.31 ns |  10,130.9 ns |  10,993.7 ns |  11,189.1 ns |  11,310.7 ns |  11,559.0 ns |    89,762.3 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 120,764.1 ns | 1,156.96 ns | 1,659.28 ns | 313.57 ns | 117,996.4 ns | 119,799.4 ns | 120,237.8 ns | 121,718.1 ns | 124,970.5 ns |     8,280.6 | 7.3242 | 0.8545 |   92048 B |
