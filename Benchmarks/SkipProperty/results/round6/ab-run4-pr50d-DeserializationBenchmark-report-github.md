```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean          | Error        | StdDev        | StdErr       | Median        | Min          | Q1            | Q3            | Max           | Op/s         | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |--------------:|-------------:|--------------:|-------------:|--------------:|-------------:|--------------:|--------------:|--------------:|-------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |      96.16 ns |     1.057 ns |      1.582 ns |     0.289 ns |      96.80 ns |     90.87 ns |      95.71 ns |      97.17 ns |      97.37 ns | 10,399,734.1 | 0.0083 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,089.31 ns |   500.632 ns |    749.322 ns |   136.807 ns |   9,710.84 ns |  8,769.70 ns |   9,623.03 ns |  10,941.34 ns |  11,532.71 ns |     99,114.8 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 102,091.44 ns | 1,001.268 ns |  1,435.989 ns |   271.376 ns | 102,317.08 ns | 96,394.92 ns | 102,145.52 ns | 102,632.95 ns | 103,749.07 ns |      9,795.1 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |               |              |               |              |               |              |               |               |               |              |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     104.89 ns |     5.435 ns |      7.967 ns |     1.479 ns |      99.33 ns |     88.56 ns |      99.01 ns |     111.25 ns |     119.01 ns |  9,533,736.7 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  10,065.78 ns |   228.641 ns |    335.139 ns |    62.234 ns |  10,003.43 ns |  8,892.97 ns |   9,964.31 ns |  10,346.85 ns |  10,388.75 ns |     99,346.5 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 119,161.50 ns | 8,796.873 ns | 12,894.344 ns | 2,394.420 ns | 111,448.20 ns | 91,055.52 ns | 111,153.31 ns | 131,868.04 ns | 133,338.58 ns |      8,392.0 | 7.3242 | 0.8545 |   92048 B |
