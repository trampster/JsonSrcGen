```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error       | StdDev      | StdErr      | Min           | Q1           | Median       | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|------------:|------------:|------------:|--------------:|-------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     109.8 ns |     3.30 ns |     4.93 ns |     0.90 ns |      91.15 ns |     107.4 ns |     109.4 ns |     113.2 ns |     117.1 ns | 9,108,688.0 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,634.2 ns |   673.19 ns |   965.46 ns |   182.46 ns |   6,187.19 ns |  10,727.9 ns |  10,818.2 ns |  11,063.0 ns |  11,283.5 ns |    94,035.9 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 119,080.2 ns |   988.02 ns | 1,448.23 ns |   268.93 ns | 115,464.30 ns | 118,345.1 ns | 118,862.8 ns | 119,972.5 ns | 121,933.7 ns |     8,397.7 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |             |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     115.4 ns |     2.04 ns |     2.98 ns |     0.55 ns |     110.86 ns |     112.9 ns |     114.9 ns |     116.5 ns |     122.4 ns | 8,665,897.9 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,158.4 ns |    97.16 ns |   136.21 ns |    26.21 ns |  10,648.73 ns |  11,109.6 ns |  11,193.2 ns |  11,224.1 ns |  11,365.5 ns |    89,618.5 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 126,044.8 ns | 4,134.75 ns | 5,929.93 ns | 1,120.65 ns | 119,839.88 ns | 122,330.5 ns | 124,366.4 ns | 126,468.9 ns | 141,136.0 ns |     7,933.7 | 7.3242 | 0.8545 |   92048 B |
