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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     104.9 ns |     3.62 ns |     5.42 ns |   0.99 ns |      80.82 ns |     105.3 ns |     106.3 ns |     107.4 ns |     109.0 ns | 9,529,870.0 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,618.0 ns |   155.32 ns |   222.75 ns |  42.10 ns |   9,993.33 ns |  10,540.8 ns |  10,645.2 ns |  10,717.3 ns |  10,970.5 ns |    94,179.7 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 115,642.9 ns | 1,084.18 ns | 1,519.87 ns | 292.50 ns | 112,360.29 ns | 114,759.5 ns | 115,827.8 ns | 116,894.8 ns | 118,695.8 ns |     8,647.3 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     117.0 ns |     1.49 ns |     2.19 ns |   0.41 ns |     114.09 ns |     115.6 ns |     116.5 ns |     117.9 ns |     123.5 ns | 8,546,272.4 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,099.5 ns |   160.28 ns |   234.94 ns |  43.63 ns |  10,480.47 ns |  11,056.3 ns |  11,158.1 ns |  11,236.9 ns |  11,419.7 ns |    90,094.2 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 122,975.4 ns | 1,541.45 ns | 2,307.18 ns | 421.23 ns | 115,913.54 ns | 122,278.5 ns | 122,830.2 ns | 124,553.0 ns | 126,232.9 ns |     8,131.7 | 7.3242 | 0.8545 |   92048 B |
