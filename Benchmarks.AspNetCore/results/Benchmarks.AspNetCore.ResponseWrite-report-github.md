```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                              | Payload         | Mean         | Error       | StdDev      | Median       | Ratio | RatioSD | Gen0    | Gen1    | Gen2    | Allocated | Alloc Ratio |
|------------------------------------ |---------------- |-------------:|------------:|------------:|-------------:|------:|--------:|--------:|--------:|--------:|----------:|------------:|
| ToJsonUtf8_PipeWriterWrite_Flush    | Small_1Item     |     271.9 ns |     4.01 ns |     5.62 ns |     270.1 ns |  1.00 |    0.03 |       - |       - |       - |         - |          NA |
| ToJsonUtf8_ToArray_StreamWriteAsync | Small_1Item     |     209.2 ns |     3.30 ns |     4.95 ns |     207.6 ns |  0.77 |    0.02 |  0.0107 |       - |       - |     136 B |          NA |
| ToJson_String_StreamWriter          | Small_1Item     |     611.0 ns |    12.66 ns |    17.33 ns |     600.8 ns |  2.25 |    0.08 |  0.4506 |       - |       - |    5656 B |          NA |
| STJ_Reflection_SerializeAsync       | Small_1Item     |     386.8 ns |     3.90 ns |     5.59 ns |     387.6 ns |  1.42 |    0.03 |  0.0153 |       - |       - |     192 B |          NA |
| STJ_SourceGen_SerializeAsync        | Small_1Item     |     293.9 ns |     3.95 ns |     5.92 ns |     293.9 ns |  1.08 |    0.03 |  0.0043 |       - |       - |      56 B |          NA |
|                                     |                 |              |             |             |              |       |         |         |         |         |           |             |
| ToJsonUtf8_PipeWriterWrite_Flush    | Large_1000Items | 198,949.1 ns | 1,506.28 ns | 2,254.53 ns | 198,597.8 ns |  1.00 |    0.02 |       - |       - |       - |         - |          NA |
| ToJsonUtf8_ToArray_StreamWriteAsync | Large_1000Items | 275,356.2 ns | 5,595.15 ns | 8,201.30 ns | 277,283.6 ns |  1.38 |    0.04 | 30.5176 | 30.5176 | 30.5176 |  110432 B |          NA |
| ToJson_String_StreamWriter          | Large_1000Items | 305,586.0 ns | 4,752.89 ns | 7,113.90 ns | 305,289.2 ns |  1.54 |    0.04 | 55.1758 | 54.6875 | 54.6875 |  226398 B |          NA |
| STJ_Reflection_SerializeAsync       | Large_1000Items | 280,502.2 ns | 3,659.58 ns | 5,477.49 ns | 280,321.3 ns |  1.41 |    0.03 |       - |       - |       - |     504 B |          NA |
| STJ_SourceGen_SerializeAsync        | Large_1000Items | 280,042.3 ns | 2,617.70 ns | 3,583.14 ns | 280,106.6 ns |  1.41 |    0.02 |       - |       - |       - |     504 B |          NA |

**Contention:** an unrelated BenchmarkDotNet session in `C:\repos\.local\cb-paper` was running on the same machine. Treat timing and ratios as directional; see the [benchmark README](../README.md#environment).
