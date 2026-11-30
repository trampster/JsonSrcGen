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
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      84.71 ns |     1.449 ns |     2.078 ns |   0.393 ns |      76.23 ns |      83.64 ns |      85.21 ns |      85.77 ns |      87.20 ns | 11,805,055.5 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,744.41 ns |   214.719 ns |   321.381 ns |  58.676 ns |   5,177.99 ns |   6,758.72 ns |   6,809.48 ns |   6,867.37 ns |   7,057.24 ns |    148,271.0 |  0.5455 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  84,744.53 ns | 1,601.084 ns | 2,296.228 ns | 433.946 ns |  75,675.38 ns |  84,140.57 ns |  84,742.97 ns |  86,219.65 ns |  87,599.67 ns |     11,800.2 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |            |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      63.57 ns |     2.279 ns |     3.340 ns |   0.620 ns |      53.11 ns |      62.79 ns |      64.58 ns |      65.68 ns |      67.65 ns | 15,730,890.8 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   6,143.37 ns |    54.714 ns |    81.893 ns |  14.951 ns |   5,957.36 ns |   6,099.30 ns |   6,116.29 ns |   6,191.90 ns |   6,300.62 ns |    162,777.0 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 206,920.43 ns | 1,484.569 ns | 2,176.063 ns | 404.085 ns | 201,620.26 ns | 205,541.26 ns | 206,855.32 ns | 208,512.72 ns | 211,478.66 ns |      4,832.8 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
