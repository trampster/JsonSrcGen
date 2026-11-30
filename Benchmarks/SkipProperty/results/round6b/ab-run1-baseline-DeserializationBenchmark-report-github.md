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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     106.9 ns |     3.21 ns |     4.71 ns |   0.87 ns |      85.45 ns |     106.1 ns |     107.4 ns |     109.1 ns |     113.0 ns | 9,351,478.3 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,811.4 ns |    91.85 ns |   122.62 ns |  24.52 ns |  10,388.17 ns |  10,748.1 ns |  10,857.2 ns |  10,870.4 ns |  11,017.7 ns |    92,494.8 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 118,792.5 ns | 1,917.33 ns | 2,749.78 ns | 519.66 ns | 113,220.06 ns | 116,979.5 ns | 119,152.8 ns | 120,368.3 ns | 125,480.7 ns |     8,418.0 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     114.4 ns |     1.09 ns |     1.56 ns |   0.30 ns |     111.16 ns |     113.4 ns |     114.6 ns |     115.4 ns |     117.4 ns | 8,742,429.6 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,645.2 ns |   296.15 ns |   424.73 ns |  80.27 ns |   9,937.95 ns |  11,692.4 ns |  11,751.7 ns |  11,798.6 ns |  11,933.1 ns |    85,872.4 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 125,500.2 ns | 1,170.47 ns | 1,640.83 ns | 315.78 ns | 119,350.29 ns | 124,827.6 ns | 125,463.3 ns | 126,386.0 ns | 127,856.8 ns |     7,968.1 | 7.3242 | 0.8545 |   92048 B |
