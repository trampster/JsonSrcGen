```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error       | StdDev      | StdErr    | Min          | Q1            | Median       | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|------------:|------------:|----------:|-------------:|--------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     127.3 ns |     8.62 ns |    12.90 ns |   2.36 ns |    105.80 ns |     119.47 ns |     128.1 ns |     133.7 ns |     150.6 ns | 7,855,843.9 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  11,096.4 ns |   890.36 ns | 1,305.08 ns | 242.35 ns |  9,328.34 ns |  10,511.15 ns |  10,875.7 ns |  11,333.6 ns |  15,404.6 ns |    90,119.2 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 104,865.7 ns | 2,259.71 ns | 3,312.26 ns | 615.07 ns | 94,085.33 ns | 102,760.73 ns | 105,842.9 ns | 106,660.7 ns | 109,881.2 ns |     9,536.0 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |              |               |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     100.2 ns |     2.53 ns |     3.71 ns |   0.69 ns |     88.83 ns |      97.54 ns |     101.6 ns |     102.8 ns |     104.6 ns | 9,984,648.3 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |   9,858.4 ns |   129.32 ns |   189.55 ns |  35.20 ns |  9,458.35 ns |   9,715.36 ns |   9,883.5 ns |   9,985.3 ns |  10,241.6 ns |   101,436.6 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 108,363.0 ns | 2,310.57 ns | 3,386.80 ns | 628.91 ns | 95,767.33 ns | 107,285.64 ns | 108,447.7 ns | 109,605.0 ns | 116,370.2 ns |     9,228.2 | 7.3242 | 0.8545 |   92048 B |
