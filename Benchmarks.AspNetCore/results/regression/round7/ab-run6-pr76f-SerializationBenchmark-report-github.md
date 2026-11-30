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
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      84.52 ns |     0.751 ns |     1.101 ns |     0.204 ns |      81.67 ns |      84.07 ns |      84.66 ns |      84.96 ns |      86.63 ns | 11,832,055.6 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   6,671.16 ns |    84.750 ns |   124.225 ns |    23.068 ns |   6,265.79 ns |   6,639.64 ns |   6,660.85 ns |   6,762.65 ns |   6,836.85 ns |    149,899.0 |  0.5455 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  82,706.61 ns | 1,273.429 ns | 1,866.575 ns |   346.614 ns |  75,139.41 ns |  82,769.37 ns |  83,041.46 ns |  83,485.24 ns |  84,467.61 ns |     12,090.9 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      64.63 ns |     1.250 ns |     1.792 ns |     0.339 ns |      58.10 ns |      64.00 ns |      64.80 ns |      65.61 ns |      67.30 ns | 15,473,374.6 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   5,979.79 ns |   131.254 ns |   192.390 ns |    35.726 ns |   5,153.73 ns |   6,018.43 ns |   6,045.86 ns |   6,065.03 ns |   6,143.51 ns |    167,229.9 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 211,858.65 ns | 5,101.613 ns | 7,635.855 ns | 1,394.110 ns | 200,091.24 ns | 204,526.44 ns | 211,383.02 ns | 218,761.13 ns | 224,233.69 ns |      4,720.1 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
