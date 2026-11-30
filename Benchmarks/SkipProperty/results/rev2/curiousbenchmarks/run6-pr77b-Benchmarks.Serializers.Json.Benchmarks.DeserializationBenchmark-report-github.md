```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error        | StdDev       | StdErr      | Median       | Min          | Q1           | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|-------------:|-------------:|------------:|-------------:|-------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     106.8 ns |      2.73 ns |      3.74 ns |     0.73 ns |     105.5 ns |     102.5 ns |     103.9 ns |     109.1 ns |     117.4 ns | 9,362,496.9 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  13,267.4 ns |  2,493.91 ns |  3,655.54 ns |   678.82 ns |  11,627.5 ns |  10,150.4 ns |  11,245.0 ns |  12,425.2 ns |  22,054.4 ns |    75,372.7 | 0.7172 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 157,559.0 ns | 33,491.09 ns | 49,090.81 ns | 9,115.94 ns | 118,889.1 ns | 110,445.0 ns | 115,353.9 ns | 199,553.3 ns | 240,273.3 ns |     6,346.8 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |              |              |             |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     205.9 ns |     21.95 ns |     32.86 ns |     6.00 ns |     213.1 ns |     134.8 ns |     190.2 ns |     236.0 ns |     241.6 ns | 4,855,649.2 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  19,015.0 ns |  2,109.61 ns |  3,157.57 ns |   576.49 ns |  19,951.1 ns |  13,094.4 ns |  16,525.5 ns |  21,235.1 ns |  24,083.9 ns |    52,590.0 | 0.7019 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 136,859.0 ns | 12,332.16 ns | 18,076.32 ns | 3,356.69 ns | 132,060.1 ns | 111,502.0 ns | 125,208.7 ns | 143,543.0 ns | 190,907.2 ns |     7,306.8 | 7.3242 | 0.8545 |   92048 B |
