```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error     | StdDev      | StdErr    | Min          | Q1           | Median       | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|----------:|------------:|----------:|-------------:|-------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     110.4 ns |   1.39 ns |     2.03 ns |   0.38 ns |     105.8 ns |     109.0 ns |     110.1 ns |     110.9 ns |     115.5 ns | 9,059,595.5 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,923.9 ns | 133.12 ns |   195.13 ns |  36.23 ns |  10,284.9 ns |  10,877.9 ns |  10,942.9 ns |  11,050.3 ns |  11,230.5 ns |    91,542.7 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 117,991.2 ns | 623.92 ns |   894.80 ns | 169.10 ns | 116,127.6 ns | 117,445.8 ns | 118,057.2 ns | 118,656.7 ns | 119,646.0 ns |     8,475.2 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |           |             |           |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     116.0 ns |   2.28 ns |     3.26 ns |   0.62 ns |     107.3 ns |     114.0 ns |     115.7 ns |     119.0 ns |     120.0 ns | 8,622,460.9 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,572.7 ns | 107.74 ns |   154.51 ns |  29.20 ns |  11,236.1 ns |  11,481.0 ns |  11,624.6 ns |  11,688.0 ns |  11,769.7 ns |    86,410.4 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 124,377.6 ns | 884.68 ns | 1,181.02 ns | 236.20 ns | 121,065.9 ns | 123,863.6 ns | 124,454.5 ns | 124,967.9 ns | 126,358.2 ns |     8,040.0 | 7.3242 | 0.8545 |   92048 B |
