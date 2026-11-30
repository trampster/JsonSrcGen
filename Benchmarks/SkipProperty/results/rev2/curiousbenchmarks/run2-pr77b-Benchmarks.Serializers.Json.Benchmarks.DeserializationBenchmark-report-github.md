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
| JsonSrcGenByte   | Deserialization. Byte Array | 1              |     174.8 ns |     25.00 ns |     37.42 ns |     6.83 ns |     114.3 ns |     139.3 ns |     184.5 ns |     209.1 ns |     223.7 ns | 5,721,338.5 | 0.0081 |      - |     104 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 100            |  17,683.8 ns |  2,209.91 ns |  3,307.69 ns |   603.90 ns |  11,870.5 ns |  15,192.3 ns |  18,085.4 ns |  20,524.7 ns |  22,581.6 ns |    56,549.1 | 0.7172 |      - |    9144 B |
| JsonSrcGenByte   | Deserialization. Byte Array | 1000           | 236,425.3 ns | 13,284.89 ns | 19,052.79 ns | 3,600.64 ns | 158,177.1 ns | 229,450.8 ns | 240,571.7 ns | 248,331.2 ns | 254,852.4 ns |     4,229.7 | 7.3242 | 0.7324 |   92048 B |
|                  |                             |                |              |              |              |             |              |              |              |              |              |             |        |        |           |
| JsonSrcGenString | Deserialization. String     | 1              |     210.6 ns |     27.13 ns |     38.91 ns |     7.35 ns |     120.8 ns |     214.4 ns |     230.0 ns |     234.8 ns |     239.6 ns | 4,747,720.2 | 0.0081 |      - |     104 B |
| JsonSrcGenString | Deserialization. String     | 100            |  23,707.6 ns |    169.58 ns |    248.57 ns |    46.16 ns |  23,390.9 ns |  23,527.8 ns |  23,626.6 ns |  23,801.7 ns |  24,313.2 ns |    42,180.5 | 0.7019 |      - |    9144 B |
| JsonSrcGenString | Deserialization. String     | 1000           | 250,787.7 ns |  3,223.17 ns |  4,518.44 ns |   869.57 ns | 243,055.7 ns | 247,356.6 ns | 250,410.2 ns | 252,583.9 ns | 261,252.2 ns |     3,987.4 | 7.3242 | 0.7324 |   92048 B |
