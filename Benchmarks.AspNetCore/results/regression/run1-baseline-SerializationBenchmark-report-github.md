```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                | CollectionSize | Mean          | Error         | StdDev        | StdErr       | Min           | Q1            | Median        | Q3            | Max           | Op/s         | Gen0    | Gen1    | Gen2    | Allocated |
|----------------- |-------------------------- |--------------- |--------------:|--------------:|--------------:|-------------:|--------------:|--------------:|--------------:|--------------:|--------------:|-------------:|--------:|--------:|--------:|----------:|
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      70.90 ns |      0.687 ns |      0.985 ns |     0.186 ns |      68.16 ns |      70.43 ns |      70.95 ns |      71.56 ns |      72.56 ns | 14,104,234.6 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,847.92 ns |    533.602 ns |    782.148 ns |   145.241 ns |   5,586.51 ns |   5,969.73 ns |   7,017.83 ns |   7,520.17 ns |   8,018.86 ns |    146,029.7 |  0.5417 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           | 101,777.07 ns | 11,546.538 ns | 17,282.316 ns | 3,155.305 ns |  78,317.96 ns |  89,681.28 ns |  97,702.91 ns | 106,424.92 ns | 149,363.05 ns |      9,825.4 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |               |               |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      67.33 ns |     10.556 ns |     15.140 ns |     2.861 ns |      51.76 ns |      58.42 ns |      62.58 ns |      69.98 ns |     109.71 ns | 14,853,204.4 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   5,917.65 ns |    412.172 ns |    577.807 ns |   111.199 ns |   5,056.37 ns |   5,341.21 ns |   5,739.13 ns |   6,466.08 ns |   6,928.98 ns |    168,986.0 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 205,856.22 ns |  7,806.375 ns | 11,684.216 ns | 2,133.236 ns | 190,822.90 ns | 194,954.49 ns | 205,945.92 ns | 214,019.86 ns | 230,624.46 ns |      4,857.8 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
