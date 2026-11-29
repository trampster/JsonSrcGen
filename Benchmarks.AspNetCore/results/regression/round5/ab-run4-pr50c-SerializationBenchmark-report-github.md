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
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      81.70 ns |     1.724 ns |     2.527 ns |     0.469 ns |      71.55 ns |      81.81 ns |      82.21 ns |      82.77 ns |      84.38 ns | 12,239,631.1 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,620.81 ns |   168.749 ns |   252.576 ns |    46.114 ns |   5,565.14 ns |   6,516.98 ns |   6,668.63 ns |   6,733.34 ns |   6,990.23 ns |    151,038.8 |  0.5455 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  82,042.82 ns | 1,528.160 ns | 2,191.641 ns |   414.181 ns |  76,976.70 ns |  80,564.18 ns |  81,873.21 ns |  83,599.54 ns |  87,499.80 ns |     12,188.8 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      63.99 ns |     1.096 ns |     1.536 ns |     0.296 ns |      58.34 ns |      63.67 ns |      64.39 ns |      64.84 ns |      65.91 ns | 15,627,419.9 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   5,935.07 ns |   114.803 ns |   157.144 ns |    30.819 ns |   5,299.20 ns |   5,889.56 ns |   5,938.66 ns |   6,021.58 ns |   6,160.10 ns |    168,490.1 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 212,379.14 ns | 6,092.943 ns | 9,119.631 ns | 1,665.009 ns | 198,815.31 ns | 204,141.04 ns | 211,053.08 ns | 219,611.05 ns | 228,406.67 ns |      4,708.6 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
