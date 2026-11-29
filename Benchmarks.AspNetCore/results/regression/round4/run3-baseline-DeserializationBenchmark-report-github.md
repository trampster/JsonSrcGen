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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     107.9 ns |     1.52 ns |     2.27 ns |   0.41 ns |     101.08 ns |     107.3 ns |     108.2 ns |     109.0 ns |     111.5 ns | 9,265,332.6 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,741.0 ns |   237.12 ns |   354.92 ns |  64.80 ns |   9,501.93 ns |  10,718.7 ns |  10,748.8 ns |  10,861.1 ns |  11,366.0 ns |    93,101.4 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 115,878.1 ns | 1,764.11 ns | 2,473.03 ns | 475.94 ns | 104,445.63 ns | 115,632.2 ns | 116,225.1 ns | 116,864.5 ns | 119,079.7 ns |     8,629.8 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     116.2 ns |     4.40 ns |     6.31 ns |   1.19 ns |      89.27 ns |     117.3 ns |     117.8 ns |     118.3 ns |     124.5 ns | 8,602,278.7 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,395.8 ns |   325.30 ns |   476.82 ns |  88.54 ns |   9,782.53 ns |  11,126.6 ns |  11,552.3 ns |  11,749.4 ns |  11,917.3 ns |    87,751.5 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 122,491.3 ns | 1,061.74 ns | 1,522.71 ns | 287.77 ns | 119,291.82 ns | 121,463.4 ns | 122,384.7 ns | 123,262.3 ns | 125,640.4 ns |     8,163.8 | 7.3242 | 0.8545 |   92048 B |
