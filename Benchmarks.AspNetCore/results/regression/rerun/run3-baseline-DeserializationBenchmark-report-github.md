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
| Method           | CollectionSize | Mean         | Error       | StdDev      | StdErr    | Min           | Q1            | Median        | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |--------------- |-------------:|------------:|------------:|----------:|--------------:|--------------:|--------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenString | 1              |     100.0 ns |     2.97 ns |     4.16 ns |   0.80 ns |      93.99 ns |      96.94 ns |      99.89 ns |     103.3 ns |     109.4 ns | 9,996,365.3 | 0.0082 |      - |     104 B |
| JsonSrcGenString | 100            |  10,031.4 ns |    54.76 ns |    80.27 ns |  14.91 ns |   9,892.61 ns |   9,982.95 ns |  10,036.84 ns |  10,074.0 ns |  10,212.6 ns |    99,687.4 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | 1000           | 105,590.0 ns | 1,115.80 ns | 1,600.25 ns | 302.42 ns | 101,939.50 ns | 104,732.57 ns | 105,644.37 ns | 106,536.3 ns | 108,878.0 ns |     9,470.6 | 7.3242 | 0.8545 |   92048 B |
