```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error        | StdDev       | StdErr      | Min          | Q1           | Median       | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|-------------:|-------------:|------------:|-------------:|-------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     195.9 ns |     13.41 ns |     20.07 ns |     3.66 ns |     142.2 ns |     178.8 ns |     202.1 ns |     212.7 ns |     227.8 ns | 5,104,814.5 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  17,543.2 ns |  2,299.30 ns |  3,441.48 ns |   628.32 ns |  12,326.7 ns |  13,453.7 ns |  18,583.3 ns |  19,621.2 ns |  22,412.8 ns |    57,002.1 | 0.7172 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 208,825.1 ns |  2,432.80 ns |  3,489.04 ns |   659.37 ns | 202,196.6 ns | 206,466.3 ns | 209,057.3 ns | 211,391.2 ns | 215,337.6 ns |     4,788.7 | 7.3242 | 0.7324 |   92048 B |
|                  |                             |                |              |              |              |             |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     161.4 ns |     23.85 ns |     35.70 ns |     6.52 ns |     122.1 ns |     129.4 ns |     145.5 ns |     196.4 ns |     217.8 ns | 6,196,134.7 | 0.0081 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  17,749.2 ns |  2,589.47 ns |  3,875.79 ns |   707.62 ns |  12,449.2 ns |  14,101.4 ns |  17,415.0 ns |  22,030.6 ns |  22,775.6 ns |    56,340.6 | 0.7172 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 159,863.1 ns | 29,893.72 ns | 43,817.83 ns | 8,136.77 ns | 107,429.6 ns | 117,746.7 ns | 151,671.6 ns | 191,782.5 ns | 234,107.0 ns |     6,255.4 | 7.3242 | 0.7324 |   92048 B |
