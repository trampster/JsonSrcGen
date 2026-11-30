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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     209.2 ns |      2.54 ns |      3.65 ns |     0.69 ns |     200.5 ns |     207.1 ns |     208.9 ns |     210.3 ns |     219.1 ns | 4,779,648.4 | 0.0082 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  19,429.9 ns |  1,822.41 ns |  2,727.70 ns |   498.01 ns |  10,405.0 ns |  18,119.9 ns |  20,425.7 ns |  21,244.4 ns |  21,621.2 ns |    51,467.1 | 0.7172 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 231,462.6 ns | 16,177.02 ns | 23,712.08 ns | 4,403.22 ns | 163,010.4 ns | 225,017.2 ns | 241,437.9 ns | 247,449.9 ns | 254,902.4 ns |     4,320.4 | 7.3242 | 0.7324 |   92048 B |
|                  |                             |                |              |              |              |             |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     199.7 ns |     24.46 ns |     35.86 ns |     6.66 ns |     113.5 ns |     171.5 ns |     215.0 ns |     228.2 ns |     239.9 ns | 5,006,672.4 | 0.0082 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  22,480.9 ns |  1,161.69 ns |  1,738.76 ns |   317.45 ns |  17,750.5 ns |  22,717.1 ns |  23,126.0 ns |  23,390.4 ns |  24,308.2 ns |    44,482.2 | 0.7172 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 191,544.5 ns | 35,773.84 ns | 51,305.78 ns | 9,695.88 ns | 138,291.0 ns | 141,629.6 ns | 174,550.8 ns | 244,635.7 ns | 253,248.0 ns |     5,220.7 | 7.3242 | 0.8545 |   92048 B |
