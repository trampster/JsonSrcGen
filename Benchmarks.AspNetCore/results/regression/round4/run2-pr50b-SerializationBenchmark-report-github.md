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
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      83.20 ns |     2.092 ns |     3.001 ns |   0.567 ns |      70.83 ns |      82.53 ns |      83.29 ns |      83.86 ns |      90.11 ns | 12,019,333.8 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,679.19 ns |   104.831 ns |   153.659 ns |  28.534 ns |   5,957.32 ns |   6,672.63 ns |   6,698.43 ns |   6,719.10 ns |   6,859.94 ns |    149,718.7 |  0.5417 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  81,841.95 ns | 1,620.133 ns | 2,374.770 ns | 440.984 ns |  74,016.25 ns |  82,233.45 ns |  82,664.04 ns |  82,986.04 ns |  84,040.77 ns |     12,218.7 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |            |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      63.92 ns |     1.023 ns |     1.434 ns |   0.276 ns |      62.05 ns |      62.51 ns |      64.07 ns |      64.94 ns |      66.65 ns | 15,644,481.9 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   6,059.65 ns |    96.718 ns |   138.710 ns |  26.214 ns |   5,628.69 ns |   6,068.17 ns |   6,093.40 ns |   6,138.59 ns |   6,178.73 ns |    165,026.0 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 201,994.66 ns | 2,268.235 ns | 3,253.035 ns | 614.766 ns | 194,536.99 ns | 199,674.10 ns | 202,270.34 ns | 204,507.01 ns | 208,830.66 ns |      4,950.6 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
