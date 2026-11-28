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
| Method           | CollectionSize | Mean         | Error       | StdDev      | StdErr    | Min           | Q1            | Median       | Q3           | Max          | Op/s        | Gen0   | Gen1   | Allocated |
|----------------- |--------------- |-------------:|------------:|------------:|----------:|--------------:|--------------:|-------------:|-------------:|-------------:|------------:|-------:|-------:|----------:|
| JsonSrcGenString | 1              |     100.8 ns |     0.83 ns |     1.19 ns |   0.22 ns |      99.02 ns |      99.78 ns |     100.7 ns |     101.4 ns |     103.2 ns | 9,925,402.5 | 0.0082 |      - |     104 B |
| JsonSrcGenString | 100            |   9,790.0 ns |    99.56 ns |   142.79 ns |  26.99 ns |   9,532.42 ns |   9,677.46 ns |   9,858.3 ns |   9,908.7 ns |  10,003.8 ns |   102,144.6 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | 1000           | 109,103.1 ns | 2,197.08 ns | 3,220.44 ns | 598.02 ns | 104,784.00 ns | 105,828.93 ns | 109,717.5 ns | 112,201.1 ns | 113,818.9 ns |     9,165.6 | 7.3242 | 0.8545 |   92048 B |
