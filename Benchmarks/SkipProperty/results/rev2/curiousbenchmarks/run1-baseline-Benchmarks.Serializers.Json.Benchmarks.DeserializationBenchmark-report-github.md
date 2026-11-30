```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error        | StdDev       | StdErr      | Median       | Min          | Q1           | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|-------------:|-------------:|------------:|-------------:|-------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     128.1 ns |     15.39 ns |     20.54 ns |     4.11 ns |     120.6 ns |     105.6 ns |     112.0 ns |     149.8 ns |     169.8 ns | 7,805,406.7 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  13,923.6 ns |  2,623.89 ns |  3,927.32 ns |   717.03 ns |  11,589.0 ns |  10,784.5 ns |  11,233.2 ns |  17,134.7 ns |  22,223.6 ns |    71,820.3 | 0.7172 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 179,919.0 ns | 31,024.35 ns | 46,435.79 ns | 8,477.98 ns | 159,096.9 ns | 131,953.7 ns | 136,027.2 ns | 231,702.0 ns | 241,017.5 ns |     5,558.1 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |              |              |             |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     171.1 ns |     25.20 ns |     37.72 ns |     6.89 ns |     161.1 ns |     121.4 ns |     135.6 ns |     212.2 ns |     222.0 ns | 5,844,133.0 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  19,855.0 ns |  3,459.57 ns |  5,178.13 ns |   945.39 ns |  22,840.2 ns |  11,344.4 ns |  14,777.5 ns |  24,307.1 ns |  24,788.9 ns |    50,365.1 | 0.7172 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 223,152.6 ns | 14,406.45 ns | 21,116.80 ns | 3,921.29 ns | 229,199.8 ns | 166,173.2 ns | 209,236.5 ns | 241,411.5 ns | 252,633.2 ns |     4,481.2 | 7.3242 | 0.7324 |   92048 B |
