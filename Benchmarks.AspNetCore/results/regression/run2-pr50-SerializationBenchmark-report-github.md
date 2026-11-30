```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                | CollectionSize | Mean          | Error         | StdDev        | StdErr       | Median        | Min           | Q1            | Q3            | Max           | Op/s         | Gen0    | Gen1    | Gen2    | Allocated |
|----------------- |-------------------------- |--------------- |--------------:|--------------:|--------------:|-------------:|--------------:|--------------:|--------------:|--------------:|--------------:|-------------:|--------:|--------:|--------:|----------:|
| JsonSrcGenByte   | Serialization. Byte Array | 1              |      80.16 ns |      0.907 ns |      1.241 ns |     0.243 ns |      80.43 ns |      77.22 ns |      79.51 ns |      81.02 ns |      81.95 ns | 12,474,956.6 |  0.0076 |       - |       - |      96 B |
| JsonSrcGenByte   | Serialization. Byte Array | 100            |   5,789.72 ns |    140.697 ns |    192.587 ns |    37.770 ns |   5,740.04 ns |   5,340.43 ns |   5,714.55 ns |   5,810.35 ns |   6,393.21 ns |    172,719.8 |  0.5455 |       - |       - |    6888 B |
| JsonSrcGenByte   | Serialization. Byte Array | 1000           |  75,221.17 ns |  5,638.399 ns |  8,439.290 ns | 1,540.797 ns |  70,820.08 ns |  67,000.35 ns |  70,279.40 ns |  77,801.44 ns |  93,413.96 ns |     13,294.1 |  5.4321 |       - |       - |   69064 B |
|                  |                           |                |               |               |               |              |               |               |               |               |               |              |         |         |         |           |
| JsonSrcGenString | Serialization. String     | 1              |      52.99 ns |      0.783 ns |      1.098 ns |     0.211 ns |      53.25 ns |      48.35 ns |      52.74 ns |      53.58 ns |      54.07 ns | 18,870,979.2 |  0.0121 |       - |       - |     152 B |
| JsonSrcGenString | Serialization. String     | 100            |   4,949.94 ns |    132.870 ns |    186.265 ns |    35.847 ns |   4,969.96 ns |   4,340.59 ns |   4,938.92 ns |   5,038.46 ns |   5,259.98 ns |    202,022.7 |  1.0910 |       - |       - |   13744 B |
| JsonSrcGenString | Serialization. String     | 1000           | 194,577.74 ns | 14,050.485 ns | 20,595.021 ns | 3,824.399 ns | 199,951.88 ns | 127,590.01 ns | 195,925.83 ns | 203,043.55 ns | 211,329.88 ns |      5,139.3 | 43.4570 | 43.4570 | 43.4570 |  138148 B |
