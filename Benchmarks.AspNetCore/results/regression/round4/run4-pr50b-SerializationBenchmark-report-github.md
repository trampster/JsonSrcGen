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
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      83.83 ns |     1.050 ns |     1.539 ns |   0.286 ns |      78.98 ns |      83.30 ns |      83.54 ns |      84.66 ns |      87.54 ns | 11,928,551.0 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,680.33 ns |   123.156 ns |   172.647 ns |  33.226 ns |   6,064.23 ns |   6,686.60 ns |   6,724.93 ns |   6,763.24 ns |   6,835.04 ns |    149,693.2 |  0.5417 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  82,756.11 ns |   666.886 ns |   934.881 ns | 179.918 ns |  79,228.67 ns |  82,359.41 ns |  82,862.76 ns |  83,263.25 ns |  84,327.15 ns |     12,083.7 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |            |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      64.41 ns |     1.317 ns |     1.846 ns |   0.355 ns |      56.92 ns |      64.03 ns |      64.76 ns |      65.39 ns |      66.79 ns | 15,525,917.0 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   5,979.96 ns |   157.629 ns |   235.932 ns |  43.075 ns |   5,342.48 ns |   5,855.96 ns |   6,019.54 ns |   6,117.47 ns |   6,329.21 ns |    167,225.3 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 217,075.71 ns | 2,791.008 ns | 4,091.023 ns | 759.684 ns | 204,991.04 ns | 215,649.49 ns | 216,812.11 ns | 219,903.61 ns | 223,585.60 ns |      4,606.7 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
