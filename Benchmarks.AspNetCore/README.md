# Benchmarks.AspNetCore

Evidence for the design of the generated ASP.NET Core integration (issue #50): single generated
`TextInputFormatter`/`TextOutputFormatter` with a cheap Type -> index dispatch followed by a direct
`JsonConverter` call. Suites A–D use hand-written candidate strategies. Suite E exercises the generated formatters.

Run: `dotnet run -c Release -- --filter "*TypeDispatch*" --job short` (also `*MvcInputFormatterSelection*`, `*MvcOutputFormatterSelection*`, `*BodyRead*`, `*ResponseWrite*`).
Run suite E with `dotnet run -c Release -- --filter "*EndToEnd*"`.
The project defaults to the current working-tree generator (`../JsonSrcGen/JsonSrcGen.csproj`).
Use the `JsonSrcGenProjectPath` environment variable for alternate generator projects, so the override survives BenchmarkDotNet’s rebuild.
Raw reports: [results/](results/).

## Environment

```
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

```

**Caveat:** another unrelated BenchmarkDotNet job (JsonSrcGen investigation, `cb-paper`) was running on the same machine during ALL runs (could not be paused). Sub-nanosecond absolutes and the ShortRun suites (A, B; 3 iterations) are noisy; use the ratios and trends as directional evidence, not exact absolutes. C, D and E used MediumRun (2 launches x 15 iterations).
Payload: model `Item` {int, string (~25 chars), double, bool, DateTime}; Small = 1 item, Large = 1000 items.

## A. Type -> index dispatch (ShortRun)
Baseline = if-chain of `t == typeof(X)` (ratios inside each table are vs. the if-chain at the same position). "PerTypeFormatterScan" = list of N objects with virtual `CanRead(Type)`, scanned linearly like MVC.

### N = 1

| Method               | Pos   | Mean       | Error      | StdDev    | Median     | Ratio | RatioSD |
|--------------------- |------ |-----------:|-----------:|----------:|-----------:|------:|--------:|
| Dictionary           | First | 12.1594 ns | 18.8708 ns | 1.0344 ns | 12.6969 ns | 43.64 |   24.57 |
| FrozenDictionary     | First |  3.6879 ns |  3.5704 ns | 0.1957 ns |  3.7774 ns | 13.24 |    7.40 |
| ConcurrentDictionary | First |  5.0757 ns |  3.6525 ns | 0.2002 ns |  5.0228 ns | 18.22 |   10.17 |
| PerTypeFormatterScan | First |  1.0809 ns |  3.2829 ns | 0.1799 ns |  1.1759 ns |  3.88 |    2.25 |
| IfChain              | First |  0.3488 ns |  2.9845 ns | 0.1636 ns |  0.4413 ns |  1.25 |    0.90 |
|                      |       |            |            |           |            |       |         |
| Dictionary           | Last  | 12.2969 ns | 14.9038 ns | 0.8169 ns | 12.1817 ns | 38.79 |   35.62 |
| FrozenDictionary     | Last  |  3.1275 ns | 27.4008 ns | 1.5019 ns |  2.4495 ns |  9.87 |   10.53 |
| ConcurrentDictionary | Last  |  7.6793 ns | 20.2840 ns | 1.1118 ns |  7.1987 ns | 24.22 |   22.53 |
| PerTypeFormatterScan | Last  |  1.3821 ns |  5.6503 ns | 0.3097 ns |  1.2611 ns |  4.36 |    4.14 |
| IfChain              | Last  |  0.5992 ns |  7.5051 ns | 0.4114 ns |  0.7130 ns |  1.89 |    2.28 |
|                      |       |            |            |           |            |       |         |
| Dictionary           | Miss  |  8.3772 ns | 20.7450 ns | 1.1371 ns |  8.6828 ns | 37.08 |   26.37 |
| FrozenDictionary     | Miss  |  3.7128 ns |  6.4700 ns | 0.3546 ns |  3.6238 ns | 16.43 |   11.57 |
| ConcurrentDictionary | Miss  |  3.7214 ns |  2.4343 ns | 0.1334 ns |  3.6681 ns | 16.47 |   11.50 |
| PerTypeFormatterScan | Miss  |  1.4569 ns |  4.7236 ns | 0.2589 ns |  1.4089 ns |  6.45 |    4.65 |
| IfChain              | Miss  |  0.7408 ns | 18.2993 ns | 1.0030 ns |  0.1907 ns |  3.28 |    5.14 |

### N = 4

| Method               | Pos   | Mean       | Error      | StdDev    | Ratio | RatioSD |
|--------------------- |------ |-----------:|-----------:|----------:|------:|--------:|
| Dictionary           | First |  8.7398 ns | 21.5931 ns | 1.1836 ns |     ? |       ? |
| FrozenDictionary     | First |  4.0651 ns | 16.6592 ns | 0.9131 ns |     ? |       ? |
| ConcurrentDictionary | First |  5.4026 ns |  1.3023 ns | 0.0714 ns |     ? |       ? |
| PerTypeFormatterScan | First |  1.1464 ns |  1.8410 ns | 0.1009 ns |     ? |       ? |
| IfChain              | First |  0.0928 ns |  1.8236 ns | 0.1000 ns |     ? |       ? |
|                      |       |            |            |           |       |         |
| Dictionary           | Last  |  8.5925 ns | 12.8131 ns | 0.7023 ns |  9.39 |    0.90 |
| FrozenDictionary     | Last  |  7.3010 ns |  2.3840 ns | 0.1307 ns |  7.98 |    0.53 |
| ConcurrentDictionary | Last  |  6.4699 ns |  3.1632 ns | 0.1734 ns |  7.07 |    0.48 |
| PerTypeFormatterScan | Last  | 14.5756 ns |  6.4757 ns | 0.3550 ns | 15.93 |    1.08 |
| IfChain              | Last  |  0.9186 ns |  1.2983 ns | 0.0712 ns |  1.00 |    0.09 |
|                      |       |            |            |           |       |         |
| Dictionary           | Miss  |  7.9084 ns |  2.4902 ns | 0.1365 ns |  8.38 |    0.82 |
| FrozenDictionary     | Miss  |  7.8054 ns |  0.3821 ns | 0.0209 ns |  8.27 |    0.80 |
| ConcurrentDictionary | Miss  |  5.2243 ns | 17.8244 ns | 0.9770 ns |  5.53 |    1.05 |
| PerTypeFormatterScan | Miss  | 14.5016 ns |  6.0301 ns | 0.3305 ns | 15.36 |    1.52 |
| IfChain              | Miss  |  0.9520 ns |  1.8931 ns | 0.1038 ns |  1.01 |    0.14 |

### N = 8

| Method               | Pos   | Mean       | Error      | StdDev    | Ratio  | RatioSD |
|--------------------- |------ |-----------:|-----------:|----------:|-------:|--------:|
| Dictionary           | First |  8.8595 ns |  7.0857 ns | 0.3884 ns | 102.13 |   58.32 |
| FrozenDictionary     | First |  7.5310 ns |  8.2049 ns | 0.4497 ns |  86.81 |   49.69 |
| ConcurrentDictionary | First |  4.6202 ns |  1.3692 ns | 0.0750 ns |  53.26 |   30.34 |
| PerTypeFormatterScan | First |  1.1140 ns |  1.7221 ns | 0.0944 ns |  12.84 |    7.39 |
| IfChain              | First |  0.1174 ns |  1.3719 ns | 0.0752 ns |   1.35 |    1.15 |
|                      |       |            |            |           |        |         |
| Dictionary           | Last  |  8.1105 ns | 27.7656 ns | 1.5219 ns |   7.37 |    1.45 |
| FrozenDictionary     | Last  |  7.0785 ns |  2.9200 ns | 0.1601 ns |   6.43 |    0.71 |
| ConcurrentDictionary | Last  |  4.8248 ns |  5.2645 ns | 0.2886 ns |   4.38 |    0.53 |
| PerTypeFormatterScan | Last  | 24.3691 ns |  4.2037 ns | 0.2304 ns |  22.14 |    2.42 |
| IfChain              | Last  |  1.1116 ns |  2.3837 ns | 0.1307 ns |   1.01 |    0.15 |
|                      |       |            |            |           |        |         |
| Dictionary           | Miss  |  5.7575 ns | 13.0587 ns | 0.7158 ns |   2.32 |    0.81 |
| FrozenDictionary     | Miss  |  7.0290 ns | 11.7488 ns | 0.6440 ns |   2.83 |    0.97 |
| ConcurrentDictionary | Miss  |  2.9677 ns |  2.1268 ns | 0.1166 ns |   1.19 |    0.40 |
| PerTypeFormatterScan | Miss  | 24.2590 ns |  0.9100 ns | 0.0499 ns |   9.76 |    3.25 |
| IfChain              | Miss  |  2.7067 ns | 15.6643 ns | 0.8586 ns |   1.09 |    0.48 |

### N = 16

| Method               | Pos   | Mean       | Error      | StdDev    | Ratio | RatioSD |
|--------------------- |------ |-----------:|-----------:|----------:|------:|--------:|
| Dictionary           | First |  8.9362 ns | 12.0530 ns | 0.6607 ns | 15.05 |    8.24 |
| FrozenDictionary     | First | 11.2696 ns | 49.8527 ns | 2.7326 ns | 18.98 |   11.23 |
| ConcurrentDictionary | First |  6.4196 ns | 28.8730 ns | 1.5826 ns | 10.81 |    6.42 |
| PerTypeFormatterScan | First |  0.9080 ns |  3.4392 ns | 0.1885 ns |  1.53 |    0.89 |
| IfChain              | First |  0.7646 ns |  7.8839 ns | 0.4321 ns |  1.29 |    0.99 |
|                      |       |            |            |           |       |         |
| Dictionary           | Last  |  7.7190 ns | 10.4522 ns | 0.5729 ns |  1.97 |    0.16 |
| FrozenDictionary     | Last  |  9.1864 ns | 31.5561 ns | 1.7297 ns |  2.34 |    0.40 |
| ConcurrentDictionary | Last  |  4.3471 ns |  0.4510 ns | 0.0247 ns |  1.11 |    0.06 |
| PerTypeFormatterScan | Last  | 50.1456 ns |  3.4437 ns | 0.1888 ns | 12.77 |    0.63 |
| IfChain              | Last  |  3.9344 ns |  4.2455 ns | 0.2327 ns |  1.00 |    0.07 |
|                      |       |            |            |           |       |         |
| Dictionary           | Miss  |  7.1770 ns |  0.7954 ns | 0.0436 ns |  1.96 |    0.03 |
| FrozenDictionary     | Miss  |  6.8245 ns |  4.8581 ns | 0.2663 ns |  1.86 |    0.07 |
| ConcurrentDictionary | Miss  |  3.9318 ns |  4.1767 ns | 0.2289 ns |  1.07 |    0.06 |
| PerTypeFormatterScan | Miss  | 56.8794 ns | 13.7010 ns | 0.7510 ns | 15.51 |    0.32 |
| IfChain              | Miss  |  3.6678 ns |  1.3316 ns | 0.0730 ns |  1.00 |    0.02 |

### N = 32

| Method               | Pos   | Mean        | Error      | StdDev    | Ratio | RatioSD |
|--------------------- |------ |------------:|-----------:|----------:|------:|--------:|
| Dictionary           | First |   8.8747 ns |  1.7821 ns | 0.0977 ns | 55.50 |   20.26 |
| FrozenDictionary     | First |   8.0621 ns |  3.4904 ns | 0.1913 ns | 50.42 |   18.43 |
| ConcurrentDictionary | First |   6.0502 ns | 10.6115 ns | 0.5817 ns | 37.84 |   14.20 |
| PerTypeFormatterScan | First |   1.0485 ns |  0.4033 ns | 0.0221 ns |  6.56 |    2.40 |
| IfChain              | First |   0.1808 ns |  1.4004 ns | 0.0768 ns |  1.13 |    0.60 |
|                      |       |             |            |           |       |         |
| Dictionary           | Last  |   7.3073 ns |  0.6298 ns | 0.0345 ns |  0.76 |    0.03 |
| FrozenDictionary     | Last  |   9.9735 ns | 14.5536 ns | 0.7977 ns |  1.04 |    0.08 |
| ConcurrentDictionary | Last  |   4.9092 ns |  4.7108 ns | 0.2582 ns |  0.51 |    0.03 |
| PerTypeFormatterScan | Last  | 118.9474 ns | 18.0104 ns | 0.9872 ns | 12.38 |    0.43 |
| IfChain              | Last  |   9.6180 ns |  6.8098 ns | 0.3733 ns |  1.00 |    0.05 |
|                      |       |             |            |           |       |         |
| Dictionary           | Miss  |   9.0897 ns | 13.4839 ns | 0.7391 ns |  1.24 |    0.09 |
| FrozenDictionary     | Miss  |   6.2545 ns |  3.5051 ns | 0.1921 ns |  0.85 |    0.02 |
| ConcurrentDictionary | Miss  |   3.2440 ns |  0.6433 ns | 0.0353 ns |  0.44 |    0.01 |
| PerTypeFormatterScan | Miss  | 115.5192 ns | 27.9523 ns | 1.5322 ns | 15.70 |    0.22 |
| IfChain              | Miss  |   7.3605 ns |  1.2436 ns | 0.0682 ns |  1.00 |    0.01 |

### N = 64

| Method               | Pos   | Mean        | Error      | StdDev    | Ratio | RatioSD |
|--------------------- |------ |------------:|-----------:|----------:|------:|--------:|
| Dictionary           | First |   9.6179 ns |  0.6691 ns | 0.0367 ns | 20.76 |    3.31 |
| FrozenDictionary     | First |   7.9129 ns |  1.0335 ns | 0.0567 ns | 17.08 |    2.73 |
| ConcurrentDictionary | First |   6.5358 ns | 19.9480 ns | 1.0934 ns | 14.11 |    3.06 |
| PerTypeFormatterScan | First |   1.1635 ns |  0.5992 ns | 0.0328 ns |  2.51 |    0.41 |
| IfChain              | First |   0.4734 ns |  1.5064 ns | 0.0826 ns |  1.02 |    0.23 |
|                      |       |             |            |           |       |         |
| Dictionary           | Last  |   8.7738 ns |  1.3975 ns | 0.0766 ns |  0.67 |    0.02 |
| FrozenDictionary     | Last  |   7.2217 ns |  1.6634 ns | 0.0912 ns |  0.55 |    0.02 |
| ConcurrentDictionary | Last  |   4.4802 ns |  1.1665 ns | 0.0639 ns |  0.34 |    0.01 |
| PerTypeFormatterScan | Last  | 209.7929 ns | 44.1382 ns | 2.4194 ns | 15.98 |    0.59 |
| IfChain              | Last  |  13.1427 ns |  9.5873 ns | 0.5255 ns |  1.00 |    0.05 |
|                      |       |             |            |           |       |         |
| Dictionary           | Miss  |   6.1477 ns |  0.6667 ns | 0.0365 ns |  0.47 |    0.00 |
| FrozenDictionary     | Miss  |   5.5976 ns |  2.5156 ns | 0.1379 ns |  0.43 |    0.01 |
| ConcurrentDictionary | Miss  |   3.0947 ns |  3.3607 ns | 0.1842 ns |  0.24 |    0.01 |
| PerTypeFormatterScan | Miss  | 210.2118 ns | 46.4172 ns | 2.5443 ns | 16.11 |    0.19 |
| IfChain              | Miss  |  13.0469 ns |  1.4589 ns | 0.0800 ns |  1.00 |    0.01 |

## B. MVC formatter selection (ShortRun, real MVC types)
Input: loop over the formatter list calling `CanRead(InputFormatterContext)` (as the body model binder does). Output: MVC's `DefaultOutputFormatterSelector`.

### Input

| Method                           | N  | Pos   | Mean     | Error      | StdDev   | Ratio | RatioSD |
|--------------------------------- |--- |------ |---------:|-----------:|---------:|------:|--------:|
| SingleFormatter_IfChain          | 1  | First | 378.7 ns |   219.2 ns | 12.02 ns |  1.00 |    0.04 |
| SingleFormatter_FrozenDictionary | 1  | First | 405.3 ns |   533.0 ns | 29.22 ns |  1.07 |    0.07 |
| N_GenericFormatters              | 1  | First | 313.0 ns |   573.6 ns | 31.44 ns |  0.83 |    0.08 |
|                                  |    |       |          |            |          |       |         |
| SingleFormatter_IfChain          | 1  | Last  | 298.2 ns |   686.8 ns | 37.65 ns |  1.01 |    0.15 |
| SingleFormatter_FrozenDictionary | 1  | Last  | 462.1 ns |   856.5 ns | 46.95 ns |  1.57 |    0.21 |
| N_GenericFormatters              | 1  | Last  | 339.8 ns |   259.2 ns | 14.21 ns |  1.15 |    0.13 |
|                                  |    |       |          |            |          |       |         |
| SingleFormatter_IfChain          | 8  | First | 273.8 ns |   216.2 ns | 11.85 ns |  1.00 |    0.05 |
| SingleFormatter_FrozenDictionary | 8  | First | 331.6 ns |   542.5 ns | 29.74 ns |  1.21 |    0.10 |
| N_GenericFormatters              | 8  | First | 431.4 ns | 1,304.1 ns | 71.48 ns |  1.58 |    0.23 |
|                                  |    |       |          |            |          |       |         |
| SingleFormatter_IfChain          | 8  | Last  | 297.4 ns |   161.5 ns |  8.85 ns |  1.00 |    0.04 |
| SingleFormatter_FrozenDictionary | 8  | Last  | 315.8 ns |   582.0 ns | 31.90 ns |  1.06 |    0.10 |
| N_GenericFormatters              | 8  | Last  | 544.7 ns |   492.2 ns | 26.98 ns |  1.83 |    0.09 |
|                                  |    |       |          |            |          |       |         |
| SingleFormatter_IfChain          | 32 | First | 485.2 ns |   140.3 ns |  7.69 ns |  1.00 |    0.02 |
| SingleFormatter_FrozenDictionary | 32 | First | 396.0 ns |   535.1 ns | 29.33 ns |  0.82 |    0.05 |
| N_GenericFormatters              | 32 | First | 341.9 ns |   674.4 ns | 36.97 ns |  0.70 |    0.07 |
|                                  |    |       |          |            |          |       |         |
| SingleFormatter_IfChain          | 32 | Last  | 306.6 ns |   269.2 ns | 14.76 ns |  1.00 |    0.06 |
| SingleFormatter_FrozenDictionary | 32 | Last  | 309.4 ns |   118.2 ns |  6.48 ns |  1.01 |    0.05 |
| N_GenericFormatters              | 32 | Last  | 587.1 ns |   381.7 ns | 20.92 ns |  1.92 |    0.10 |

### Output

| Method                           | N  | Pos   | Mean       | Error       | StdDev    | Ratio | RatioSD |
|--------------------------------- |--- |------ |-----------:|------------:|----------:|------:|--------:|
| SingleFormatter_IfChain          | 1  | First |   661.7 ns |   987.12 ns |  54.11 ns |  1.00 |    0.10 |
| SingleFormatter_FrozenDictionary | 1  | First |   612.6 ns | 1,630.35 ns |  89.36 ns |  0.93 |    0.14 |
| N_GenericFormatters              | 1  | First |   837.6 ns | 1,928.95 ns | 105.73 ns |  1.27 |    0.17 |
|                                  |    |       |            |             |           |       |         |
| SingleFormatter_IfChain          | 1  | Last  |   594.9 ns |   627.79 ns |  34.41 ns |  1.00 |    0.07 |
| SingleFormatter_FrozenDictionary | 1  | Last  |   602.4 ns |    75.10 ns |   4.12 ns |  1.01 |    0.05 |
| N_GenericFormatters              | 1  | Last  |   835.5 ns |   586.83 ns |  32.17 ns |  1.41 |    0.08 |
|                                  |    |       |            |             |           |       |         |
| SingleFormatter_IfChain          | 8  | First | 1,012.6 ns |    53.58 ns |   2.94 ns |  1.00 |    0.00 |
| SingleFormatter_FrozenDictionary | 8  | First |   915.4 ns |   477.58 ns |  26.18 ns |  0.90 |    0.02 |
| N_GenericFormatters              | 8  | First |   960.5 ns |    49.90 ns |   2.74 ns |  0.95 |    0.00 |
|                                  |    |       |            |             |           |       |         |
| SingleFormatter_IfChain          | 8  | Last  |   968.0 ns |   136.04 ns |   7.46 ns |  1.00 |    0.01 |
| SingleFormatter_FrozenDictionary | 8  | Last  |   543.7 ns |   192.06 ns |  10.53 ns |  0.56 |    0.01 |
| N_GenericFormatters              | 8  | Last  | 1,191.5 ns | 3,712.95 ns | 203.52 ns |  1.23 |    0.18 |
|                                  |    |       |            |             |           |       |         |
| SingleFormatter_IfChain          | 32 | First |   656.2 ns |   680.35 ns |  37.29 ns |  1.00 |    0.07 |
| SingleFormatter_FrozenDictionary | 32 | First |   768.5 ns | 1,615.58 ns |  88.56 ns |  1.17 |    0.13 |
| N_GenericFormatters              | 32 | First |   712.6 ns | 2,652.16 ns | 145.37 ns |  1.09 |    0.20 |
|                                  |    |       |            |             |           |       |         |
| SingleFormatter_IfChain          | 32 | Last  |   669.3 ns |   404.84 ns |  22.19 ns |  1.00 |    0.04 |
| SingleFormatter_FrozenDictionary | 32 | Last  |   629.4 ns |   561.01 ns |  30.75 ns |  0.94 |    0.05 |
| N_GenericFormatters              | 32 | Last  | 1,610.4 ns | 4,531.97 ns | 248.41 ns |  2.41 |    0.33 |

## C. Request body read + deserialize (MediumRun)
The pipe variants create a `PipeReader` per invocation from a `MemoryStream`, which is pessimistic.
The shipped formatter uses Kestrel’s existing `Request.BodyReader`: a complete single-segment UTF-8 body is parsed without a copy. Otherwise it consumes reads into a pooled buffer, requesting the exact Content-Length when known (the pool may return a larger array), or growing the buffer as needed for unknown-length bodies.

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

## D. Response write (MediumRun)
Output goes to a reused MemoryStream (via a reused `PipeWriter` for the first variant).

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

## E. MVC echo over TestServer (MediumRun)

Three in-memory MVC apps run the same controller, with default STJ reflection, STJ source-generated metadata, or `AddJsonSrcGen()`. Each operation POSTs the same pre-encoded JSON bytes and reads the entire response as bytes. Setup verifies the successful echo against the original values for each host’s wire naming convention (STJ’s default camelCase vs. JsonSrcGen’s PascalCase), and checks that the generated input and output formatters are first in MVC’s lists. This measures client, server and MVC overhead, not sockets or Kestrel.

| Formatter | Small (105 B) mean | Small allocated | Large (110,393 B) mean | Large allocated |
| --- | ---: | ---: | ---: | ---: |
| STJ reflection | 119.02 µs | 14.66 KB | 1,669.14 µs | 381.41 KB |
| STJ source-gen | 109.12 µs | 14.65 KB | 1,178.37 µs | 381.62 KB |
| JsonSrcGen | 53.14 µs | 14.46 KB | 764.46 µs | 380.66 KB |

[Full Suite E report](results/Benchmarks.AspNetCore.EndToEnd-report-github.md). Small-case standard deviations were 26–42 µs under contention; do not extrapolate the latency ratios to production.

## Conclusions

1. **Use one formatter, not N generic formatters.** At N=32, last-hit MVC selection with N generic formatters cost 1.9× (input) and 2.4× (output) the time for a single formatter.
2. **Use an if-chain through 16 root types and a `FrozenDictionary<Type,int>` above 16.** The chain wins clearly at 16 (~4 ns for last hit/miss vs. ~7–9 ns frozen), approaches frozen at 32 (~7–10 ns for either), then loses at 64 (~13 ns vs. ~6–7 ns). The crossover is approximately 16–32 for late hits/misses; 16 is the conservative cutoff to limit worst-case scans and generated method size. Early hits still favor the chain; dispatch alone is a small part of MVC overhead.
3. **Read from `BodyReader`, without copying a complete single-segment UTF-8 body.** Otherwise copy into a pooled buffer sized from Content-Length when available. Suite C’s per-call reader setup is not a cost of this implementation. Both hand-written UTF-8 paths outperformed the naive string path and STJ async deserialization for the large payload.
4. **Write the UTF-8 span before awaiting a flush.** Suite D’s large-payload `PipeWriter` write was 199 µs with no measured allocations, versus 275 µs and 110 KB for copying to an array and writing to a stream. The span comes from a thread-static builder and cannot be carried across an await.
5. **In-memory MVC echo favored JsonSrcGen in this run.** The large request took 46% of the STJ reflection mean and 65% of the STJ source-gen mean, with nearly identical whole-request allocations. This is not a Kestrel throughput result or a substitute for the direct-converter regression check.

See [REGRESSION.md](REGRESSION.md) for the separate direct-converter comparison against master.
