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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     110.9 ns |     1.89 ns |     2.83 ns |   0.52 ns |     103.2 ns |     110.4 ns |     111.3 ns |     112.7 ns |     115.2 ns | 9,020,601.2 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  11,134.7 ns |   322.67 ns |   462.77 ns |  87.45 ns |  10,090.3 ns |  10,793.8 ns |  11,139.5 ns |  11,563.8 ns |  11,739.4 ns |    89,809.3 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 120,255.1 ns |   866.84 ns | 1,215.19 ns | 233.86 ns | 117,455.6 ns | 119,604.3 ns | 120,282.1 ns | 121,175.6 ns | 121,786.2 ns |     8,315.7 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     125.4 ns |     4.99 ns |     7.46 ns |   1.36 ns |     114.6 ns |     121.0 ns |     122.7 ns |     128.9 ns |     146.4 ns | 7,976,956.6 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,686.3 ns |   265.54 ns |   397.44 ns |  72.56 ns |  10,812.7 ns |  11,369.9 ns |  11,575.4 ns |  12,101.7 ns |  12,292.7 ns |    85,570.1 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 127,564.9 ns | 1,509.57 ns | 2,116.21 ns | 407.26 ns | 124,100.2 ns | 125,630.8 ns | 127,950.4 ns | 129,230.1 ns | 131,556.0 ns |     7,839.1 | 7.3242 | 0.8545 |   92048 B |
