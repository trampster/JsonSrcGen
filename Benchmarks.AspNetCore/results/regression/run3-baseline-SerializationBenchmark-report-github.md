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
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      69.88 ns |     2.131 ns |     3.124 ns |     0.580 ns |      56.33 ns |      69.66 ns |      70.80 ns |      71.22 ns |      72.48 ns | 14,310,259.8 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   5,698.05 ns |    90.325 ns |   135.194 ns |    24.683 ns |   5,178.13 ns |   5,638.41 ns |   5,691.34 ns |   5,770.12 ns |   6,007.85 ns |    175,498.7 |  0.5455 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  69,925.60 ns |   689.785 ns |   966.982 ns |   186.096 ns |  68,331.58 ns |  69,150.23 ns |  70,052.55 ns |  70,775.22 ns |  71,720.18 ns |     14,300.9 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      52.19 ns |     0.542 ns |     0.794 ns |     0.148 ns |      51.32 ns |      51.64 ns |      51.92 ns |      52.57 ns |      54.34 ns | 19,160,203.2 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   4,976.03 ns |    48.067 ns |    71.944 ns |    13.135 ns |   4,843.35 ns |   4,935.40 ns |   4,984.46 ns |   5,018.81 ns |   5,122.95 ns |    200,963.6 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 185,039.61 ns | 4,669.669 ns | 6,989.342 ns | 1,276.073 ns | 161,365.58 ns | 182,515.20 ns | 186,227.93 ns | 188,421.09 ns | 198,214.62 ns |      5,404.2 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
