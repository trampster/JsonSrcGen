# Benchmarks.AspNetCore

Evidence for the generated ASP.NET Core integration (issue #50 / PR #76): one generated `TextInputFormatter`/`TextOutputFormatter` pair
(`JsonSrcGenInputFormatter`/`JsonSrcGenOutputFormatter`, template `JsonSrcGen/AspNetCoreFormatters.cs.template`) with a type -> index dispatch and a direct `JsonConverter` call.
This round replaces the earlier hand-written-candidate suites (review finding S8): the read, write and end-to-end suites now call the **real generated formatters**.

## Review follow-up: completed reads, Windows recheck, and Linux/load

The tables below this section are historical; do not treat their relative rankings as a post-change rerun.

### Windows MediumRun (.NET 10.0.15)

The [completed-read fixture](results/followup-windows-completed-bdn.md) presents the identical contiguous body to the generated formatter in two ways. Setup checks the parsed model and observes `ArrayPoolEventSource.BufferRented` outside timing: completed with data takes one read and **zero rents**; incomplete with data followed by an empty completed read takes two reads and **one rent**. This proves the contiguous zero-copy branch was exercised, not that transport reads normally reach it. Managed bytes are identical because the alternative rents from a warm pool.

| Payload | Copy mean | Completed mean | Allocated either way |
|---|---:|---:|---:|
| Small (110 B) | 0.980 µs | 0.738 µs | 232 B |
| Large (115,393 B) | 351.2 µs | 325.6 µs | 144,704 B |

The completed fixture was faster by point estimate (25% small, 7% large), but both cases were noisy; the run is stronger evidence for eliminating the rent/copy than for a specific speedup.

The Windows MediumRun recheck covers all 16 ShippedFormatterRead cases, split by method: [shipped](results/followup-windows-read-bdn.md), [hand stream](results/followup-windows-read-hand-bdn.md), [STJ reflection](results/followup-windows-read-stjreflection-bdn.md), and [STJ source-gen](results/followup-windows-read-stjsourcegen-bdn.md). All measured shipped read means were lower than the STJ means, but separate runs limit the accuracy of the ratios. The historical comparison below lists the shipped rows. **Bold** marks an observed increase >10%. CL in read rows means *request* Content-Length.

All 36 Kestrel cases also finished: [shipped](results/followup-windows-kestrel-bdn.md), [STJ hosts](results/followup-windows-kestrel-stj-bdn.md), [pipe framing controls](results/followup-windows-kestrel-pipe-bdn.md), [hand-reader controls](results/followup-windows-kestrel-hand-bdn.md), and [ToArray controls](results/followup-windows-kestrel-toarray-bdn.md). Shipped beat both STJ hosts on Large by point estimate (fixed: 1.364 vs 1.855–2.429 ms; chunked: 1.023 vs 1.468–1.510 ms), but not on Small (fixed: 302 vs 222–297 µs; chunked: 336 vs 245–292 µs). Small shipped-read/hand-output controls ran at 113–121 µs in a separate batch; they share the shipped input path, so the Small old/new difference is not sufficient to attribute the slowdown to the reader. The Windows pipe controls reproduced a Large mean penalty with response Content-Length (fixed 2.347 vs 1.984 ms; chunked 3.057 vs 1.195 ms); the no-header ToArray control allocated 489–492 KiB vs 376–379 KiB shipped.

| Case | Historical mean (µs) | Follow-up mean (µs) | Change | Follow-up allocation |
|---|---:|---:|---:|---:|
| Read Small, no CL | 0.887 | 1.225 | **+38%** | 776 B |
| Read Small, CL | 0.922 | 1.176 | **+28%** | 776 B |
| Read Large, no CL | 206.760 | 289.635 | **+40%** | 145,248 B |
| Read Large, CL | 200.386 | 344.578 | **+72%** | 145,248 B |
| Kestrel Small, fixed | 119.8 | 301.5 | **+152%** | 6.95 KiB |
| Kestrel Small, chunked | 150.2 | 336.1 | **+124%** | 8.04 KiB |
| Kestrel Large, fixed | 1,151.6 | 1,363.7 | **+18%** | 376.10 KiB |
| Kestrel Large, chunked | 961.9 | 1,023.1 | +6% | 379.18 KiB |

These are regression **flags**, not a causal estimate of the read change: the historical build was not interleaved, BDN found multimodal cases, and the same machine showed large run-to-run drift. The unchanged hand-stream control also rose to 265.171/338.718 µs for Large without/with request CL (historical 207.509/201 µs), supporting a substantial common environment effect. The shipped Large means are 9% and 2% above the hand control in these separate runs. Read allocations were unchanged. The new strategy can rent and copy again as an incomplete body grows rather than pre-sizing from the declared length; unchanged managed allocations do not rule out that cost. An alternating old/new run with identical fixtures and contemporaneous controls is needed to isolate it.

### 64 concurrent clients

[Windows load: 24 rows](results/followup-windows-load.md) · [WSL2 Linux load: 24 rows](results/followup-linux-load.md). Both runs per host/configuration use 5 s warmup and a 15 s request-start window, draining in-flight requests before taking end stats. HTTP/1.1 keeps connections alive; cleartext HTTP/2 multiplexes 64 workers over one connection. Server allocations are approximate process-wide GC deltas per attempt; client and server run on the same machine. Percentiles are full echo round-trip times, not just JSON. Host order was fixed; hardware and scheduling drift are confounded with host order.

- **Windows:** JsonSrcGen led throughput in both HTTP/1.1 passes for each size, most clearly on Large (2,244/475 req/s vs the best STJ result of 1,430/270). HTTP/2 was mixed: Small lost to STJ source-gen in run 1 (46,869 vs 56,206 req/s), and Large narrowly lost to STJ reflection in run 1 (1,013 vs 1,024 req/s). Small HTTP/1.1 and Large HTTP/1.1 absolute throughput varied several-fold; don't generalize these margins. No errors.
- **WSL2:** JsonSrcGen led throughput in both runs of all four combinations and used less server memory per request. It did **not** always win p99 (e.g. Large HTTP/1.1 run 1: 195.56 vs reflection's 170.77 ms). Large HTTP/2 reflection run 1 recorded one ~60 s timeout; draining that request depressed measured req/s to 249 vs 1,047 on the repeat. Keep that row but don't use it as a normal throughput comparison.

### Is the response Content-Length stall Windows-only?

[Linux probe](results/followup-linux-probe.md) and [Windows probe](results/followup-windows-probe.txt), each 2,000 samples per pass. For Large with a fixed-length **request**, the hand pipe controls differ only by adding a **response** Content-Length: Windows p90 was 15.23 ms with the header vs 7.73 ms without (added-header repeat 11.11 ms; shipped repeat 1.70 ms); Ubuntu/WSL2 p90 was 0.92 vs 0.96 ms (added-header repeat 1.16 ms). The fixed-request stall reproduced on this Windows host, not in this Linux environment; this doesn't establish a universal OS boundary or mechanism. Large chunked requests were noisier. On WSL2 Large fixed, shipped p50/p90/p99 was 0.63/0.97/1.78 ms vs 1.06/1.48/2.40 for STJ source-gen and 1.65/4.96/6.08 for the initial STJ reflection pass (repeat 0.97/1.34/2.18). Small fixed and Large chunked do not show a consistent shipped win across percentiles and passes.

**Contention:** the preflight command-line check found no foreign `cb-paper`/`cb-head` BDN process (zero wait) before each of the completed-read, read, Kestrel, Windows probe/load and WSL2 probe/load suites. This was not continuous monitoring and does not rule out other load, thermal drift or WSL scheduling noise.

## Historical benchmark suites

| Suite | Class | What it measures |
|---|---|---|
| A | `TypeDispatchN01..N64` | type -> index dispatch strategies (micro) |
| B | `MvcInputFormatterSelection`, `MvcOutputFormatterSelection` | MVC's formatter selection with 1 vs N formatters, real MVC types |
| Read | `ShippedFormatterRead` | real `JsonSrcGenInputFormatter.ReadAsync(InputFormatterContext)` vs hand variant vs STJ formatter |
| Write | `ShippedFormatterWrite` | real `JsonSrcGenOutputFormatter.WriteAsync(OutputFormatterWriteContext)` vs hand variants vs STJ formatter |
| Kestrel | `Kestrel` | real Kestrel on 127.0.0.1 (HTTP/1.1), MVC echo controller, shared keep-alive `HttpClient` |

Run (BDN children need the same SDK/runtime as the parent; with the repo-local toolchain set `DOTNET_ROOT` and put it first on PATH):
`dotnet run -c Release -- --filter "*Kestrel*"` (also `*ShippedFormatterRead*`, `*ShippedFormatterWrite*`, `*MvcInput*` `*MvcOutput*`, `*TypeDispatch*`).
`dotnet run -c Release -- --probe` runs a stopwatch-percentile diagnostic over sequential Kestrel round trips (large payload).
All suites use `[MediumRunJob]` (2 launches x 15 iterations, 10 warm-ups). The project uses the working-tree generator (`../JsonSrcGen/JsonSrcGen.csproj`; override with `JsonSrcGenProjectPath`).
Raw reports (Kestrel was rerun after dropping the response header; other suites are from the original run; `results/regression/` and [REGRESSION.md](REGRESSION.md) are untouched): [results/](results/).

## Environment

```
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2
WarmupCount=10
```

Hand-written candidate formatters live in [Harness.cs](Harness.cs); they register the same 3 media types and 2 encodings as the shipped ones.
Payload: model `Item` {int, string (renamed on the wire with `[JsonName("item_name")]`/`[JsonPropertyName("item_name")]`), double, bool, DateTime}. Small = 1 item (~120 B request), Large = 1000 items (~115 KB).

### Machine contention (checked before each suite)

Before each suite a script checked `Get-CimInstance Win32_Process -Filter "Name='dotnet.exe'"` for foreign BenchmarkDotNet processes (cb-paper/cb-head/BDN command lines; idle MSBuild nodes ignored) and re-checked after it. No foreign BDN process was found at any point; no waiting was necessary.

| Suite | Finished | Wall time | Contention |
|---|---|---|---|
| Kestrel (before dropping Content-Length) | 19:34 | 21 min | quiet at start and end |
| Kestrel (current) | 22:49 EST, 2026-11-28 | ~20 min | quiet at start and end |
| Read + Write | 19:50 | 17 min | quiet at start and end |
| B (MVC selection) | 20:27 | 37 min | quiet at start and end |
| A (type dispatch) | 22:22 | 1 h 55 min | quiet at start and end |

An identical-code preliminary run of Kestrel/Read/Write (also quiet) is not kept, but is cited where it disagrees: absolute numbers drifted by up to ~45% between the two runs on this laptop (e.g. small read 604 vs 887 ns, no foreign BDN). Treat absolutes as ±30%; ratios inside one table are more stable. The Kestrel small-payload rows have StdDev 10-25% of the mean, so differences below ~25% there are not significant.
Setups verify behaviour first: every formatter returns the expected value / output; Kestrel hosts check formatter registration order, wire casing (JsonSrcGen keeps CLR names, MVC's STJ is camelCase; both honour `item_name`), that the shipped input formatter produced its own model-state error on malformed JSON, and call counts for the hand formatters.

## Read: real `JsonSrcGenInputFormatter` (MediumRun)

The body is a `StreamPipeReader` with 4 KB segments (Kestrel's block size), exposed as `Request.BodyReader` and, via `AsStream`, as `Request.Body`; the `InputFormatterContext` has real `ModelMetadata` (`EmptyModelMetadataProvider`) and a `ModelStateDictionary`. The reader is created per invocation for every variant.
`Hand_StreamToContentLengthPooledBuffer` = hand `TextInputFormatter` reading `Request.Body` into one Content-Length-sized pooled buffer (growing buffer when chunked). STJ = MVC's `SystemTextJsonInputFormatter` (reflection, and with `JsonSerializerContext`).

| Method                                 | Payload         | ContentLength | Mean         | Error        | StdDev       | Median       | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|--------------------------------------- |---------------- |-------------- |-------------:|-------------:|-------------:|-------------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Shipped_JsonSrcGenInputFormatter**       | **Small_1Item**     | **False**         |     **887.0 ns** |    **105.05 ns** |    **147.26 ns** |     **785.0 ns** |  **1.02** |    **0.23** |  **0.0610** |      **-** |     **776 B** |        **1.00** |
| Hand_StreamToContentLengthPooledBuffer | Small_1Item     | False         |     875.2 ns |     70.86 ns |    103.87 ns |     809.5 ns |  1.01 |    0.19 |  0.0610 |      - |     776 B |        1.00 |
| STJ_InputFormatter_Reflection          | Small_1Item     | False         |   1,643.8 ns |     41.54 ns |     59.57 ns |   1,629.8 ns |  1.90 |    0.29 |  0.0839 |      - |    1072 B |        1.38 |
| STJ_InputFormatter_SourceGen           | Small_1Item     | False         |   1,595.4 ns |     22.49 ns |     32.96 ns |   1,590.0 ns |  1.84 |    0.28 |  0.0839 |      - |    1072 B |        1.38 |
|                                        |                 |               |              |              |              |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Small_1Item**     | **True**          |     **922.2 ns** |    **142.37 ns** |    **208.68 ns** |     **812.3 ns** |  **1.04** |    **0.29** |  **0.0610** |      **-** |     **776 B** |        **1.00** |
| Hand_StreamToContentLengthPooledBuffer | Small_1Item     | True          |     726.0 ns |     13.25 ns |     18.14 ns |     728.5 ns |  0.82 |    0.14 |  0.0610 |      - |     776 B |        1.00 |
| STJ_InputFormatter_Reflection          | Small_1Item     | True          |   1,658.4 ns |     21.37 ns |     30.65 ns |   1,661.3 ns |  1.87 |    0.31 |  0.0839 |      - |    1072 B |        1.38 |
| STJ_InputFormatter_SourceGen           | Small_1Item     | True          |   1,682.9 ns |     38.04 ns |     55.76 ns |   1,659.4 ns |  1.89 |    0.32 |  0.0839 |      - |    1072 B |        1.38 |
|                                        |                 |               |              |              |              |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Large_1000Items** | **False**         | **206,760.3 ns** |  **1,892.04 ns** |  **2,652.38 ns** | **206,010.3 ns** |  **1.00** |    **0.02** | **11.4746** | **4.1504** |  **145248 B** |        **1.00** |
| Hand_StreamToContentLengthPooledBuffer | Large_1000Items | False         | 207,508.7 ns |  2,575.07 ns |  3,609.89 ns | 206,571.6 ns |  1.00 |    0.02 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| STJ_InputFormatter_Reflection          | Large_1000Items | False         | 557,135.6 ns | 24,276.41 ns | 36,335.79 ns | 543,763.2 ns |  2.70 |    0.18 |  9.7656 | 3.9063 |  146743 B |        1.01 |
| STJ_InputFormatter_SourceGen           | Large_1000Items | False         | 520,994.0 ns |  7,228.87 ns | 10,819.83 ns | 521,943.9 ns |  2.52 |    0.06 | 11.2305 | 4.8828 |  146743 B |        1.01 |
|                                        |                 |               |              |              |              |              |       |         |         |        |           |             |
| **Shipped_JsonSrcGenInputFormatter**       | **Large_1000Items** | **True**          | **200,385.6 ns** |  **4,479.80 ns** |  **6,280.05 ns** | **201,238.1 ns** |  **1.00** |    **0.05** | **11.4746** | **4.1504** |  **145248 B** |        **1.00** |
| Hand_StreamToContentLengthPooledBuffer | Large_1000Items | True          | 200,623.3 ns |  1,926.05 ns |  2,762.29 ns | 201,179.8 ns |  1.00 |    0.04 | 11.4746 | 4.1504 |  145248 B |        1.00 |
| STJ_InputFormatter_Reflection          | Large_1000Items | True          | 527,881.7 ns |  5,930.00 ns |  8,504.63 ns | 528,866.0 ns |  2.64 |    0.10 | 11.2305 | 4.8828 |  146743 B |        1.01 |
| STJ_InputFormatter_SourceGen           | Large_1000Items | True          | 520,670.5 ns |  8,784.55 ns | 12,876.29 ns | 521,161.2 ns |  2.60 |    0.11 |  9.7656 | 3.9063 |  146743 B |        1.01 |

Raw: [results/Benchmarks.AspNetCore.ShippedFormatterRead-report-github.md](results/Benchmarks.AspNetCore.ShippedFormatterRead-report-github.md)

* The reviewer's claim (hand Stream/Content-Length buffer 253 vs 579 ns small, 183 vs 198 us large) is **not reproduced** once the real formatter and a real pipe are used: shipped and hand tie for large (207 vs 207 us; 200 vs 201 us) and for small without Content-Length (887 vs 875 ns).
* The one consistent difference: small body **with** Content-Length, hand is 10-18% faster (726 vs 922 ns here; 595 vs 661 ns in the preliminary run), i.e. ~70-200 ns. The opposite sign appeared without Content-Length in the preliminary run (hand 7% slower), so this is a small effect at best. In the Kestrel suite (round trip ~110 us) it is invisible.
* Both are 1.9x (small) and 2.5-2.7x (large) faster than the STJ formatter; allocation is equal to hand and 28% below STJ for small.

## Write: real `JsonSrcGenOutputFormatter` before dropping Content-Length (MediumRun)

`Response.BodyWriter` is a real `Pipe` (64 KB pause threshold) drained by a reader task; `Response.Body` is a stream over the same writer.
`Hand_ToArray_BodyWriteAsync` = `ToJsonUtf8().ToArray()` + `Response.Body.WriteAsync` (with Content-Length); `Hand_PipeWrite_NoContentLength` = the prior writer minus the Content-Length header, matching the framing of the current formatter. This micro suite was not rerun after the change.

| Method                            | Payload         | Mean       | Error      | StdDev     | Ratio | RatioSD | Gen0    | Gen1    | Gen2    | Allocated | Alloc Ratio |
|---------------------------------- |---------------- |-----------:|-----------:|-----------:|------:|--------:|--------:|--------:|--------:|----------:|------------:|
| **Shipped_JsonSrcGenOutputFormatter** | **Small_1Item**     |   **1.640 μs** |  **0.0581 μs** |  **0.0852 μs** |  **1.00** |    **0.07** |       **-** |       **-** |       **-** |         **-** |          **NA** |
| Hand_ToArray_BodyWriteAsync       | Small_1Item     |   1.607 μs |  0.0318 μs |  0.0477 μs |  0.98 |    0.05 |  0.0095 |       - |       - |     136 B |          NA |
| Hand_PipeWrite_NoContentLength    | Small_1Item     |   1.642 μs |  0.0199 μs |  0.0285 μs |  1.00 |    0.05 |       - |       - |       - |         - |          NA |
| STJ_OutputFormatter_Reflection    | Small_1Item     |   2.022 μs |  0.0419 μs |  0.0627 μs |  1.24 |    0.07 |  0.0076 |       - |       - |     136 B |          NA |
| STJ_OutputFormatter_SourceGen     | Small_1Item     |   1.958 μs |  0.0451 μs |  0.0675 μs |  1.20 |    0.07 |       - |       - |       - |         - |          NA |
|                                   |                 |            |            |            |       |         |         |         |         |           |             |
| **Shipped_JsonSrcGenOutputFormatter** | **Large_1000Items** | **245.302 μs** | **12.2970 μs** | **18.4056 μs** |  **1.01** |    **0.11** |       **-** |       **-** |       **-** |     **160 B** |        **1.00** |
| Hand_ToArray_BodyWriteAsync       | Large_1000Items | 340.208 μs | 14.0947 μs | 20.6598 μs |  1.39 |    0.13 | 35.6445 | 35.6445 | 35.6445 |  115758 B |      723.49 |
| Hand_PipeWrite_NoContentLength    | Large_1000Items | 256.473 μs | 11.2767 μs | 16.8784 μs |  1.05 |    0.10 |       - |       - |       - |     123 B |        0.77 |
| STJ_OutputFormatter_Reflection    | Large_1000Items | 332.884 μs | 19.1771 μs | 28.1096 μs |  1.36 |    0.15 |       - |       - |       - |     490 B |        3.06 |
| STJ_OutputFormatter_SourceGen     | Large_1000Items | 337.752 μs |  7.0168 μs | 10.0633 μs |  1.38 |    0.11 |       - |       - |       - |     452 B |        2.83 |

Raw: [results/Benchmarks.AspNetCore.ShippedFormatterWrite-report-github.md](results/Benchmarks.AspNetCore.ShippedFormatterWrite-report-github.md)

* Reviewer's "ToArray wins on small (209 vs 272 ns)" is **not reproduced** through the formatter: both take ~1.6 us because `OutputFormatter.WriteAsync` framework work dominates (shipped 1.640 us vs ToArray 1.607 us, 2% - a tie).
* Large: shipped is **1.39x faster** than ToArray (245 vs 340 us) and allocates 160 B instead of 116 KB (the ToArray copy lands on the LOH). Shipped is 1.2x (small) and 1.36x (large) faster than the STJ output formatter.
* Omitting Content-Length costs nothing in this micro suite (1.642 us / 256 us), see Kestrel for why it matters.

## Kestrel: real server end-to-end (MediumRun)

Real Kestrel (`UseKestrel`, `Listen(127.0.0.1:0)`, HTTP/1.1 only), `[ApiController]` echo of `Item` / `List<Item>`, one shared `HttpClient` (`SocketsHttpHandler`, keep-alive, HTTP/1.1 exact). `Chunked` = request sent with `Transfer-Encoding: chunked` (no Content-Length), which exercises the shipped formatter's unknown-length path.
Hosts: `STJ_Reflection` (MVC default, baseline), `STJ_SourceGen` (`JsonOptions` resolver = source-gen context), `JsonSrcGen_Shipped` (`AddJsonSrcGen()`), plus hand-written variants registered first in MVC's lists to settle the read/write strategy on the real server:
`Hand_Read_Hand_Write` (Stream->Content-Length buffer / ToArray+Body.WriteAsync), `Hand_Read_Shipped_Write`, `Shipped_Read_Hand_Write`, `Shipped_Read_PipeWrite_WithContentLength` (historical control: previous response framing), `Shipped_Read_PipeWrite_NoContentLength` (same framing as the current generated writer), `Shipped_Read_ToArrayWrite_NoContentLength`.

| Method                                    | Payload         | Chunked | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Gen0    | Gen1    | Gen2    | Allocated | Alloc Ratio |
|------------------------------------------ |---------------- |-------- |-----------:|----------:|----------:|-----------:|------:|--------:|--------:|--------:|--------:|----------:|------------:|
| **STJ_Reflection**                            | **Small_1Item**     | **False**   |   **142.5 μs** |  **17.62 μs** |  **25.83 μs** |   **136.4 μs** |  **1.03** |    **0.25** |  **0.4883** |       **-** |       **-** |   **7.35 KB** |        **1.00** |
| STJ_SourceGen                             | Small_1Item     | False   |   144.7 μs |  22.53 μs |  32.32 μs |   134.6 μs |  1.05 |    0.29 |  0.4883 |       - |       - |   7.37 KB |        1.00 |
| JsonSrcGen_Shipped                        | Small_1Item     | False   |   119.8 μs |   8.44 μs |  11.27 μs |   120.3 μs |  0.87 |    0.16 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Hand_Read_Hand_Write                      | Small_1Item     | False   |   138.5 μs |  19.27 μs |  28.84 μs |   138.3 μs |  1.00 |    0.26 |  0.4883 |       - |       - |   7.12 KB |        0.97 |
| Hand_Read_Shipped_Write                   | Small_1Item     | False   |   115.5 μs |   6.04 μs |   9.05 μs |   115.7 μs |  0.83 |    0.15 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Shipped_Read_Hand_Write                   | Small_1Item     | False   |   121.5 μs |  14.60 μs |  20.94 μs |   115.5 μs |  0.88 |    0.21 |  0.4883 |       - |       - |   7.11 KB |        0.97 |
| Shipped_Read_PipeWrite_WithContentLength  | Small_1Item     | False   |   125.7 μs |  21.55 μs |  32.26 μs |   115.0 μs |  0.91 |    0.28 |  0.4883 |       - |       - |   6.99 KB |        0.95 |
| Shipped_Read_PipeWrite_NoContentLength    | Small_1Item     | False   |   117.1 μs |  13.71 μs |  19.66 μs |   112.6 μs |  0.85 |    0.20 |  0.4883 |       - |       - |   6.92 KB |        0.94 |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item     | False   |   197.6 μs |  74.05 μs |  98.86 μs |   118.2 μs |  1.43 |    0.75 |  0.4883 |       - |       - |    7.1 KB |        0.97 |
|                                           |                 |         |            |           |           |            |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Small_1Item**     | **True**    |   **251.7 μs** |  **58.62 μs** |  **82.17 μs** |   **211.6 μs** |  **1.10** |    **0.49** |       **-** |       **-** |       **-** |   **8.47 KB** |        **1.00** |
| STJ_SourceGen                             | Small_1Item     | True    |   155.8 μs |  14.27 μs |  20.47 μs |   151.4 μs |  0.68 |    0.22 |  0.4883 |       - |       - |   8.49 KB |        1.00 |
| JsonSrcGen_Shipped                        | Small_1Item     | True    |   150.2 μs |  16.76 μs |  25.09 μs |   144.9 μs |  0.66 |    0.23 |  0.4883 |       - |       - |   8.06 KB |        0.95 |
| Hand_Read_Hand_Write                      | Small_1Item     | True    |   144.2 μs |  16.07 μs |  23.56 μs |   138.9 μs |  0.63 |    0.22 |  0.4883 |       - |       - |   8.24 KB |        0.97 |
| Hand_Read_Shipped_Write                   | Small_1Item     | True    |   119.5 μs |   6.93 μs |   9.49 μs |   116.3 μs |  0.52 |    0.16 |  0.4883 |       - |       - |   8.04 KB |        0.95 |
| Shipped_Read_Hand_Write                   | Small_1Item     | True    |   117.7 μs |   7.24 μs |  10.16 μs |   115.1 μs |  0.52 |    0.16 |  0.4883 |       - |       - |   8.24 KB |        0.97 |
| Shipped_Read_PipeWrite_WithContentLength  | Small_1Item     | True    |   118.3 μs |   6.82 μs |   9.99 μs |   117.8 μs |  0.52 |    0.16 |  0.4883 |       - |       - |    8.1 KB |        0.96 |
| Shipped_Read_PipeWrite_NoContentLength    | Small_1Item     | True    |   120.3 μs |   8.90 μs |  13.05 μs |   116.7 μs |  0.53 |    0.17 |  0.4883 |       - |       - |   8.04 KB |        0.95 |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item     | True    |   119.8 μs |   8.53 μs |  11.96 μs |   115.7 μs |  0.52 |    0.17 |  0.4883 |       - |       - |   8.17 KB |        0.96 |
|                                           |                 |         |            |           |           |            |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Large_1000Items** | **False**   | **1,521.8 μs** | **128.83 μs** | **188.84 μs** | **1,488.7 μs** |  **1.01** |    **0.17** | **46.8750** | **39.0625** | **35.1563** | **378.69 KB** |        **1.00** |
| STJ_SourceGen                             | Large_1000Items | False   | 1,561.6 μs |  90.89 μs | 133.22 μs | 1,542.8 μs |  1.04 |    0.15 | 46.8750 | 39.0625 | 35.1563 | 378.18 KB |        1.00 |
| JsonSrcGen_Shipped                        | Large_1000Items | False   | 1,151.6 μs |  86.90 μs | 127.38 μs | 1,138.0 μs |  0.77 |    0.12 | 46.8750 | 35.1563 | 35.1563 | 375.79 KB |        0.99 |
| Hand_Read_Hand_Write                      | Large_1000Items | False   | 2,472.4 μs | 343.01 μs | 513.40 μs | 2,338.6 μs |  1.65 |    0.39 | 70.3125 | 58.5938 | 58.5938 | 489.13 KB |        1.29 |
| Hand_Read_Shipped_Write                   | Large_1000Items | False   | 1,115.7 μs |  69.45 μs | 101.79 μs | 1,092.8 μs |  0.74 |    0.11 | 46.8750 | 37.1094 | 35.1563 | 376.07 KB |        0.99 |
| Shipped_Read_Hand_Write                   | Large_1000Items | False   | 2,897.9 μs | 635.14 μs | 950.65 μs | 2,786.0 μs |  1.93 |    0.67 | 66.4063 | 54.6875 | 54.6875 | 489.05 KB |        1.29 |
| Shipped_Read_PipeWrite_WithContentLength  | Large_1000Items | False   | 3,661.0 μs | 603.04 μs | 883.93 μs | 3,672.2 μs |  2.44 |    0.65 | 54.6875 | 46.8750 | 42.9688 | 376.11 KB |        0.99 |
| Shipped_Read_PipeWrite_NoContentLength    | Large_1000Items | False   | 1,195.5 μs | 108.67 μs | 152.33 μs | 1,200.5 μs |  0.80 |    0.14 | 42.9688 | 35.1563 | 31.2500 | 375.91 KB |        0.99 |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items | False   | 1,112.5 μs | 111.61 μs | 156.46 μs | 1,077.0 μs |  0.74 |    0.13 | 58.5938 | 50.7813 | 46.8750 | 488.89 KB |        1.29 |
|                                           |                 |         |            |           |           |            |       |         |         |         |         |           |             |
| **STJ_Reflection**                            | **Large_1000Items** | **True**    | **1,430.2 μs** |  **44.92 μs** |  **65.84 μs** | **1,430.9 μs** |  **1.00** |    **0.06** | **46.8750** | **35.1563** | **35.1563** | **381.99 KB** |        **1.00** |
| STJ_SourceGen                             | Large_1000Items | True    | 1,360.2 μs |  32.15 μs |  48.12 μs | 1,359.6 μs |  0.95 |    0.05 | 50.7813 | 42.9688 | 39.0625 | 382.51 KB |        1.00 |
| JsonSrcGen_Shipped                        | Large_1000Items | True    |   961.9 μs |  33.97 μs |  49.79 μs |   962.9 μs |  0.67 |    0.05 | 46.8750 | 35.1563 | 35.1563 | 379.47 KB |        0.99 |
| Hand_Read_Hand_Write                      | Large_1000Items | True    | 1,744.0 μs | 223.62 μs | 327.77 μs | 1,685.1 μs |  1.22 |    0.23 | 58.5938 | 46.8750 | 46.8750 | 491.04 KB |        1.29 |
| Hand_Read_Shipped_Write                   | Large_1000Items | True    |   994.0 μs |  46.80 μs |  70.05 μs | 1,001.2 μs |  0.70 |    0.06 | 46.8750 | 39.0625 | 35.1563 | 379.62 KB |        0.99 |
| Shipped_Read_Hand_Write                   | Large_1000Items | True    | 1,612.2 μs | 295.56 μs | 433.23 μs | 1,484.4 μs |  1.13 |    0.30 | 62.5000 | 54.6875 | 50.7813 |  491.3 KB |        1.29 |
| Shipped_Read_PipeWrite_WithContentLength  | Large_1000Items | True    | 1,643.8 μs | 283.69 μs | 415.84 μs | 1,534.3 μs |  1.15 |    0.29 | 50.7813 | 42.9688 | 39.0625 | 378.29 KB |        0.99 |
| Shipped_Read_PipeWrite_NoContentLength    | Large_1000Items | True    |   973.2 μs |  45.99 μs |  68.83 μs |   991.4 μs |  0.68 |    0.06 | 46.8750 | 35.1563 | 35.1563 | 379.21 KB |        0.99 |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items | True    |   951.2 μs |  39.17 μs |  57.41 μs |   926.3 μs |  0.67 |    0.05 | 62.5000 | 52.7344 | 50.7813 | 492.47 KB |        1.29 |

Raw: [results/Benchmarks.AspNetCore.Kestrel-report-github.md](results/Benchmarks.AspNetCore.Kestrel-report-github.md)

### Current results

* **Large responses:** the generated formatter averaged 1.152 ms with a fixed-length request and 0.962 ms with a chunked request. The no-Content-Length hand pipe control averaged 1.196 and 0.973 ms, respectively. The historical with-header pipe control still averaged 3.661 and 1.644 ms. Both STJ hosts averaged 1.36–1.56 ms across the large cases.
* **Small responses:** the shipped formatter averaged 119.8 µs with a fixed-length request and 150.2 µs with a chunked request. The two hand pipe controls differed by 8.6 µs and 2.0 µs, respectively, within the observed spread. Several small-host results were noisy; these measurements do not establish a small-response benefit from adding the header.
* Large round-trip allocations remain close to STJ (about 376–379 KB for shipped); the ToArray variants add roughly one payload-sized allocation.

The optional stopwatch probe used large, fixed-length requests. Each pass measured 1,000 round trips after 300 warm-ups (milliseconds):

| Host | Pass 1 p50 / p90 | Pass 2 p50 / p90 |
|---|---:|---:|
| STJ reflection | 3.32 / 4.37 | 0.78 / 1.64 |
| JsonSrcGen shipped | 2.02 / 2.80 | 0.45 / 1.12 |
| Hand pipe writer without Content-Length | 0.73 / 1.23 | 0.48 / 1.08 |
| Hand read + ToArray writer without Content-Length | 0.51 / 1.44 | — |
| Hand read + ToArray writer with Content-Length | 0.43 / 12.11 | — |

Treat the probe as diagnostic: STJ and shipped both ran faster on their second passes, and rare slow requests remained without the header.

### Why the formatter stopped setting `Content-Length`

Historical Windows loopback means, before the formatter change (µs per round trip; chunking refers to the **request**):

| Host | Small, fixed length | Small, chunked | Large, fixed length | Large, chunked |
|---|---:|---:|---:|---:|
| JsonSrcGen (then shipped, set response Content-Length) | 125.5 | 117.4 | 3,574.4 | 1,571.6 |
| Hand pipe writer with response Content-Length | 110.3 | 112.9 | 3,491.7 | 1,956.5 |
| Hand pipe writer without response Content-Length | 118.1 | 117.2 | 1,311.9 | 1,427.4 |
| STJ reflection | 135.7 | 111.0 | 1,681.4 | 1,519.0 |
| STJ source-gen | 128.3 | 118.8 | 1,453.7 | 1,449.3 |

For large responses with fixed-length requests, changing only the response framing in the hand pipe controls reduced the mean from 3.49 to 1.31 ms; small differences were within run noise. In the old stopwatch probe (1,000 sequential large round trips per pass), setting the header gave p50 0.37–0.74 ms but p90 10–16 ms, consistent with stalls on the order of one 15.6 ms Windows timer tick. Without the header the previously measured p50/p90 were 0.64–0.66/0.9–1.1 ms, respectively. The exact Kestrel/Windows TCP mechanism, other payload sizes, and Linux behavior were not established.


## B. MVC formatter selection (MediumRun, real MVC types)

`SingleFormatter_*` = one formatter handling N types (if-chain or `FrozenDictionary`), `N_GenericFormatters` = N per-type formatters (what a per-type design would register). All candidates now register the same 3 media types and 2 encodings as the shipped formatter (previous run used 1 and 1, which understated the per-formatter cost). Input uses `CanRead` over MVC's list (as `BodyModelBinder` does); output uses MVC's real `DefaultOutputFormatterSelector`. Ratio baseline = single if-chain formatter.

### Input

| Method                           | N  | Pos   | Mean     | Error    | StdDev   | Median   | Ratio | RatioSD |
|--------------------------------- |--- |------ |---------:|---------:|---------:|---------:|------:|--------:|
| **SingleFormatter_IfChain**          | **1**  | **First** | **251.2 ns** |  **2.18 ns** |  **3.20 ns** | **250.8 ns** |  **1.00** |    **0.02** |
| SingleFormatter_FrozenDictionary | 1  | First | 260.3 ns |  5.33 ns |  7.81 ns | 260.9 ns |  1.04 |    0.03 |
| N_GenericFormatters              | 1  | First | 258.5 ns |  3.55 ns |  5.09 ns | 259.2 ns |  1.03 |    0.02 |
|                                  |    |       |          |          |          |          |       |         |
| **SingleFormatter_IfChain**          | **1**  | **Last**  | **251.9 ns** |  **2.46 ns** |  **3.61 ns** | **251.8 ns** |  **1.00** |    **0.02** |
| SingleFormatter_FrozenDictionary | 1  | Last  | 258.2 ns |  2.28 ns |  3.41 ns | 258.5 ns |  1.03 |    0.02 |
| N_GenericFormatters              | 1  | Last  | 257.7 ns |  3.75 ns |  5.26 ns | 258.2 ns |  1.02 |    0.03 |
|                                  |    |       |          |          |          |          |       |         |
| **SingleFormatter_IfChain**          | **8**  | **First** | **257.8 ns** |  **3.48 ns** |  **4.88 ns** | **258.9 ns** |  **1.00** |    **0.03** |
| SingleFormatter_FrozenDictionary | 8  | First | 258.9 ns |  5.19 ns |  7.61 ns | 260.3 ns |  1.00 |    0.03 |
| N_GenericFormatters              | 8  | First | 255.7 ns |  2.81 ns |  4.12 ns | 255.9 ns |  0.99 |    0.02 |
|                                  |    |       |          |          |          |          |       |         |
| **SingleFormatter_IfChain**          | **8**  | **Last**  | **259.7 ns** |  **3.55 ns** |  **5.21 ns** | **260.6 ns** |  **1.00** |    **0.03** |
| SingleFormatter_FrozenDictionary | 8  | Last  | 261.6 ns |  4.45 ns |  6.52 ns | 263.2 ns |  1.01 |    0.03 |
| N_GenericFormatters              | 8  | Last  | 306.8 ns |  7.62 ns | 11.40 ns | 310.8 ns |  1.18 |    0.05 |
|                                  |    |       |          |          |          |          |       |         |
| **SingleFormatter_IfChain**          | **32** | **First** | **258.5 ns** |  **3.30 ns** |  **4.62 ns** | **257.3 ns** |  **1.00** |    **0.02** |
| SingleFormatter_FrozenDictionary | 32 | First | 341.6 ns | 36.83 ns | 55.13 ns | 341.3 ns |  1.32 |    0.21 |
| N_GenericFormatters              | 32 | First | 271.2 ns | 17.94 ns | 25.73 ns | 258.6 ns |  1.05 |    0.10 |
|                                  |    |       |          |          |          |          |       |         |
| **SingleFormatter_IfChain**          | **32** | **Last**  | **297.2 ns** | **47.45 ns** | **68.05 ns** | **261.2 ns** |  **1.04** |    **0.29** |
| SingleFormatter_FrozenDictionary | 32 | Last  | 291.5 ns | 25.54 ns | 36.63 ns | 268.8 ns |  1.02 |    0.21 |
| N_GenericFormatters              | 32 | Last  | 512.1 ns |  6.82 ns |  9.78 ns | 511.5 ns |  1.79 |    0.30 |

### Output

| Method                           | N  | Pos   | Mean       | Error    | StdDev   | Median     | Ratio | RatioSD |
|--------------------------------- |--- |------ |-----------:|---------:|---------:|-----------:|------:|--------:|
| **SingleFormatter_IfChain**          | **1**  | **First** |   **577.3 ns** | **42.94 ns** | **57.32 ns** |   **557.1 ns** |  **1.01** |    **0.14** |
| SingleFormatter_FrozenDictionary | 1  | First |   579.7 ns | 57.38 ns | 80.44 ns |   561.0 ns |  1.01 |    0.17 |
| N_GenericFormatters              | 1  | First |   517.1 ns |  9.97 ns | 14.30 ns |   520.4 ns |  0.90 |    0.09 |
|                                  |    |       |            |          |          |            |       |         |
| **SingleFormatter_IfChain**          | **1**  | **Last**  |   **507.8 ns** |  **6.51 ns** |  **9.12 ns** |   **509.0 ns** |  **1.00** |    **0.03** |
| SingleFormatter_FrozenDictionary | 1  | Last  |   505.5 ns |  5.50 ns |  7.71 ns |   505.0 ns |  1.00 |    0.02 |
| N_GenericFormatters              | 1  | Last  |   505.9 ns | 10.69 ns | 14.63 ns |   504.7 ns |  1.00 |    0.03 |
|                                  |    |       |            |          |          |            |       |         |
| **SingleFormatter_IfChain**          | **8**  | **First** |   **515.7 ns** |  **5.81 ns** |  **8.52 ns** |   **513.8 ns** |  **1.00** |    **0.02** |
| SingleFormatter_FrozenDictionary | 8  | First |   542.9 ns |  5.96 ns |  8.54 ns |   541.0 ns |  1.05 |    0.02 |
| N_GenericFormatters              | 8  | First |   516.7 ns |  8.95 ns | 12.54 ns |   516.8 ns |  1.00 |    0.03 |
|                                  |    |       |            |          |          |            |       |         |
| **SingleFormatter_IfChain**          | **8**  | **Last**  |   **524.9 ns** |  **6.75 ns** |  **9.89 ns** |   **528.5 ns** |  **1.00** |    **0.03** |
| SingleFormatter_FrozenDictionary | 8  | Last  |   589.1 ns | 57.57 ns | 82.57 ns |   549.0 ns |  1.12 |    0.16 |
| N_GenericFormatters              | 8  | Last  |   642.7 ns | 16.38 ns | 21.87 ns |   636.2 ns |  1.22 |    0.05 |
|                                  |    |       |            |          |          |            |       |         |
| **SingleFormatter_IfChain**          | **32** | **First** |   **522.4 ns** | **12.33 ns** | **18.08 ns** |   **518.7 ns** |  **1.00** |    **0.05** |
| SingleFormatter_FrozenDictionary | 32 | First |   621.3 ns | 55.28 ns | 79.28 ns |   574.1 ns |  1.19 |    0.15 |
| N_GenericFormatters              | 32 | First |   510.5 ns |  6.30 ns |  9.04 ns |   511.9 ns |  0.98 |    0.04 |
|                                  |    |       |            |          |          |            |       |         |
| **SingleFormatter_IfChain**          | **32** | **Last**  |   **530.5 ns** |  **4.19 ns** |  **5.59 ns** |   **531.0 ns** |  **1.00** |    **0.01** |
| SingleFormatter_FrozenDictionary | 32 | Last  |   545.9 ns | 14.25 ns | 20.44 ns |   546.8 ns |  1.03 |    0.04 |
| N_GenericFormatters              | 32 | Last  | 1,217.1 ns | 28.53 ns | 41.82 ns | 1,217.6 ns |  2.29 |    0.08 |

Raw: [results/Benchmarks.AspNetCore.MvcInputFormatterSelection-report-github.md](results/Benchmarks.AspNetCore.MvcInputFormatterSelection-report-github.md), [results/Benchmarks.AspNetCore.MvcOutputFormatterSelection-report-github.md](results/Benchmarks.AspNetCore.MvcOutputFormatterSelection-report-github.md)

* One formatter is **never meaningfully faster** than N generic formatters when the matching type is first, or at N = 1: input ~251 vs ~258 ns, output 577 vs 517 ns (N=1/First, generic is 10% faster here, within noise: RatioSD 0.09-0.14). Selection costs ~250 ns (input) / ~510-580 ns (output) regardless of strategy; most of that is MVC's content-negotiation machinery.
* The single formatter wins when the matching type is late in the list: N=32/Last input 297 (if-chain; 261 median) vs 512 ns (generic, 1.8x slower), output 531 vs 1,217 ns (generic 2.3x slower); N=8/Last output 525 vs 643 ns (generic 1.22x), input 260 vs 307 ns (1.18x).
* The `FrozenDictionary` single formatter is within 0-12% of the if-chain at N<=8 (sometimes slower: input N=32/First 342 vs 259 ns, output N=32/First 621 vs 522 ns, both with a large StdDev) and beats the generic list at N=32/Last.
* So the choice of a single formatter is justified for scalability (many types), not for the 1-type case, where it is a tie.

## A. Type -> index dispatch (MediumRun)

Baseline = if-chain of `t == typeof(X)`. "PerTypeFormatterScan" = a list of N objects with virtual `CanRead(Type)`, scanned linearly like MVC. Sub-nanosecond values are at the measurement floor (JIT constant-folds the first comparison).

### N = 1

| Method               | Pos   | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD |
|--------------------- |------ |----------:|----------:|----------:|----------:|------:|--------:|
| **Dictionary**           | **First** | **7.7430 ns** | **0.7903 ns** | **1.1335 ns** | **7.0008 ns** |     **?** |       **?** |
| FrozenDictionary     | First | 3.0738 ns | 0.1040 ns | 0.1491 ns | 3.0621 ns |     ? |       ? |
| ConcurrentDictionary | First | 5.2152 ns | 0.9419 ns | 1.3807 ns | 4.7861 ns |     ? |       ? |
| PerTypeFormatterScan | First | 1.1548 ns | 0.3145 ns | 0.4511 ns | 1.1421 ns |     ? |       ? |
| IfChain              | First | 0.1423 ns | 0.1019 ns | 0.1461 ns | 0.1138 ns |     ? |       ? |
|                      |       |           |           |           |           |       |         |
| **Dictionary**           | **Last**  | **6.5085 ns** | **0.1536 ns** | **0.2204 ns** | **6.5776 ns** | **32.41** |   **37.65** |
| FrozenDictionary     | Last  | 2.8815 ns | 0.0671 ns | 0.0962 ns | 2.8839 ns | 14.35 |   16.67 |
| ConcurrentDictionary | Last  | 4.7673 ns | 0.9892 ns | 1.4186 ns | 4.4676 ns | 23.74 |   29.53 |
| PerTypeFormatterScan | Last  | 1.2393 ns | 0.6343 ns | 0.9298 ns | 1.4162 ns |  6.17 |    9.99 |
| IfChain              | Last  | 0.3509 ns | 0.1325 ns | 0.1857 ns | 0.3691 ns |  1.75 |    2.46 |
|                      |       |           |           |           |           |       |         |
| **Dictionary**           | **Miss**  | **5.2776 ns** | **2.3997 ns** | **3.5175 ns** | **3.3375 ns** |     **?** |       **?** |
| FrozenDictionary     | Miss  | 1.0480 ns | 0.1758 ns | 0.2521 ns | 1.0041 ns |     ? |       ? |
| ConcurrentDictionary | Miss  | 3.1155 ns | 0.2232 ns | 0.3340 ns | 3.1147 ns |     ? |       ? |
| PerTypeFormatterScan | Miss  | 0.6244 ns | 0.3073 ns | 0.4407 ns | 0.4954 ns |     ? |       ? |
| IfChain              | Miss  | 0.3453 ns | 0.2366 ns | 0.3393 ns | 0.2129 ns |     ? |       ? |

Raw: [results/Benchmarks.AspNetCore.TypeDispatchN01-report-github.md](results/Benchmarks.AspNetCore.TypeDispatchN01-report-github.md)

### N = 4

| Method               | Pos   | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD |
|--------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|
| **Dictionary**           | **First** |  **6.4690 ns** | **0.8348 ns** | **1.1703 ns** |  **6.8975 ns** |     **?** |       **?** |
| FrozenDictionary     | First |  3.6241 ns | 0.7544 ns | 1.1292 ns |  3.5343 ns |     ? |       ? |
| ConcurrentDictionary | First |  5.1340 ns | 1.1874 ns | 1.7772 ns |  4.3181 ns |     ? |       ? |
| PerTypeFormatterScan | First |  0.9899 ns | 0.0948 ns | 0.1420 ns |  1.0017 ns |     ? |       ? |
| IfChain              | First |  0.0287 ns | 0.0332 ns | 0.0466 ns |  0.0000 ns |     ? |       ? |
|                      |       |            |           |           |            |       |         |
| **Dictionary**           | **Last**  |  **7.6816 ns** | **1.1099 ns** | **1.6612 ns** |  **7.2834 ns** | **25.47** |   **40.69** |
| FrozenDictionary     | Last  |  5.9975 ns | 0.5151 ns | 0.7387 ns |  5.7063 ns | 19.89 |   31.12 |
| ConcurrentDictionary | Last  |  4.7479 ns | 0.3851 ns | 0.5399 ns |  4.7916 ns | 15.74 |   24.60 |
| PerTypeFormatterScan | Last  | 13.3372 ns | 1.2768 ns | 1.8716 ns | 13.1166 ns | 44.22 |   69.41 |
| IfChain              | Last  |  0.5079 ns | 0.1467 ns | 0.2150 ns |  0.5360 ns |  1.68 |    2.91 |
|                      |       |            |           |           |            |       |         |
| **Dictionary**           | **Miss**  |  **6.3191 ns** | **1.2023 ns** | **1.7243 ns** |  **5.5062 ns** |  **7.60** |    **3.59** |
| FrozenDictionary     | Miss  |  5.9883 ns | 0.3900 ns | 0.5838 ns |  5.8909 ns |  7.20 |    2.81 |
| ConcurrentDictionary | Miss  |  3.9429 ns | 0.8385 ns | 1.2550 ns |  3.4551 ns |  4.74 |    2.39 |
| PerTypeFormatterScan | Miss  | 12.1167 ns | 1.7642 ns | 2.4732 ns | 12.2828 ns | 14.57 |    6.31 |
| IfChain              | Miss  |  1.0256 ns | 0.3970 ns | 0.5693 ns |  0.7782 ns |  1.23 |    0.86 |

Raw: [results/Benchmarks.AspNetCore.TypeDispatchN04-report-github.md](results/Benchmarks.AspNetCore.TypeDispatchN04-report-github.md)

### N = 8

| Method               | Pos   | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD |
|--------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|
| **Dictionary**           | **First** |  **6.4444 ns** | **0.5819 ns** | **0.8345 ns** |  **6.3512 ns** |     **?** |       **?** |
| FrozenDictionary     | First |  8.0616 ns | 0.8532 ns | 1.2237 ns |  7.9461 ns |     ? |       ? |
| ConcurrentDictionary | First |  5.2161 ns | 0.6086 ns | 0.8531 ns |  4.9591 ns |     ? |       ? |
| PerTypeFormatterScan | First |  1.2606 ns | 0.1710 ns | 0.2341 ns |  1.2592 ns |     ? |       ? |
| IfChain              | First |  0.0130 ns | 0.0236 ns | 0.0338 ns |  0.0000 ns |     ? |       ? |
|                      |       |            |           |           |            |       |         |
| **Dictionary**           | **Last**  |  **5.9801 ns** | **0.0664 ns** | **0.0952 ns** |  **5.9545 ns** |  **4.86** |    **0.71** |
| FrozenDictionary     | Last  |  6.8876 ns | 0.6045 ns | 0.9048 ns |  6.5509 ns |  5.60 |    1.10 |
| ConcurrentDictionary | Last  |  3.9902 ns | 0.0444 ns | 0.0623 ns |  3.9800 ns |  3.25 |    0.48 |
| PerTypeFormatterScan | Last  | 21.3208 ns | 0.3402 ns | 0.4768 ns | 21.2649 ns | 17.34 |    2.56 |
| IfChain              | Last  |  1.2543 ns | 0.1204 ns | 0.1765 ns |  1.2305 ns |  1.02 |    0.21 |
|                      |       |            |           |           |            |       |         |
| **Dictionary**           | **Miss**  |  **4.5532 ns** | **0.0789 ns** | **0.1107 ns** |  **4.5520 ns** |  **3.73** |    **0.38** |
| FrozenDictionary     | Miss  |  4.9581 ns | 0.0303 ns | 0.0424 ns |  4.9480 ns |  4.06 |    0.40 |
| ConcurrentDictionary | Miss  |  2.6110 ns | 0.0558 ns | 0.0818 ns |  2.6129 ns |  2.14 |    0.22 |
| PerTypeFormatterScan | Miss  | 21.0745 ns | 0.0863 ns | 0.1265 ns | 21.0452 ns | 17.26 |    1.70 |
| IfChain              | Miss  |  1.2322 ns | 0.0770 ns | 0.1129 ns |  1.2606 ns |  1.01 |    0.13 |

Raw: [results/Benchmarks.AspNetCore.TypeDispatchN08-report-github.md](results/Benchmarks.AspNetCore.TypeDispatchN08-report-github.md)

### N = 16

| Method               | Pos   | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD |
|--------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|
| **Dictionary**           | **First** |  **7.6582 ns** | **0.0977 ns** | **0.1462 ns** |  **7.6060 ns** |     **?** |       **?** |
| FrozenDictionary     | First |  6.2623 ns | 0.0396 ns | 0.0593 ns |  6.2655 ns |     ? |       ? |
| ConcurrentDictionary | First |  4.1497 ns | 0.0266 ns | 0.0382 ns |  4.1433 ns |     ? |       ? |
| PerTypeFormatterScan | First |  0.9160 ns | 0.0523 ns | 0.0782 ns |  0.9266 ns |     ? |       ? |
| IfChain              | First |  0.0680 ns | 0.0406 ns | 0.0608 ns |  0.0386 ns |     ? |       ? |
|                      |       |            |           |           |            |       |         |
| **Dictionary**           | **Last**  |  **5.9010 ns** | **0.0213 ns** | **0.0298 ns** |  **5.8975 ns** |  **2.15** |    **0.10** |
| FrozenDictionary     | Last  |  6.2799 ns | 0.0465 ns | 0.0667 ns |  6.2612 ns |  2.28 |    0.11 |
| ConcurrentDictionary | Last  |  3.9262 ns | 0.1085 ns | 0.1591 ns |  3.9204 ns |  1.43 |    0.09 |
| PerTypeFormatterScan | Last  | 44.5431 ns | 1.0378 ns | 1.5533 ns | 43.9898 ns | 16.20 |    0.92 |
| IfChain              | Last  |  2.7560 ns | 0.0860 ns | 0.1260 ns |  2.7887 ns |  1.00 |    0.06 |
|                      |       |            |           |           |            |       |         |
| **Dictionary**           | **Miss**  |  **5.4849 ns** | **0.0628 ns** | **0.0920 ns** |  **5.4747 ns** |  **1.95** |    **0.07** |
| FrozenDictionary     | Miss  |  5.0222 ns | 0.0950 ns | 0.1392 ns |  4.9569 ns |  1.79 |    0.07 |
| ConcurrentDictionary | Miss  |  2.9222 ns | 0.0407 ns | 0.0596 ns |  2.9049 ns |  1.04 |    0.04 |
| PerTypeFormatterScan | Miss  | 43.8174 ns | 0.1624 ns | 0.2277 ns | 43.8247 ns | 15.57 |    0.48 |
| IfChain              | Miss  |  2.8161 ns | 0.0571 ns | 0.0855 ns |  2.8156 ns |  1.00 |    0.04 |

Raw: [results/Benchmarks.AspNetCore.TypeDispatchN16-report-github.md](results/Benchmarks.AspNetCore.TypeDispatchN16-report-github.md)

### N = 32

| Method               | Pos   | Mean        | Error     | StdDev    | Median      | Ratio | RatioSD |
|--------------------- |------ |------------:|----------:|----------:|------------:|------:|--------:|
| **Dictionary**           | **First** |   **6.8672 ns** | **0.0437 ns** | **0.0598 ns** |   **6.8870 ns** | **27.36** |    **5.78** |
| FrozenDictionary     | First |   6.3430 ns | 0.1924 ns | 0.2880 ns |   6.2204 ns | 25.27 |    5.45 |
| ConcurrentDictionary | First |   5.2045 ns | 0.9341 ns | 1.3691 ns |   4.5494 ns | 20.74 |    7.01 |
| PerTypeFormatterScan | First |   1.1736 ns | 0.3242 ns | 0.4649 ns |   1.1250 ns |  4.68 |    2.11 |
| IfChain              | First |   0.2649 ns | 0.0475 ns | 0.0696 ns |   0.2482 ns |  1.06 |    0.36 |
|                      |       |             |           |           |             |       |         |
| **Dictionary**           | **Last**  |   **5.9153 ns** | **0.0628 ns** | **0.0901 ns** |   **5.9154 ns** |  **0.71** |    **0.12** |
| FrozenDictionary     | Last  |   7.3243 ns | 0.9689 ns | 1.3582 ns |   6.5561 ns |  0.88 |    0.22 |
| ConcurrentDictionary | Last  |   5.2708 ns | 1.0452 ns | 1.5320 ns |   4.5700 ns |  0.63 |    0.21 |
| PerTypeFormatterScan | Last  | 106.1816 ns | 6.5147 ns | 9.7509 ns | 106.1825 ns | 12.75 |    2.41 |
| IfChain              | Last  |   8.5365 ns | 0.8605 ns | 1.2880 ns |   8.8721 ns |  1.02 |    0.23 |
|                      |       |             |           |           |             |       |         |
| **Dictionary**           | **Miss**  |   **7.5650 ns** | **1.4519 ns** | **2.1282 ns** |   **7.4510 ns** |  **0.97** |    **0.31** |
| FrozenDictionary     | Miss  |   6.6440 ns | 0.9630 ns | 1.4413 ns |   6.2810 ns |  0.85 |    0.23 |
| ConcurrentDictionary | Miss  |   3.2448 ns | 0.8724 ns | 1.2512 ns |   3.0881 ns |  0.41 |    0.17 |
| PerTypeFormatterScan | Miss  |  95.0553 ns | 4.4859 ns | 6.4335 ns |  93.1519 ns | 12.15 |    2.12 |
| IfChain              | Miss  |   8.0537 ns | 1.0972 ns | 1.5019 ns |   7.8307 ns |  1.03 |    0.25 |

Raw: [results/Benchmarks.AspNetCore.TypeDispatchN32-report-github.md](results/Benchmarks.AspNetCore.TypeDispatchN32-report-github.md)

### N = 64

| Method               | Pos   | Mean        | Error     | StdDev    | Ratio | RatioSD |
|--------------------- |------ |------------:|----------:|----------:|------:|--------:|
| **Dictionary**           | **First** |   **8.7181 ns** | **1.0015 ns** | **1.4990 ns** | **27.42** |    **7.55** |
| FrozenDictionary     | First |   6.1436 ns | 0.1300 ns | 0.1946 ns | 19.33 |    4.19 |
| ConcurrentDictionary | First |   4.2008 ns | 0.0281 ns | 0.0403 ns | 13.21 |    2.84 |
| PerTypeFormatterScan | First |   0.9243 ns | 0.0694 ns | 0.1018 ns |  2.91 |    0.70 |
| IfChain              | First |   0.3353 ns | 0.0564 ns | 0.0844 ns |  1.05 |    0.35 |
|                      |       |             |           |           |       |         |
| **Dictionary**           | **Last**  |   **6.5770 ns** | **0.5340 ns** | **0.7992 ns** |  **0.58** |    **0.08** |
| FrozenDictionary     | Last  |   6.2401 ns | 0.0637 ns | 0.0934 ns |  0.55 |    0.04 |
| ConcurrentDictionary | Last  |   3.9053 ns | 0.0940 ns | 0.1318 ns |  0.35 |    0.03 |
| PerTypeFormatterScan | Last  | 189.7547 ns | 2.7043 ns | 3.8784 ns | 16.83 |    1.25 |
| IfChain              | Last  |  11.3178 ns | 0.4099 ns | 0.6136 ns |  1.00 |    0.09 |
|                      |       |             |           |           |       |         |
| **Dictionary**           | **Miss**  |   **5.4406 ns** | **0.0355 ns** | **0.0486 ns** |  **0.40** |    **0.08** |
| FrozenDictionary     | Miss  |   4.7308 ns | 0.4607 ns | 0.6607 ns |  0.35 |    0.08 |
| ConcurrentDictionary | Miss  |   2.5677 ns | 0.0349 ns | 0.0490 ns |  0.19 |    0.04 |
| PerTypeFormatterScan | Miss  | 183.9661 ns | 1.1369 ns | 1.6664 ns | 13.55 |    2.59 |
| IfChain              | Miss  |  14.1715 ns | 2.2984 ns | 3.2963 ns |  1.04 |    0.31 |

Raw: [results/Benchmarks.AspNetCore.TypeDispatchN64-report-github.md](results/Benchmarks.AspNetCore.TypeDispatchN64-report-github.md)

* If-chain: 0.0-0.4 ns first, 0.35 ns (N=1) to 11.3 ns (N=64) last/miss, growing linearly. `FrozenDictionary` is flat at ~3-8 ns; the crossover with the if-chain is around N=16-32 (last position: 2.8 vs 6.3 ns at N=16, 8.5 vs 7.3 ns at N=32, 11.3 vs 6.2 ns at N=64).
* **Where the single dispatcher is slower:** at N=1 the per-type formatter scan (1.2 ns) and the if-chain (0.1-0.35 ns) beat `FrozenDictionary` (2.9-3.1 ns) and `Dictionary` (6.5-7.7 ns); at N<=16 the if-chain beats every dictionary. All of these are single-digit nanoseconds, i.e. <3% of the ~250 ns MVC selection cost and <0.01% of a Kestrel round trip.
* The linear per-type scan costs 190 ns at N=64 (position last/miss) versus 6 ns for the frozen dictionary.

## Conclusions: what ships and what the measurements say

**What ships:** one generated `JsonSrcGenInputFormatter` and one `JsonSrcGenOutputFormatter` (3 media types, UTF-8 and UTF-16), dispatching through a generated `GetTypeIndex` to the converter. The input formatter reads the `PipeReader` (zero-copy when the body is one segment, otherwise a pooled buffer sized from Content-Length, 16 KB when unknown). The output formatter writes the converter's UTF-8 span straight into `Response.BodyWriter` without setting `Content-Length`. Like System.Text.Json, it leaves framing to the server (chunked responses on Kestrel HTTP/1.1).

1. **Read strategy: keep.** Through the real formatter on a real pipe, the shipped PipeReader strategy ties the hand "Stream into a Content-Length-sized pooled buffer" variant (large 207 vs 207 us; small 887 vs 875 ns; only small+Content-Length shows hand 10-18% / ~70-200 ns faster) and is 1.9-2.7x faster than the STJ formatter. On Kestrel no read-strategy difference is detectable. The reviewer's 253 vs 579 ns result came from a harness that did not run the formatter.
2. **Write strategy: keep the pipe write and leave the response length unset.** The historical writer micro suite showed why the pipe write is preferable to `ToArray` + `Body.WriteAsync`: it avoided a 116 KB LOH copy on large responses and tied on small ones. On Windows loopback, setting the response `Content-Length` caused long stalls for large responses with a fixed-length request; omitting it showed no measurable cost for small responses in the original run. The current formatter matches the no-header control on large bodies (1.152 vs 1.196 ms for fixed-length requests and 0.962 vs 0.973 ms for chunked requests). Keep framing server-owned for all sizes; no cutoff has been measured.
3. **Small payloads on a real server:** compare the Kestrel results with their measured spread; small changes seen in the micro suites need not be visible in a complete HTTP round trip.
4. **Single formatter vs per-type formatters:** a tie at N=1 or when the type is first (selection ~250 ns input / ~510-580 ns output either way); the single formatter wins by 1.2x at N=8/last and by 1.8x (input) / 2.3x (output) at N=32/last. For dispatch alone, an if-chain/per-type scan is a few ns faster than `FrozenDictionary` for N<=16, the dictionary wins from N~32 up.
5. **Housekeeping:** superseded suites (hand-written BodyRead, ResponseWrite, TestServer EndToEnd) and their reports were removed; the hand-written candidates remain in [Harness.cs](Harness.cs) only as comparison variants.
