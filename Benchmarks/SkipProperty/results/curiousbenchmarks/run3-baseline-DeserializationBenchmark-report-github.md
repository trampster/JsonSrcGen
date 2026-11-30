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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     110.9 ns |     1.34 ns |     2.01 ns |   0.37 ns |     106.77 ns |     109.6 ns |     110.7 ns |     112.4 ns |     115.1 ns | 9,020,203.1 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  11,023.4 ns |    93.26 ns |   124.51 ns |  24.90 ns |  10,762.17 ns |  10,949.2 ns |  11,000.3 ns |  11,075.4 ns |  11,386.8 ns |    90,716.3 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 118,960.6 ns |   968.23 ns | 1,388.61 ns | 262.42 ns | 116,633.69 ns | 117,802.0 ns | 118,900.7 ns | 120,083.6 ns | 121,192.4 ns |     8,406.1 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     119.2 ns |     4.45 ns |     6.52 ns |   1.21 ns |      91.41 ns |     120.3 ns |     120.9 ns |     121.7 ns |     123.1 ns | 8,390,969.2 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,361.3 ns |   172.78 ns |   253.26 ns |  47.03 ns |  10,209.43 ns |  11,280.6 ns |  11,390.9 ns |  11,479.3 ns |  11,688.7 ns |    88,018.1 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 128,360.8 ns | 2,019.93 ns | 2,896.92 ns | 547.47 ns | 121,694.17 ns | 126,392.3 ns | 128,392.0 ns | 129,589.5 ns | 134,562.7 ns |     7,790.5 | 7.3242 | 0.8545 |   92048 B |
