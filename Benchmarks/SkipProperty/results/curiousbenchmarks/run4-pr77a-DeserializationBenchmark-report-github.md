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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     113.4 ns |     2.31 ns |     3.39 ns |     0.63 ns |      99.34 ns |     113.0 ns |     114.1 ns |     114.6 ns |     117.9 ns | 8,820,723.8 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  11,507.8 ns |   307.28 ns |   459.92 ns |    83.97 ns |  10,849.23 ns |  11,151.6 ns |  11,484.1 ns |  11,737.0 ns |  12,607.5 ns |    86,897.3 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 119,453.8 ns | 1,469.09 ns | 2,153.37 ns |   399.87 ns | 112,578.10 ns | 117,988.3 ns | 120,214.3 ns | 120,897.8 ns | 122,354.6 ns |     8,371.4 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |             |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     118.1 ns |     1.74 ns |     2.56 ns |     0.47 ns |     109.59 ns |     117.9 ns |     118.8 ns |     119.7 ns |     121.8 ns | 8,466,275.3 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  12,344.2 ns |   346.64 ns |   485.94 ns |    93.52 ns |  10,751.00 ns |  12,061.6 ns |  12,196.3 ns |  12,805.7 ns |  12,923.7 ns |    81,009.8 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 130,631.5 ns | 5,269.36 ns | 7,723.75 ns | 1,434.26 ns | 122,215.45 ns | 126,939.9 ns | 127,830.0 ns | 129,265.7 ns | 152,413.2 ns |     7,655.1 | 7.3242 | 0.8545 |   92048 B |
