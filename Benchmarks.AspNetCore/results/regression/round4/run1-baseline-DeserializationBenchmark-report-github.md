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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     109.7 ns |     1.93 ns |     2.70 ns |   0.52 ns |     105.53 ns |     107.7 ns |     109.5 ns |     111.3 ns |     116.6 ns | 9,111,908.9 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,793.8 ns |   235.64 ns |   337.94 ns |  63.87 ns |   9,783.97 ns |  10,593.1 ns |  10,734.0 ns |  11,004.8 ns |  11,556.7 ns |    92,645.6 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 116,679.4 ns | 1,338.49 ns | 2,003.39 ns | 365.77 ns | 109,579.33 ns | 116,248.5 ns | 116,955.4 ns | 117,744.9 ns | 119,438.8 ns |     8,570.5 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |               |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     112.4 ns |     2.51 ns |     3.68 ns |   0.68 ns |      99.87 ns |     112.2 ns |     113.0 ns |     114.0 ns |     117.1 ns | 8,900,344.2 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,124.6 ns |   124.10 ns |   181.91 ns |  33.78 ns |  10,453.72 ns |  11,036.2 ns |  11,147.6 ns |  11,197.1 ns |  11,423.9 ns |    89,891.1 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 122,400.0 ns | 1,334.85 ns | 1,997.93 ns | 364.77 ns | 117,241.53 ns | 121,263.4 ns | 122,599.3 ns | 123,717.6 ns | 125,811.1 ns |     8,169.9 | 7.3242 | 0.8545 |   92048 B |
