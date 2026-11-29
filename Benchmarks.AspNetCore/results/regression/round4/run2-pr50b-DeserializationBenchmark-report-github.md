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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     107.0 ns |     0.88 ns |     1.26 ns |   0.24 ns |     103.5 ns |     106.4 ns |     106.9 ns |     107.5 ns |     110.4 ns | 9,348,720.8 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,606.0 ns |    92.12 ns |   135.03 ns |  25.07 ns |  10,352.5 ns |  10,515.7 ns |  10,597.1 ns |  10,705.9 ns |  10,859.9 ns |    94,286.5 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 117,603.1 ns | 2,250.81 ns | 3,080.93 ns | 604.22 ns | 110,684.9 ns | 115,196.7 ns | 117,003.6 ns | 120,404.0 ns | 121,664.2 ns |     8,503.2 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     119.0 ns |     5.90 ns |     8.26 ns |   1.59 ns |     109.8 ns |     110.7 ns |     119.8 ns |     127.0 ns |     130.1 ns | 8,405,803.3 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,378.3 ns |   209.38 ns |   306.91 ns |  56.99 ns |  10,189.0 ns |  11,351.9 ns |  11,466.4 ns |  11,515.5 ns |  11,675.1 ns |    87,886.4 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 123,774.4 ns | 1,914.08 ns | 2,805.63 ns | 520.99 ns | 118,241.8 ns | 121,518.3 ns | 122,997.6 ns | 125,730.7 ns | 128,842.2 ns |     8,079.2 | 7.3242 | 0.8545 |   92048 B |
