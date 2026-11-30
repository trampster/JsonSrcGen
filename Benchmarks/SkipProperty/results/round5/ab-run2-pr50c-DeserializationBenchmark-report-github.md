```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  

```
| Method           | Categories                  | CollectionSize | Mean         | Error       | StdDev      | StdErr    | Min          | Q1           | Median       | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |---------------------------- |--------------- |-------------:|------------:|------------:|----------:|-------------:|-------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     109.0 ns |     1.76 ns |     2.40 ns |   0.47 ns |     100.8 ns |     107.9 ns |     108.6 ns |     110.8 ns |     112.5 ns | 9,174,914.5 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  10,837.4 ns |   235.12 ns |   337.21 ns |  63.73 ns |  10,100.1 ns |  10,574.1 ns |  10,685.6 ns |  11,168.3 ns |  11,322.3 ns |    92,273.2 | 0.7248 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 117,006.8 ns | 2,772.48 ns | 4,063.87 ns | 754.64 ns |  97,902.2 ns | 116,336.6 ns | 118,104.5 ns | 119,126.5 ns | 120,242.8 ns |     8,546.5 | 7.3242 | 0.8545 |   92048 B |
|                  |                             |                |              |             |             |           |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     112.5 ns |     1.23 ns |     1.85 ns |   0.34 ns |     108.5 ns |     111.3 ns |     112.1 ns |     113.4 ns |     117.0 ns | 8,888,118.5 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  10,911.4 ns |   319.92 ns |   478.85 ns |  87.43 ns |   9,507.0 ns |  10,797.4 ns |  11,102.5 ns |  11,174.0 ns |  11,385.7 ns |    91,646.9 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 121,706.7 ns | 1,277.31 ns | 1,831.88 ns | 346.19 ns | 115,352.0 ns | 121,403.0 ns | 122,373.5 ns | 122,634.2 ns | 123,522.0 ns |     8,216.5 | 7.3242 | 0.8545 |   92048 B |
