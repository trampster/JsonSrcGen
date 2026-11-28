```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method                                   | Payload         | Mean         | Error       | StdDev       | Ratio | RatioSD | Gen0    | Gen1    | Gen2    | Allocated | Alloc Ratio |
|----------------------------------------- |---------------- |-------------:|------------:|-------------:|------:|--------:|--------:|--------:|--------:|----------:|------------:|
| PipeReader_ZeroCopyOrPooled              | Small_1Item     |     579.2 ns |    65.25 ns |     97.66 ns |  1.02 |    0.22 |  0.0443 |       - |       - |     560 B |        1.00 |
| PipeReader_DefaultSegments               | Small_1Item     |     545.4 ns |    71.80 ns |    105.24 ns |  0.96 |    0.23 |  0.0410 |       - |       - |     520 B |        0.93 |
| ContentLength_PooledBuffer_BodyReadAsync | Small_1Item     |     253.7 ns |    25.96 ns |     37.24 ns |  0.45 |    0.09 |  0.0153 |       - |       - |     192 B |        0.34 |
| StreamReader_ToString_FromJsonChars      | Small_1Item     |     600.1 ns |     6.35 ns |      9.11 ns |  1.06 |    0.15 |  0.3295 |  0.0043 |       - |    4136 B |        7.39 |
| STJ_Reflection_DeserializeAsync          | Small_1Item     |     658.8 ns |    53.22 ns |     76.33 ns |  1.16 |    0.21 |  0.0153 |       - |       - |     192 B |        0.34 |
| STJ_SourceGen_DeserializeAsync           | Small_1Item     |     571.3 ns |    43.34 ns |     60.76 ns |  1.01 |    0.18 |  0.0153 |       - |       - |     192 B |        0.34 |
|                                          |                 |              |             |              |       |         |         |         |         |           |             |
| PipeReader_ZeroCopyOrPooled              | Large_1000Items | 197,693.1 ns | 9,886.02 ns | 14,490.80 ns |  1.01 |    0.10 | 11.7188 |  3.9063 |       - |  148144 B |        1.00 |
| PipeReader_DefaultSegments               | Large_1000Items | 194,963.2 ns | 3,145.00 ns |  4,510.47 ns |  0.99 |    0.07 | 11.7188 |  4.0283 |       - |  148104 B |        1.00 |
| ContentLength_PooledBuffer_BodyReadAsync | Large_1000Items | 183,193.5 ns | 2,631.94 ns |  3,774.65 ns |  0.93 |    0.07 | 11.4746 |  3.7842 |       - |  144664 B |        0.98 |
| StreamReader_ToString_FromJsonChars      | Large_1000Items | 353,414.5 ns | 2,840.51 ns |  4,251.54 ns |  1.80 |    0.13 | 66.6504 | 66.6504 | 66.6504 |  594571 B |        4.01 |
| STJ_Reflection_DeserializeAsync          | Large_1000Items | 480,446.0 ns | 3,833.21 ns |  5,373.62 ns |  2.44 |    0.17 | 11.2305 |  3.4180 |       - |  145136 B |        0.98 |
| STJ_SourceGen_DeserializeAsync           | Large_1000Items | 463,026.8 ns | 3,696.15 ns |  5,417.77 ns |  2.35 |    0.17 | 11.2305 |  3.4180 |       - |  145136 B |        0.98 |

**Contention:** an unrelated BenchmarkDotNet session in `C:\repos\.local\cb-paper` was running on the same machine. Treat timing and ratios as directional; see the [benchmark README](../README.md#environment).
