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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     110.6 ns |     2.13 ns |     3.06 ns |   0.58 ns |      98.88 ns |     110.3 ns |     111.4 ns |     112.3 ns |     114.3 ns | 9,038,085.4 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  11,189.0 ns |   102.70 ns |   143.98 ns |  27.71 ns |  10,791.76 ns |  11,129.8 ns |  11,221.5 ns |  11,259.9 ns |  11,438.2 ns |    89,373.6 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 125,836.4 ns | 3,211.90 ns | 4,502.64 ns | 866.53 ns | 118,643.32 ns | 121,431.4 ns | 126,490.9 ns | 130,319.1 ns | 132,318.2 ns |     7,946.8 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     118.8 ns |     0.48 ns |     0.69 ns |   0.13 ns |     117.28 ns |     118.4 ns |     118.8 ns |     119.2 ns |     120.2 ns | 8,419,510.9 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  12,081.2 ns |   115.05 ns |   168.63 ns |  31.31 ns |  11,608.64 ns |  12,024.1 ns |  12,094.8 ns |  12,186.9 ns |  12,359.4 ns |    82,773.5 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 123,843.6 ns | 2,373.62 ns | 3,327.49 ns | 640.38 ns | 116,131.02 ns | 122,294.5 ns | 124,269.6 ns | 126,756.1 ns | 127,785.9 ns |     8,074.7 | 7.3242 | 0.8545 |   92048 B |
