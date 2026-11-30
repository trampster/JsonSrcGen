```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean          | Error        | StdDev       | StdErr     | Median        | Min          | Q1            | Q3           | Max          | Op/s         | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |--------------:|-------------:|-------------:|-----------:|--------------:|-------------:|--------------:|-------------:|-------------:|-------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |      99.69 ns |     4.417 ns |     6.611 ns |   1.207 ns |      96.36 ns |     90.09 ns |      95.59 ns |     108.1 ns |     110.8 ns | 10,031,356.6 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |   9,843.48 ns |   502.433 ns |   752.018 ns | 137.299 ns |   9,586.85 ns |  8,554.36 ns |   9,461.79 ns |  10,575.3 ns |  11,151.7 ns |    101,590.1 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 101,163.29 ns | 3,116.451 ns | 4,664.558 ns | 851.628 ns | 102,524.18 ns | 80,897.71 ns | 102,016.50 ns | 103,109.9 ns | 103,920.5 ns |      9,885.0 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |               |              |              |            |               |              |               |              |              |              |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     107.30 ns |     5.553 ns |     7.784 ns |   1.498 ns |     100.93 ns |     93.85 ns |     100.73 ns |     115.2 ns |     116.2 ns |  9,319,726.8 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |   9,906.28 ns |   382.904 ns |   573.112 ns | 104.636 ns |   9,980.28 ns |  7,584.98 ns |   9,923.89 ns |  10,233.3 ns |  10,388.3 ns |    100,946.1 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 110,558.07 ns | 2,259.729 ns | 3,240.837 ns | 612.461 ns | 111,351.29 ns | 95,346.73 ns | 111,046.04 ns | 111,693.6 ns | 112,168.8 ns |      9,045.0 | 7.3242 | 0.8545 |   92048 B |
