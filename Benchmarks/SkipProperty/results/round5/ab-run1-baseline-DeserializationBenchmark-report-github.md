```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error       | StdDev      | StdErr    | Min          | Q1           | Median       | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|------------:|------------:|----------:|-------------:|-------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     110.4 ns |     3.38 ns |     4.95 ns |   0.92 ns |     102.5 ns |     107.2 ns |     108.7 ns |     111.9 ns |     123.0 ns | 9,060,180.9 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,806.3 ns |   180.41 ns |   264.44 ns |  49.11 ns |  10,081.0 ns |  10,715.5 ns |  10,868.4 ns |  10,925.9 ns |  11,240.6 ns |    92,538.3 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 117,945.0 ns | 1,444.22 ns | 2,116.92 ns | 393.10 ns | 111,948.4 ns | 117,023.3 ns | 117,442.4 ns | 119,258.7 ns | 122,460.8 ns |     8,478.5 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     116.8 ns |     1.92 ns |     2.82 ns |   0.52 ns |     103.2 ns |     116.6 ns |     117.2 ns |     117.8 ns |     119.8 ns | 8,560,215.0 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,179.1 ns |   149.62 ns |   214.57 ns |  40.55 ns |  10,386.6 ns |  11,178.2 ns |  11,241.9 ns |  11,272.8 ns |  11,431.2 ns |    89,452.5 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 123,204.5 ns | 1,912.48 ns | 2,803.29 ns | 520.56 ns | 114,093.5 ns | 121,922.9 ns | 123,351.8 ns | 124,547.1 ns | 128,184.1 ns |     8,116.6 | 7.3242 | 0.8545 |   92048 B |
