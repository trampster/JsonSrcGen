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
| Method           | CollectionSize | Mean          | Error      | StdDev       | StdErr     | Median        | Min           | Q1            | Q3            | Max          | Op/s         | Gen0   | Gen1   | Allocated |
|----------------- |--------------- |--------------:|-----------:|-------------:|-----------:|--------------:|--------------:|--------------:|--------------:|-------------:|-------------:|-------:|-------:|----------:|
| JsonSrcGenString | 1              |      96.72 ns |   2.115 ns |     3.033 ns |   0.573 ns |      94.63 ns |      92.99 ns |      94.37 ns |      99.39 ns |     102.8 ns | 10,338,829.1 | 0.0082 |      - |     104 B |
| JsonSrcGenString | 100            |   9,720.15 ns |  95.242 ns |   136.593 ns |  25.814 ns |   9,733.45 ns |   9,452.49 ns |   9,604.91 ns |   9,827.84 ns |   9,941.0 ns |    102,879.1 | 0.7248 |      - |    9144 B |
| JsonSrcGenString | 1000           | 106,207.72 ns | 801.869 ns | 1,175.369 ns | 218.260 ns | 106,243.55 ns | 103,926.59 ns | 105,329.90 ns | 106,600.74 ns | 108,851.1 ns |      9,415.5 | 7.3242 | 0.8545 |   92048 B |
