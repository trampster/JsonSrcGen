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
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      69.30 ns |     1.114 ns |     1.667 ns |     0.304 ns |      62.39 ns |      68.92 ns |      69.26 ns |      69.90 ns |      72.34 ns | 14,430,072.3 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   5,651.60 ns |    95.040 ns |   139.309 ns |    25.869 ns |   5,031.81 ns |   5,602.49 ns |   5,672.62 ns |   5,730.21 ns |   5,799.84 ns |    176,940.9 |  0.5455 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  69,270.21 ns |   461.936 ns |   691.404 ns |   126.233 ns |  67,206.49 ns |  68,848.60 ns |  69,208.62 ns |  69,673.59 ns |  70,586.11 ns |     14,436.2 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |              |              |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      53.14 ns |     0.663 ns |     0.972 ns |     0.180 ns |      49.14 ns |      52.79 ns |      53.16 ns |      53.55 ns |      54.89 ns | 18,819,106.7 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   4,918.35 ns |    70.947 ns |   101.751 ns |    19.229 ns |   4,487.10 ns |   4,921.99 ns |   4,936.70 ns |   4,954.97 ns |   5,052.85 ns |    203,320.1 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 183,595.05 ns | 3,940.365 ns | 5,897.753 ns | 1,076.777 ns | 169,782.91 ns | 179,735.75 ns | 183,048.05 ns | 187,319.83 ns | 194,139.40 ns |      5,446.8 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
