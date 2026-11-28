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
| JsonSrcGenString | 1              |     100.5 ns |     1.31 ns |     1.88 ns |   0.36 ns |      95.48 ns |      99.40 ns |     100.8 ns |     101.6 ns |     104.2 ns | 9,949,344.9 | 0.0082 |      - |     104 B |
| JsonSrcGenString | 100            |   9,734.1 ns |    91.68 ns |   137.22 ns |  25.05 ns |   9,479.08 ns |   9,643.39 ns |   9,728.7 ns |   9,836.9 ns |   9,976.6 ns |   102,731.1 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | 1000           | 103,993.8 ns | 1,544.50 ns | 2,311.74 ns | 422.06 ns | 100,831.10 ns | 101,814.32 ns | 103,741.1 ns | 106,026.2 ns | 107,551.4 ns |     9,616.0 | 7.3242 | 0.8545 |   92048 B |
