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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     109.2 ns |     1.36 ns |     1.95 ns |   0.37 ns |     102.0 ns |     108.3 ns |     109.6 ns |     110.4 ns |     112.4 ns | 9,157,668.9 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,939.0 ns |   385.03 ns |   552.20 ns | 104.36 ns |   8,836.5 ns |  11,015.4 ns |  11,083.2 ns |  11,148.9 ns |  11,386.7 ns |    91,416.3 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 118,063.8 ns |   683.54 ns |   958.22 ns | 184.41 ns | 116,417.5 ns | 117,364.3 ns | 117,871.7 ns | 118,791.7 ns | 120,325.2 ns |     8,470.0 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     120.5 ns |     3.38 ns |     4.74 ns |   0.91 ns |     107.7 ns |     118.9 ns |     122.4 ns |     124.0 ns |     126.4 ns | 8,299,745.1 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,313.7 ns |   226.13 ns |   338.46 ns |  61.79 ns |   9,994.4 ns |  11,188.3 ns |  11,307.1 ns |  11,531.2 ns |  11,763.1 ns |    88,388.2 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 124,439.9 ns | 2,970.11 ns | 3,965.02 ns | 793.00 ns | 108,358.8 ns | 124,818.8 ns | 125,389.1 ns | 125,795.0 ns | 128,301.6 ns |     8,036.0 | 7.3242 | 0.8545 |   92048 B |
