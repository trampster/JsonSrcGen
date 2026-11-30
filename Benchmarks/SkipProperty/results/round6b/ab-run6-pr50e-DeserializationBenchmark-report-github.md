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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     112.2 ns |     5.11 ns |     7.33 ns |   1.39 ns |     101.4 ns |     108.0 ns |     110.4 ns |     114.2 ns |     133.6 ns | 8,915,926.7 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,803.0 ns |   490.27 ns |   703.13 ns | 132.88 ns |   8,000.3 ns |  10,763.5 ns |  10,923.1 ns |  11,137.4 ns |  11,681.8 ns |    92,566.9 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 121,281.0 ns | 3,352.52 ns | 4,914.08 ns | 912.52 ns | 112,252.3 ns | 117,040.4 ns | 121,651.6 ns | 123,794.9 ns | 134,667.9 ns |     8,245.3 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     121.2 ns |     5.63 ns |     8.43 ns |   1.54 ns |     106.9 ns |     113.0 ns |     121.1 ns |     127.8 ns |     135.5 ns | 8,250,170.5 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,723.7 ns |   542.82 ns |   795.66 ns | 147.75 ns |   9,714.2 ns |  11,442.4 ns |  11,766.0 ns |  12,325.8 ns |  13,085.8 ns |    85,297.5 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 124,672.9 ns | 3,094.65 ns | 4,338.26 ns | 834.90 ns | 113,337.4 ns | 123,784.3 ns | 125,107.7 ns | 127,142.2 ns | 131,171.0 ns |     8,021.0 | 7.3242 | 0.8545 |   92048 B |
