```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error        | StdDev       | StdErr      | Median       | Min          | Q1           | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|-------------:|-------------:|------------:|-------------:|-------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     176.2 ns |     17.32 ns |     25.92 ns |     4.73 ns |     189.3 ns |     135.2 ns |     148.1 ns |     196.6 ns |     211.3 ns | 5,675,736.4 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  19,252.8 ns |    779.23 ns |  1,166.32 ns |   212.94 ns |  19,135.5 ns |  17,691.2 ns |  18,207.5 ns |  20,590.8 ns |  21,258.1 ns |    51,940.4 | 0.7172 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 185,778.1 ns | 25,874.15 ns | 38,727.22 ns | 7,070.59 ns | 192,623.3 ns | 122,214.8 ns | 150,644.1 ns | 223,225.2 ns | 232,550.9 ns |     5,382.8 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |              |              |             |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     213.6 ns |     11.47 ns |     17.16 ns |     3.13 ns |     220.5 ns |     164.8 ns |     211.8 ns |     224.5 ns |     228.4 ns | 4,682,242.1 | 0.0081 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  22,789.8 ns |    252.65 ns |    370.33 ns |    68.77 ns |  22,808.4 ns |  21,864.1 ns |  22,677.0 ns |  23,052.0 ns |  23,368.9 ns |    43,879.3 | 0.7172 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 212,929.5 ns | 21,533.16 ns | 32,229.82 ns | 5,884.33 ns | 220,984.9 ns | 147,167.4 ns | 191,254.7 ns | 240,509.6 ns | 253,306.6 ns |     4,696.4 | 7.3242 | 0.7324 |   92048 B |
