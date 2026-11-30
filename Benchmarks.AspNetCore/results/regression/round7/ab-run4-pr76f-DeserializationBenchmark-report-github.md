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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     108.7 ns |     2.93 ns |     4.11 ns |   0.79 ns |      94.38 ns |     108.9 ns |     110.0 ns |     110.7 ns |     112.0 ns | 9,199,580.0 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,886.8 ns |    95.51 ns |   140.00 ns |  26.00 ns |  10,557.15 ns |  10,801.6 ns |  10,884.2 ns |  10,955.8 ns |  11,210.5 ns |    91,854.7 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 117,190.3 ns | 1,674.99 ns | 2,507.05 ns | 457.72 ns | 108,393.99 ns | 116,699.0 ns | 117,351.8 ns | 118,434.7 ns | 121,825.9 ns |     8,533.1 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     112.9 ns |     1.19 ns |     1.71 ns |   0.32 ns |     106.12 ns |     112.4 ns |     113.2 ns |     113.8 ns |     114.9 ns | 8,857,403.3 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,314.4 ns |   114.80 ns |   164.65 ns |  31.12 ns |  10,690.30 ns |  11,245.6 ns |  11,363.9 ns |  11,395.8 ns |  11,578.5 ns |    88,383.1 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 121,778.0 ns | 2,023.56 ns | 2,902.13 ns | 548.45 ns | 116,841.20 ns | 119,277.4 ns | 121,979.5 ns | 124,486.4 ns | 125,724.5 ns |     8,211.7 | 7.3242 | 0.8545 |   92048 B |
