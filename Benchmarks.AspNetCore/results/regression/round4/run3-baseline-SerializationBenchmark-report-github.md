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
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      82.68 ns |     2.590 ns |      3.630 ns |     0.699 ns |      66.86 ns |      82.90 ns |      83.57 ns |      84.22 ns |      85.68 ns | 12,095,113.4 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,607.08 ns |   127.249 ns |    182.496 ns |    34.489 ns |   5,927.51 ns |   6,631.85 ns |   6,658.90 ns |   6,691.04 ns |   6,783.05 ns |    151,352.7 |  0.5455 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  82,372.21 ns |   656.667 ns |    962.533 ns |   178.738 ns |  79,405.68 ns |  81,989.04 ns |  82,392.53 ns |  82,737.32 ns |  84,328.93 ns |     12,140.0 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |               |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      63.02 ns |     3.419 ns |      4.903 ns |     0.927 ns |      38.68 ns |      63.75 ns |      63.97 ns |      64.43 ns |      65.74 ns | 15,868,249.2 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   6,013.61 ns |    87.171 ns |    127.774 ns |    23.727 ns |   5,776.20 ns |   5,884.41 ns |   6,039.83 ns |   6,107.52 ns |   6,213.44 ns |    166,289.4 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 212,289.54 ns | 8,131.571 ns | 11,399.327 ns | 2,193.802 ns | 192,284.79 ns | 201,807.92 ns | 217,159.11 ns | 220,056.07 ns | 233,558.72 ns |      4,710.5 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
