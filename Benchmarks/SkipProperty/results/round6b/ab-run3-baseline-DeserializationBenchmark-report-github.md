```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error        | StdDev       | StdErr       | Median       | Min           | Q1           | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|-------------:|-------------:|-------------:|-------------:|--------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     120.3 ns |     10.34 ns |     15.15 ns |      2.81 ns |     119.9 ns |      96.98 ns |     109.7 ns |     129.4 ns |     150.3 ns | 8,310,622.2 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  11,537.2 ns |    799.16 ns |  1,171.39 ns |    217.52 ns |  11,510.8 ns |   9,379.97 ns |  10,908.4 ns |  11,930.5 ns |  15,306.2 ns |    86,676.0 | 0.7172 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 177,502.9 ns | 37,203.29 ns | 54,532.11 ns | 10,126.36 ns | 144,922.6 ns | 116,506.91 ns | 122,821.4 ns | 232,114.1 ns | 237,091.6 ns |     5,633.7 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |              |              |              |              |               |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     224.3 ns |      4.43 ns |      6.50 ns |      1.21 ns |     225.3 ns |     205.61 ns |     220.1 ns |     229.2 ns |     233.2 ns | 4,458,040.0 | 0.0081 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  17,253.0 ns |  3,128.91 ns |  4,683.20 ns |    855.03 ns |  16,227.8 ns |  12,459.03 ns |  12,602.4 ns |  22,247.7 ns |  22,865.3 ns |    57,961.0 | 0.7172 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 182,924.7 ns | 24,386.70 ns | 36,500.87 ns |  6,664.12 ns | 193,841.3 ns | 137,874.65 ns | 144,561.6 ns | 216,275.6 ns | 235,160.2 ns |     5,466.7 | 7.3242 | 0.7324 |   92048 B |
