```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error       | StdDev      | StdErr      | Min          | Q1           | Median       | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|------------:|------------:|------------:|-------------:|-------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     112.2 ns |     1.63 ns |     2.34 ns |     0.44 ns |     107.4 ns |     110.3 ns |     112.4 ns |     113.9 ns |     116.6 ns | 8,909,461.3 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,814.6 ns |   234.56 ns |   351.08 ns |    64.10 ns |   9,353.7 ns |  10,724.8 ns |  10,876.4 ns |  10,986.7 ns |  11,344.1 ns |    92,468.0 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 122,395.1 ns | 1,785.99 ns | 2,561.41 ns |   484.06 ns | 113,892.7 ns | 121,084.2 ns | 123,151.3 ns | 124,194.6 ns | 126,089.2 ns |     8,170.3 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |             |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     116.7 ns |     2.57 ns |     3.68 ns |     0.70 ns |     104.4 ns |     115.2 ns |     116.0 ns |     119.0 ns |     122.4 ns | 8,568,998.3 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  11,405.6 ns |   173.16 ns |   259.18 ns |    47.32 ns |  10,465.4 ns |  11,290.2 ns |  11,446.8 ns |  11,564.5 ns |  11,723.9 ns |    87,676.2 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 129,115.7 ns | 5,617.35 ns | 7,499.01 ns | 1,499.80 ns | 116,423.0 ns | 126,028.1 ns | 126,634.8 ns | 131,641.9 ns | 145,292.6 ns |     7,745.0 | 7.3242 | 0.8545 |   92048 B |
