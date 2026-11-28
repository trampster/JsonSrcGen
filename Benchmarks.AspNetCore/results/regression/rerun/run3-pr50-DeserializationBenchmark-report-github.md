```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=.NET 10.0  Runtime=.NET 10.0  Toolchain=net10.0  
IterationCount=15  LaunchCount=2  WarmupCount=10  
Categories=Deserialization. String  

```
| Method           | CollectionSize | Mean         | Error       | StdDev      | StdErr      | Min           | Q1            | Median        | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |--------------- |-------------:|------------:|------------:|------------:|--------------:|--------------:|--------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenString | 1              |     100.1 ns |     1.23 ns |     1.76 ns |     0.33 ns |      97.85 ns |      99.01 ns |      99.61 ns |     100.9 ns |     105.0 ns | 9,991,503.7 | 0.0082 |      - |     104 B |
| JsonSrcGenString | 100            |   9,826.3 ns |   314.45 ns |   460.91 ns |    85.59 ns |   7,891.33 ns |   9,634.51 ns |   9,755.00 ns |  10,145.2 ns |  10,349.7 ns |   101,767.5 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | 1000           | 113,004.1 ns | 4,242.78 ns | 6,084.88 ns | 1,149.93 ns | 106,987.40 ns | 108,838.94 ns | 110,837.95 ns | 116,050.5 ns | 129,645.0 ns |     8,849.2 | 7.3242 | 0.8545 |   92048 B |
