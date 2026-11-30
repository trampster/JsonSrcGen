```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                | CollectionSize | Mean          | Error        | StdDev       | StdErr     | Min           | Q1            | Median        | Q3            | Max           | Op/s         | Gen0    | Gen1    | Gen2    | Allocated |
|----------------- |-------------------------- |--------------- |--------------:|-------------:|-------------:|-----------:|--------------:|--------------:|--------------:|--------------:|--------------:|-------------:|--------:|--------:|--------:|----------:|
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      83.18 ns |     1.273 ns |     1.826 ns |   0.345 ns |      76.57 ns |      83.11 ns |      83.41 ns |      84.15 ns |      85.18 ns | 12,021,449.4 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,731.41 ns |    73.110 ns |   102.490 ns |  19.724 ns |   6,361.14 ns |   6,694.95 ns |   6,735.68 ns |   6,796.60 ns |   6,921.38 ns |    148,557.4 |  0.5417 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  82,502.19 ns | 2,105.281 ns | 3,085.894 ns | 573.036 ns |  66,860.31 ns |  82,597.19 ns |  82,911.51 ns |  83,417.86 ns |  84,561.30 ns |     12,120.9 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |            |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      64.22 ns |     0.779 ns |     1.166 ns |   0.213 ns |      60.93 ns |      63.37 ns |      64.42 ns |      64.99 ns |      66.89 ns | 15,572,585.3 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   5,944.03 ns |    77.506 ns |   113.607 ns |  21.096 ns |   5,685.87 ns |   5,903.12 ns |   5,934.98 ns |   5,998.48 ns |   6,272.85 ns |    168,236.0 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 202,182.95 ns | 1,673.291 ns | 2,504.503 ns | 457.258 ns | 197,124.37 ns | 200,317.67 ns | 202,038.22 ns | 203,507.45 ns | 207,786.77 ns |      4,946.0 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
