```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean          | Error        | StdDev       | StdErr       | Min           | Q1            | Median        | Q3           | Max          | Op/s         | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |--------------:|-------------:|-------------:|-------------:|--------------:|--------------:|--------------:|-------------:|-------------:|-------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     102.58 ns |    22.811 ns |    32.714 ns |     6.182 ns |      63.18 ns |      69.63 ns |     100.42 ns |     125.9 ns |     166.9 ns |  9,748,627.3 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |   9,522.71 ns |   481.597 ns |   690.693 ns |   130.529 ns |   8,750.28 ns |   9,118.50 ns |   9,317.20 ns |   9,411.0 ns |  11,560.2 ns |    105,012.2 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 103,397.89 ns | 1,821.282 ns | 2,612.028 ns |   493.627 ns |  99,247.35 ns | 101,475.64 ns | 102,823.21 ns | 104,512.3 ns | 110,564.3 ns |      9,671.4 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |               |              |              |              |               |               |               |              |              |              |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |      98.27 ns |     1.715 ns |     2.404 ns |     0.463 ns |      94.91 ns |      95.84 ns |      97.88 ns |     100.6 ns |     102.1 ns | 10,175,942.9 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |   9,870.52 ns |   390.681 ns |   560.303 ns |   105.887 ns |   7,691.60 ns |   9,905.79 ns |  10,033.05 ns |  10,112.9 ns |  10,359.5 ns |    101,311.8 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 121,661.48 ns | 4,390.595 ns | 6,155.001 ns | 1,184.531 ns | 105,487.67 ns | 121,555.59 ns | 122,867.98 ns | 124,776.5 ns | 129,647.5 ns |      8,219.5 | 7.3242 | 0.8545 |   92048 B |
