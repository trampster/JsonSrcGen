```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                | CollectionSize | Mean          | Error        | StdDev       | StdErr       | Min           | Q1            | Median        | Q3            | Max           | Op/s         | Gen0    | Gen1    | Gen2    | Allocated |
|----------------- |-------------------------- |--------------- |--------------:|-------------:|-------------:|-------------:|--------------:|--------------:|--------------:|--------------:|--------------:|-------------:|--------:|--------:|--------:|----------:|
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      84.52 ns |     1.368 ns |     2.005 ns |     0.372 ns |      76.26 ns |      84.17 ns |      84.58 ns |      85.05 ns |      87.93 ns | 11,831,680.7 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,671.63 ns |   115.910 ns |   162.489 ns |    31.271 ns |   6,251.14 ns |   6,638.92 ns |   6,694.28 ns |   6,750.75 ns |   6,942.77 ns |    149,888.5 |  0.5417 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  82,555.34 ns |   676.430 ns | 1,012.448 ns |   184.847 ns |  80,009.33 ns |  82,037.61 ns |  82,379.17 ns |  83,363.45 ns |  84,426.21 ns |     12,113.1 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      63.99 ns |     1.037 ns |     1.520 ns |     0.282 ns |      57.91 ns |      63.83 ns |      64.27 ns |      64.64 ns |      65.62 ns | 15,626,764.8 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   6,020.90 ns |   120.377 ns |   176.447 ns |    32.765 ns |   5,275.28 ns |   6,008.73 ns |   6,062.72 ns |   6,100.16 ns |   6,228.73 ns |    166,088.2 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 208,776.31 ns | 5,813.308 ns | 8,701.087 ns | 1,588.594 ns | 193,344.26 ns | 200,229.54 ns | 208,921.59 ns | 217,135.96 ns | 221,450.02 ns |      4,789.8 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
