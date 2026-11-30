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
| Method           | CollectionSize | Mean          | Error      | StdDev     | StdErr     | Min           | Q1            | Median        | Q3           | Max          | Op/s         | Gen0   | Gen1   | Allocated |
|----------------- |--------------- |--------------:|-----------:|-----------:|-----------:|--------------:|--------------:|--------------:|-------------:|-------------:|-------------:|-------:|-------:|----------:|
| JsonSrcGenString | 1              |      97.96 ns |   2.789 ns |   3.910 ns |   0.752 ns |      93.26 ns |      94.40 ns |      96.17 ns |     101.4 ns |     106.2 ns | 10,208,028.6 | 0.0082 |      - |     104 B |
| JsonSrcGenString | 100            |   9,609.23 ns | 121.544 ns | 170.387 ns |  32.791 ns |   8,857.98 ns |   9,565.44 ns |   9,655.82 ns |   9,697.0 ns |   9,780.3 ns |    104,066.6 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | 1000           | 105,759.37 ns | 519.379 ns | 710.932 ns | 139.425 ns | 104,629.06 ns | 105,191.60 ns | 105,694.77 ns | 106,029.7 ns | 107,326.7 ns |      9,455.4 | 7.3242 | 0.8545 |   92048 B |
