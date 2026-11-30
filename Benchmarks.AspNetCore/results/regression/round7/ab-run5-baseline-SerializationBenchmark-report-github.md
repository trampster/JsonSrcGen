```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                | CollectionSize | Mean          | Error        | StdDev        | StdErr       | Min           | Q1            | Median        | Q3            | Max           | Op/s         | Gen0    | Gen1    | Gen2    | Allocated |
|----------------- |-------------------------- |--------------- |--------------:|-------------:|--------------:|-------------:|--------------:|--------------:|--------------:|--------------:|--------------:|-------------:|--------:|--------:|--------:|----------:|
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      82.66 ns |     1.490 ns |      2.184 ns |     0.406 ns |      73.22 ns |      82.11 ns |      83.35 ns |      83.93 ns |      84.62 ns | 12,097,171.1 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,744.02 ns |    48.369 ns |     67.807 ns |    13.049 ns |   6,568.46 ns |   6,736.93 ns |   6,754.67 ns |   6,783.53 ns |   6,841.90 ns |    148,279.5 |  0.5417 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  82,695.20 ns | 1,050.787 ns |  1,507.007 ns |   284.798 ns |  77,397.21 ns |  82,432.52 ns |  82,947.29 ns |  83,239.74 ns |  85,819.62 ns |     12,092.6 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |               |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      63.95 ns |     1.275 ns |      1.868 ns |     0.347 ns |      57.84 ns |      63.72 ns |      64.17 ns |      64.53 ns |      67.23 ns | 15,636,044.7 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   5,924.47 ns |   109.610 ns |    150.035 ns |    29.424 ns |   5,567.45 ns |   5,878.99 ns |   5,926.25 ns |   6,039.47 ns |   6,156.89 ns |    168,791.6 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 211,503.71 ns | 7,261.161 ns | 10,868.164 ns | 1,984.246 ns | 197,551.66 ns | 201,280.39 ns | 211,228.94 ns | 221,039.10 ns | 228,961.23 ns |      4,728.0 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
