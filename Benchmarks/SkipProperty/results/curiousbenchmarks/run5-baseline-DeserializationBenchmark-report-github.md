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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     111.0 ns |     1.60 ns |     2.39 ns |   0.44 ns |      99.94 ns |     110.5 ns |     111.3 ns |     112.2 ns |     114.3 ns | 9,010,593.0 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  11,010.6 ns |   365.64 ns |   512.57 ns |  98.64 ns |   8,959.67 ns |  10,951.0 ns |  11,029.9 ns |  11,208.5 ns |  11,928.2 ns |    90,821.8 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 122,012.7 ns | 2,262.96 ns | 3,387.10 ns | 618.40 ns | 110,575.92 ns | 120,530.5 ns | 122,638.3 ns | 124,238.2 ns | 127,358.0 ns |     8,195.9 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     120.1 ns |     1.28 ns |     1.84 ns |   0.35 ns |     113.70 ns |     119.4 ns |     120.6 ns |     120.9 ns |     123.9 ns | 8,328,086.0 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,472.6 ns |   243.91 ns |   341.93 ns |  65.80 ns |  10,651.80 ns |  11,313.4 ns |  11,408.6 ns |  11,780.7 ns |  11,894.0 ns |    87,164.3 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 125,560.4 ns | 1,005.44 ns | 1,441.97 ns | 272.51 ns | 122,957.15 ns | 124,402.3 ns | 125,240.4 ns | 126,941.8 ns | 127,522.2 ns |     7,964.3 | 7.3242 | 0.8545 |   92048 B |
