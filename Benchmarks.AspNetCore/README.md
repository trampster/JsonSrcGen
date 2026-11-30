# Benchmarks.AspNetCore

Evidence for the generated ASP.NET Core integration (issue #50 / PR #76): one generated `TextInputFormatter`/`TextOutputFormatter` pair
(`JsonSrcGenInputFormatter`/`JsonSrcGenOutputFormatter`, template `JsonSrcGen/AspNetCoreFormatters.cs.template`) with a type -> index dispatch and a direct `JsonConverter` call.
This round replaces the earlier hand-written-candidate suites (review finding S8): the read, write and end-to-end suites now call the **real generated formatters**.

## How to read the numbers

* **Compare rows only within one table** (one BDN invocation, one session). Absolute numbers drift by tens of percent between sessions on this laptop.
* **The in-process paired Kestrel data is primary for every design decision** (response Content-Length, read strategy, ValidateJson cost, GC mode): see "Design decisions" below. **BenchmarkDotNet (BDN) cross-process numbers are "large effects only".** Each BDN table is one process; between BDN processes the same master code measured up to 1.75x apart on this laptop (REGRESSION.md), so a small ratio from one BDN process (for example 0.85–0.95) is not evidence of a small difference. They support only large effects (read formatter about 2–2.6x faster than STJ; Large chunked Kestrel about 0.69 of STJ reflection) and the allocation numbers, which do not drift. **The formatter-selection (B) and type-dispatch (A) tables are cross-process BDN and were not re-measured in-process: treat them as large effects only.**
* **Drift between the three paired processes (seeds), from the committed tables:** the absolute A median differed by up to **1.31x sequential** (Large chunked 630.5–826.1 µs; Large fixed 1.28x, Small chunked 1.28x, Small fixed 1.12x) and up to **1.64x concurrent** (Small fixed 46,010–75,255 req/s; Small chunked 1.50x). Within each process the paired ratio is far more stable: per-seed median C/A spans 0.016–0.063 sequential and 0.007–0.085 concurrent (worst: Large chunked, 0.657–0.720 sequential and 1.463–1.548 concurrent).
* **Detection limit.** Cross-process BDN comparisons on this laptop resolve only large effects (roughly 1.3x or more; master-vs-master varied by up to 1.75x between BDN processes, interleaved master/branch runs in a quiet session agreed to 3–5%). In-process interleaved (paired) comparisons cancel the drift; their A/A floor (A2/A, same code twice, per-round ratio) has an inter-quartile range of about ±3–5% (sequential, wider for Small fixed: 0.933..1.032) and ±3–5% (64-client throughput), with per-seed medians within 0.969–1.020 of 1.0, so a median within about 3% of 1.0 is "no measurable difference", not equality.
* Ratios are stated with uncertainty: ± is the propagated BenchmarkDotNet 99.9% error of the two means. **Where the interval contains 1, the text says "no measurable difference"**; this is not a claim of equality. Many Kestrel rows have StdDev 5–20% of the mean (multimodal), so small differences are not resolvable there.
* "CL" in read rows means *request* Content-Length; "Chunked" in Kestrel rows is the request framing.

## Design decisions: in-process paired data (primary)

Harness: [PairedKestrel.cs](PairedKestrel.cs), extended in this round: `--hosts A,A2,B,C,C_CL,C_PIPE,C_HANDREAD,C_VJ` selects the hosts, `--gc-per-batch` forces `GC.Collect()` + `WaitForPendingFinalizers()` before **every** host batch (default: once per round), and every CSV row records the process-wide gen0/1/2 collection counts during the batch (the report prints collections per 1000 requests). Server GC is selected with `DOTNET_gcServer=1` (the run header prints `gc=server`). Design alternatives, all in the same process as A, A2 and C:

| Host | Configuration |
|---|---|
| C_CL | shipped formatters, but the response is written by the hand pipe writer that sets the response `Content-Length` (`HandPipeOutputFormatter(true)`, the `Shipped_Read_PipeWrite_WithContentLength` variant). The harness verifies with `ResponseHeadersRead` that only C_CL sends a Content-Length header (all others are chunked). |
| C_PIPE | the same `HandPipeOutputFormatter` as C_CL but **without** Content-Length (`HandPipeOutputFormatter(false)`): the control that isolates the header (C_CL/C_PIPE) from the hand-written writer (C_PIPE/C). Verified to send no Content-Length. Added in a later round at the head that follows `350d09d`; its data is in [results/paired-design-cl/](results/paired-design-cl/) and below. |
| C_HANDREAD | hand-written `Request.Body`-into-Content-Length-buffer reader (`HandStreamInputFormatter`) + the shipped writer (`Hand_Read_Shipped_Write`); its call is verified |
| C_VJ | `AddJsonSrcGen(o => o.ValidateJson = true)` |

**Measured at:** library/generator at `15a850a1b52ff0fd995e5067bd2fb095cf5d419b` (PR head) with [PairedKestrel.cs](PairedKestrel.cs) as committed in `350d09d` (`git diff 15a850a..350d09d -- Benchmarks.AspNetCore/PairedKestrel.cs` is +102/-33 and is exactly this round's harness extension: the `--hosts` and `--gc-per-batch` options, the gen0/1/2 columns, the C_CL/C_HANDREAD/C_VJ hosts with their identity checks, and the pooled `--paired-report`; the working tree was clean at `350d09d` and the file's last write precedes the first run, so no later harness edit is involved), 2026-11-30 12:50–13:40 local, Windows 11, i9-13905H, .NET 10.0.15, process affinity 0xFF, 3 processes (seeds 1, 2, 3) x 41 rounds x ~50 ms batches (sequential) or 200 ms slices with 64 clients (concurrent), about 1 s warm-up per host. Cells below are `median [p25..p75 of per-round ratios, pooled over 3 seeds x 41 rounds] (min..max of the three per-seed medians)`. Sequential: ratio < 1 = faster (lower latency); concurrent: ratio > 1 = more throughput. Raw CSVs and complete tables (incl. absolute medians and GC counts): [results/paired-design/](results/paired-design/), [paired-gc-ws](results/paired-gc-ws/), [paired-gc-server](results/paired-gc-server/), [paired-gc-ws-pb](results/paired-gc-ws-pb/), [paired-gc-server-pb](results/paired-gc-server-pb/); the same tables are in the repo-external summary `jsg50-final-numbers.md`.

### Design alternatives, sequential (workstation GC, once-per-round collect; A2/A = A/A floor)

| Payload | Request | C/A | A2/A | B/A | C_CL/C | C_HANDREAD/C | C_VJ/C | C_VJ/A |
|---|---|---|---|---|---|---|---|---|
| Small_1Item | fixed | 0.906 [0.858..0.948] (0.894..0.918) | 0.989 [0.933..1.032] (0.966..1.005) | 1.002 [0.959..1.041] (0.975..1.010) | 0.991 [0.941..1.040] (0.955..1.002) | 1.003 [0.967..1.075] (0.992..1.039) | 1.005 [0.968..1.088] (1.001..1.016) | 0.910 [0.869..0.967] (0.901..0.925) |
| Small_1Item | chunked | 0.916 [0.874..0.954] (0.902..0.926) | 1.008 [0.967..1.050] (1.007..1.022) | 1.005 [0.958..1.050] (0.995..1.013) | 1.000 [0.965..1.051] (0.995..1.022) | 1.005 [0.972..1.054] (1.000..1.028) | 1.009 [0.973..1.047] (1.007..1.016) | 0.927 [0.892..0.981] (0.924..0.942) |
| Large_1000Items | fixed | 0.683 [0.655..0.723] (0.664..0.716) | 1.004 [0.972..1.051] (0.993..1.014) | 1.003 [0.962..1.048] (0.994..1.030) | 0.986 [0.954..1.024] (0.975..0.986) | 1.001 [0.967..1.038] (0.985..1.002) | 1.232 [1.141..1.287] (1.168..1.270) | 0.834 [0.800..0.877] (0.820..0.842) |
| Large_1000Items | chunked | 0.659 [0.631..0.690] (0.656..0.667) | 0.997 [0.975..1.028] (0.993..1.007) | 0.996 [0.955..1.028] (0.985..1.017) | 0.965 [0.918..1.005] (0.941..0.977) | 1.004 [0.959..1.048] (0.988..1.007) | 1.176 [1.132..1.255] (1.167..1.179) | 0.786 [0.755..0.818] (0.782..0.794) |

### Design alternatives, 64 concurrent clients (hosts A, A2, C, C_CL only)

| Payload | Request | C/A | A2/A | C_CL/C | C_CL/A |
|---|---|---|---|---|---|
| Small_1Item | fixed | 1.051 [0.993..1.101] (1.041..1.065) | 1.012 [0.959..1.051] (0.995..1.024) | 1.010 [0.979..1.059] (1.000..1.026) | 1.067 [1.015..1.124] (1.037..1.103) |
| Small_1Item | chunked | 1.057 [1.006..1.116] (1.050..1.068) | 1.001 [0.944..1.053] (0.992..1.010) | 0.997 [0.924..1.044] (0.989..1.009) | 1.063 [1.011..1.112] (1.053..1.072) |
| Large_1000Items | fixed | 1.466 [1.391..1.551] (1.453..1.512) | 0.963 [0.916..1.037] (0.956..0.966) | 0.889 [0.841..0.943] (0.862..0.892) | 1.306 [1.248..1.368] (1.296..1.337) |
| Large_1000Items | chunked | 1.554 [1.473..1.643] (1.526..1.579) | 0.987 [0.938..1.044] (0.964..0.998) | 0.887 [0.842..0.929] (0.872..0.908) | 1.386 [1.308..1.457] (1.385..1.389) |

* **Response Content-Length control (C_PIPE): the header itself is the cost.** C_PIPE is the same hand pipe writer as C_CL without Content-Length. Concurrent, Large: **C_CL/C_PIPE 0.888 (fixed) and 0.897 (chunked)** (IQR 0.86..0.92, per-seed medians 0.883..0.908) while **C_PIPE/C is 0.993 / 0.991** (inside the floor): the whole loss comes from sending the header, not from the hand-written writer. Small: 1.002-1.003 (no difference). Sequential (one process): C_CL/C_PIPE 0.968 / 0.974 on Large (IQR upper bound 0.995 / 0.999, i.e. a 2-3% gain that is just resolvable) and 0.995 / 0.987 on Small (inside the floor). Full tables below.
* **Response Content-Length: leave it unset (keep).** Sequential, setting it is at most about 1.5–3.5% faster on Large (C_CL/C 0.965 chunked, 0.986 fixed; both IQRs include 1.0, and the per-seed medians never exceed 1.0) and no difference on Small (0.991, 1.000). **Concurrent (64 clients), it costs about 11% of Large throughput** (C_CL/C 0.887 chunked, 0.889 fixed; IQR 0.84..0.94 excludes 1.0, all seed medians 0.862–0.908), Small 0.997–1.010 (no difference). The multi-millisecond Windows timer-stall seen with the old formatter (below) did **not** show up as a sequential latency penalty for C_CL in this run at this head; the measurable cost now is the concurrent one. Either way the data does not favour setting the header.
* **Read strategy: keep the shipped reader.** The hand `Request.Body` reader is indistinguishable from it end to end (C_HANDREAD/C 1.001–1.005 sequential in all four configurations, inside the floor; sequential only).
* **ValidateJson cost: about +18–23% end to end on Large, none on Small.** C_VJ/C 1.232 (fixed) and 1.176 (chunked) on Large, 1.005 and 1.009 on Small (inside the floor); vs STJ reflection C_VJ/A is still 0.83 / 0.79 on Large and 0.91 / 0.93 on Small. This is the read-only BDN cost (1.64x of the read, about 135 µs) diluted by the rest of the HTTP round trip. Re-measured at the final head (including concurrently) in the section below: the cost is larger there (sequential Large C_VJ/C 1.28 / 1.37, concurrent 0.85 / 0.86 of C's throughput), so treat the earlier +18–23% as a lower bound.
* **A2/A floor** (same code twice): sequential 0.989–1.008, concurrent 0.963–1.012, IQR about ±3–5% (Small fixed sequential is the widest, 0.933..1.032).

### ValidateJson at the final head (hosts A, A2, C, C_VJ)

Run at `3af0a31` (clean tree; library, generator, formatters and [PairedKestrel.cs](PairedKestrel.cs) as committed there), 2026-11-30 14:38–14:49 local, i9-13905H, .NET 10, workstation GC with `--gc-per-batch`, affinity 0xFF, `--hosts A,A2,C,C_VJ`, sequential and concurrent (64 clients), 3 seeds x 41 rounds each. Cells: `median [p25..p75 of per-round ratios, pooled] (min..max of the three per-seed medians)`. Sequential: ratio < 1 = faster; concurrent: ratio > 1 = more throughput. Raw CSVs, run log and the complete report (absolute medians, GC counts, per-round min..max): [results/paired-vj-head/](results/paired-vj-head/). This run was noisier than the earlier ones (per-round min..max reach far outside the IQR, especially Small sequential), so the IQRs and per-seed ranges are the figures to use.

| Mode | Payload | Request | C_VJ/C | C_VJ/A | C/A |
|---|---|---|---|---|---|
| sequential | Small_1Item | fixed | 1.018 [0.932..1.106] (0.980..1.051) | 0.941 [0.856..1.011] (0.933..1.010) | 0.917 [0.873..0.979] (0.903..0.935) |
| sequential | Small_1Item | chunked | 1.027 [0.987..1.169] (1.016..1.152) | 0.919 [0.857..1.114] (0.911..0.990) | 0.886 [0.797..1.044] (0.858..0.887) |
| sequential | Large_1000Items | fixed | 1.367 [1.258..1.445] (1.272..1.425) | 0.920 [0.860..0.973] (0.875..0.964) | 0.681 [0.648..0.719] (0.648..0.693) |
| sequential | Large_1000Items | chunked | 1.277 [1.182..1.362] (1.262..1.312) | 0.819 [0.770..0.910] (0.798..0.900) | 0.649 [0.617..0.680] (0.635..0.661) |
| concurrent | Small_1Item | fixed | 1.004 [0.947..1.098] (0.989..1.131) | 1.037 [0.961..1.133] (1.001..1.058) | 1.044 [0.967..1.115] (0.923..1.059) |
| concurrent | Small_1Item | chunked | 0.986 [0.933..1.046] (0.984..0.986) | 1.042 [0.983..1.105] (1.038..1.056) | 1.052 [0.992..1.089] (1.043..1.062) |
| concurrent | Large_1000Items | fixed | 0.857 [0.772..0.919] (0.854..0.864) | 1.289 [1.144..1.406] (1.263..1.315) | 1.464 [1.346..1.663] (1.425..1.477) |
| concurrent | Large_1000Items | chunked | 0.846 [0.792..0.916] (0.840..0.868) | 1.344 [1.245..1.461] (1.304..1.374) | 1.596 [1.458..1.708] (1.512..1.655) |

* ValidateJson costs about 28–37% of end-to-end latency on Large sequentially (about 15% less throughput concurrently), and nothing resolvable on Small. It stays faster than STJ reflection on Large (C_VJ/A 0.82–0.92 sequential, 1.29–1.34 concurrent throughput) and about even to slightly ahead on Small. C/A reproduces the earlier numbers (Large 0.65–0.68 sequential, 1.46–1.60 concurrent).

### Content-Length control: C_PIPE (hosts A, A2, C, C_PIPE, C_CL)

Run after `350d09d` (library, generator and formatters unchanged; only [PairedKestrel.cs](PairedKestrel.cs) gained the C_PIPE host and the C_CL/C_PIPE report rows), 2026-11-30 13:59–14:10 local, i9-13905H, .NET 10, workstation GC with `--gc-per-batch` (collect before every host batch, as the primary runs), affinity 0xFF, 41 rounds per process; concurrent: seeds 1, 2, 3 (200 ms slices, 64 clients); sequential: seed 1 only. Cells: `median [p25..p75 of per-round ratios] (min..max of the per-seed medians)`. Raw CSVs, run log and the complete report with absolute medians and GC counts: [results/paired-design-cl/](results/paired-design-cl/).

Sequential (1 process, seed 1; the parenthesised range is therefore a single value):

| Payload | Request | C_CL/C_PIPE (header only) | C_PIPE/C (hand pipe writer, no header) | C_CL/C | A2/A (floor) |
|---|---|---|---|---|---|
| Small_1Item | fixed | 0.995 [0.977..1.008] (0.995..0.995) | 1.003 [0.986..1.022] (1.003..1.003) | 0.993 [0.981..1.002] (0.993..0.993) | 1.002 [0.985..1.028] (1.002..1.002) |
| Small_1Item | chunked | 0.987 [0.929..1.003] (0.987..0.987) | 1.002 [0.992..1.011] (1.002..1.002) | 0.988 [0.946..0.999] (0.988..0.988) | 1.000 [0.989..1.023] (1.000..1.000) |
| Large_1000Items | fixed | 0.968 [0.944..0.995] (0.968..0.968) | 1.001 [0.978..1.028] (1.001..1.001) | 0.979 [0.950..0.995] (0.979..0.979) | 1.000 [0.983..1.017] (1.000..1.000) |
| Large_1000Items | chunked | 0.974 [0.963..0.999] (0.974..0.974) | 1.000 [0.985..1.010] (1.000..1.000) | 0.972 [0.959..0.996] (0.972..0.972) | 0.998 [0.987..1.010] (0.998..0.998) |

64 concurrent clients (3 processes, seeds 1-3):

| Payload | Request | C_CL/C_PIPE (header only) | C_PIPE/C (hand pipe writer, no header) | C_CL/C | A2/A (floor) |
|---|---|---|---|---|---|
| Small_1Item | fixed | 1.003 [0.979..1.029] (0.999..1.007) | 1.004 [0.972..1.019] (0.989..1.010) | 1.002 [0.986..1.020] (0.993..1.008) | 0.999 [0.981..1.028] (0.992..1.011) |
| Small_1Item | chunked | 1.002 [0.989..1.019] (0.997..1.007) | 1.002 [0.977..1.014] (1.000..1.008) | 1.002 [0.989..1.017] (1.000..1.004) | 1.002 [0.985..1.020] (0.996..1.008) |
| Large_1000Items | fixed | 0.888 [0.863..0.922] (0.883..0.900) | 0.993 [0.961..1.023] (0.992..1.002) | 0.881 [0.859..0.910] (0.873..0.899) | 0.992 [0.965..1.009] (0.986..0.997) |
| Large_1000Items | chunked | 0.897 [0.868..0.925] (0.884..0.908) | 0.991 [0.956..1.036] (0.984..0.997) | 0.892 [0.863..0.917] (0.879..0.896) | 0.981 [0.939..1.002] (0.959..0.986) |

Reading: the C_PIPE control separates two possible causes of the concurrent Large loss. C_PIPE/C is 1.0 within the floor (A2/A 0.98–0.99 with IQR about ±3%), so the hand-written pipe writer is not the cause; adding Content-Length alone moves throughput by 0.88–0.90 (about −11%) with an IQR that excludes 1.0 and all three seed medians below 0.91. Sequentially the header is a small gain on Large (2–3%), so the sequential and the concurrent results point in opposite directions and the shipped formatter keeps leaving the length unset. Absolute concurrent Large medians in seed 1–3: C about 4,600–4,900 req/s, C_PIPE about the same, C_CL about 4,100–4,250.

### GC representativeness: workstation vs server GC, with and without a collect before every batch

Same hosts A, A2, B, C in all four cells (3 seeds each). "collect/batch" = `--gc-per-batch`. Cells as above (`median [IQR] (per-seed median range)`), ratio C/A.

Sequential, C/A:

| Payload | Request | Workstation | Server | Workstation + collect/batch | Server + collect/batch |
|---|---|---|---|---|---|
| Small_1Item | fixed | 0.941 [0.889..1.016] (0.937..0.958) | 0.928 [0.890..0.980] (0.910..0.935) | 0.922 [0.894..0.952] (0.912..0.926) | 0.939 [0.880..0.991] (0.931..0.950) |
| Small_1Item | chunked | 0.927 [0.896..0.965] (0.921..0.940) | 0.923 [0.891..0.957] (0.903..0.957) | 0.915 [0.888..0.952] (0.910..0.922) | 0.923 [0.879..0.960] (0.902..0.942) |
| Large_1000Items | fixed | 0.715 [0.689..0.741] (0.681..0.727) | 0.754 [0.640..1.096] (0.694..1.007) | 0.678 [0.659..0.699] (0.677..0.686) | 0.680 [0.647..0.713] (0.676..0.698) |
| Large_1000Items | chunked | 0.696 [0.661..0.742] (0.675..0.712) | 0.690 [0.615..0.960] (0.642..0.888) | 0.655 [0.632..0.682] (0.643..0.662) | 0.656 [0.625..0.682] (0.645..0.665) |

Concurrent, C/A:

| Payload | Request | Workstation | Server | Workstation + collect/batch | Server + collect/batch |
|---|---|---|---|---|---|
| Small_1Item | fixed | 1.054 [1.017..1.087] (1.050..1.054) | 1.059 [1.027..1.090] (1.053..1.062) | 1.054 [1.018..1.107] (1.036..1.101) | 1.046 [1.000..1.106] (1.033..1.059) |
| Small_1Item | chunked | 1.055 [1.035..1.082] (1.049..1.068) | 1.056 [1.042..1.076] (1.049..1.077) | 1.052 [1.027..1.072] (1.049..1.052) | 1.051 [0.987..1.089] (0.990..1.053) |
| Large_1000Items | fixed | 1.495 [1.442..1.554] (1.469..1.503) | 1.584 [1.442..1.738] (1.575..1.595) | 1.481 [1.429..1.527] (1.440..1.490) | 1.414 [1.282..1.581] (1.382..1.445) |
| Large_1000Items | chunked | 1.578 [1.481..1.675] (1.542..1.591) | 1.564 [1.357..1.766] (1.476..1.697) | 1.567 [1.503..1.634] (1.530..1.597) | 1.623 [1.525..1.730] (1.540..1.639) |

A/A floor A2/A, sequential:

| Payload | Request | Workstation | Server | Workstation + collect/batch | Server + collect/batch |
|---|---|---|---|---|---|
| Small_1Item | fixed | 0.988 [0.918..1.061] (0.982..1.002) | 0.994 [0.962..1.036] (0.990..1.004) | 0.998 [0.972..1.026] (0.983..1.007) | 1.000 [0.940..1.064] (0.969..1.010) |
| Small_1Item | chunked | 1.002 [0.949..1.045] (0.998..1.007) | 1.007 [0.978..1.035] (1.000..1.030) | 1.006 [0.974..1.036] (1.000..1.011) | 0.992 [0.952..1.039] (0.983..0.993) |
| Large_1000Items | fixed | 0.998 [0.979..1.031] (0.993..1.001) | 1.004 [0.895..1.071] (0.990..1.020) | 1.005 [0.971..1.036] (1.004..1.008) | 1.007 [0.957..1.050] (1.002..1.020) |
| Large_1000Items | chunked | 0.992 [0.948..1.043] (0.984..1.012) | 1.016 [0.921..1.199] (0.991..1.050) | 0.990 [0.971..1.027] (0.988..0.994) | 0.996 [0.952..1.042] (0.979..1.011) |

A/A floor A2/A, concurrent:

| Payload | Request | Workstation | Server | Workstation + collect/batch | Server + collect/batch |
|---|---|---|---|---|---|
| Small_1Item | fixed | 1.005 [0.964..1.035] (0.988..1.013) | 1.006 [0.978..1.031] (1.000..1.013) | 0.996 [0.962..1.030] (0.995..1.002) | 1.003 [0.955..1.082] (0.988..1.024) |
| Small_1Item | chunked | 0.999 [0.984..1.015] (0.996..1.004) | 0.997 [0.975..1.019] (0.994..1.004) | 0.997 [0.965..1.028] (0.997..0.998) | 0.995 [0.926..1.028] (0.918..1.008) |
| Large_1000Items | fixed | 0.976 [0.943..1.022] (0.962..0.993) | 1.022 [0.956..1.095] (1.012..1.048) | 0.982 [0.942..1.011] (0.958..0.997) | 1.027 [0.912..1.135] (1.024..1.044) |
| Large_1000Items | chunked | 1.011 [0.947..1.062] (1.000..1.014) | 0.968 [0.879..1.101] (0.949..0.995) | 1.011 [0.968..1.059] (0.996..1.065) | 1.006 [0.959..1.071] (0.997..1.024) |

Findings (B/A is 0.97–1.04 in every cell, no effect of STJ source generation; see the per-directory summaries):
* **Server GC does not change the conclusion.** C/A sequential Large is 0.65–0.75 and concurrent Large 1.41–1.62 in all four GC settings; Small is 0.92–0.94 sequential and 1.05–1.06 concurrent in all four. Server GC reduces collections by roughly an order of magnitude (Large sequential about 50 gen0 per 1000 requests under workstation GC vs about 3–7 under server GC; concurrent about 21 vs about 5) and raises A's absolute concurrent throughput modestly, for A and C alike.
* **Without a per-batch collect, Server GC makes the sequential comparison noisy:** C/A Large IQR widens to 0.615..0.960 (chunked) and 0.640..1.096 (fixed), and one seed's median was 1.007 (fixed) / 0.888 (chunked), because a gen2 landing in one host's batch is not paired away; the A/A floor widens too (A2/A Large chunked IQR 0.921..1.199). **The per-batch collect removes that noise** (server C/A Large chunked 0.656 [0.625..0.682], per-seed 0.645–0.665; floor IQR back to ±4–5%) and moves workstation C/A by about 4–6 points in C's favour (Large 0.696→0.655 chunked, 0.715→0.678 fixed; Small 0.927→0.915, 0.941→0.922). So the once-per-round collect used by the earlier paired run understates C's advantage on Large by a few points sequentially; the effect is small relative to the 30% difference.
* Concurrent ratios are insensitive to the per-batch collect, except server GC with the collect on Large fixed (C/A 1.414 [1.282..1.581] vs 1.584 for server GC without the collect; per-seed 1.382–1.445, the one cell where GC mode moved the concurrent ratio by about 0.1).

## Paired in-process Kestrel A/B/C (earlier run at `d5b92cc`; superseded where it overlaps with the tables above)

Measured at library/generator `d5b92cc` (before `15a850a`, which changed UTF-16 output and request-body growth in the formatters); re-measured at `15a850a` for A/A2/B/C in the GC tables above (workstation, once-per-round collect), which agree: sequential Large C/A 0.70–0.72 vs 0.68–0.70 here, concurrent 1.50–1.58 vs 1.49.

Harness: [PairedKestrel.cs](PairedKestrel.cs) (`dotnet run -c Release -- --paired-kestrel --mode seq|conc --seed N --affinity 0xFF --out results/paired-kestrel`; `--paired-report <dir>` aggregates the CSVs). **One process** hosts four real Kestrel servers on 127.0.0.1 (HTTP/1.1 only, same `EchoController`, `[ApiController]`):

| Host | Configuration |
|---|---|
| A | `AddControllers()` default System.Text.Json (reflection) |
| A2 | an identical second reflection host: the A/A noise floor |
| B | STJ source-generated context (`MvcStjContext`) |
| C | `AddJsonSrcGen()` (the shipped formatters) |

Each host has its own keep-alive `HttpClient`. Payloads: Small (1 item) and Large (1000 items); request framing fixed (Content-Length) and chunked, as in the Kestrel suite. Startup verification per configuration: every host echoes the payload and keeps the renamed `item_name` property; only C writes CLR casing (`"Id"`, JsonSrcGen) while A, A2 and B write camelCase; only C produces the JsonSrcGen model-state message on malformed JSON; C's JsonSrcGen formatters precede MVC's STJ formatters.

* **Sequential:** 41 rounds per configuration; each round runs one ~50 ms batch of back-to-back POSTs on each host in a random order (after about 1 s warm-up per host, GC between rounds) and records the mean latency. Ratio = host / A **of the same round**.
* **Concurrent:** the same, but each host gets a 200 ms slice with 64 client tasks; value = requests completed inside the slice (throughput; ratio above 1 is better).
* 3 separate processes (seeds 1, 2, 3, which change the rotation), each running all four configurations, process affinity pinned to logical CPUs 0–7 (mask 0xFF; client and all four servers share them). Windows 11, i9-13905H, .NET 10.0.15, workstation GC. Raw per-batch CSVs and full per-seed tables: [results/paired-kestrel/](results/paired-kestrel/) (`summary.md`, `tables.md`, `seq-seed{1,2,3}.csv`, `conc-seed{1,2,3}.csv`). Produced with the library and generator of `d5b92cc` and the harness [PairedKestrel.cs](PairedKestrel.cs) as later committed in `dac8009` (that commit changed only benchmark files and results, no library or generator code).

### Sequential (one keep-alive client; mean latency of a ~50 ms batch; ratio = host/A, below 1 = faster than A)

| Payload | Request | C/A median [p25..p75] (pooled 3 seeds x 41 rounds) | C/A per seed (1/2/3) | B/A median [p25..p75] | B/A per seed | A2/A (floor) median [p25..p75] | A2/A per seed |
|---|---|---|---|---|---|---|---|
| Small_1Item | fixed | 0.890 [0.870..0.921] | 0.900 / 0.884 / 0.891 | 0.998 [0.969..1.027] | 1.001 / 0.995 / 0.999 | 0.992 [0.963..1.019] | 1.007 / 0.985 / 0.994 |
| Small_1Item | chunked | 0.903 [0.884..0.920] | 0.903 / 0.911 / 0.895 | 0.993 [0.979..1.011] | 0.999 / 0.992 / 0.993 | 0.997 [0.976..1.017] | 0.991 / 0.988 / 1.006 |
| Large_1000Items | fixed | 0.701 [0.680..0.720] | 0.681 / 0.724 / 0.691 | 0.994 [0.981..1.010] | 0.988 / 0.994 / 1.002 | 0.998 [0.985..1.008] | 0.995 / 0.999 / 0.999 |
| Large_1000Items | chunked | 0.682 [0.658..0.707] | 0.681 / 0.720 / 0.657 | 0.994 [0.981..1.007] | 0.994 / 0.994 / 0.995 | 1.000 [0.984..1.018] | 0.999 / 1.000 / 1.002 |

Absolute (shows the cross-process drift that the pairing cancels):

| Payload | Request | A median per seed (1/2/3) | C median per seed |
|---|---|---|---|
| Small_1Item | fixed | 51.2 us / 57.3 us / 52.0 us | 45.0 us / 50.7 us / 45.9 us |
| Small_1Item | chunked | 54.0 us / 66.8 us / 52.1 us | 48.3 us / 60.8 us / 46.6 us |
| Large_1000Items | fixed | 622.8 us / 777.4 us / 608.3 us | 423.3 us / 565.0 us / 420.5 us |
| Large_1000Items | chunked | 661.9 us / 826.1 us / 630.5 us | 444.6 us / 588.7 us / 417.1 us |

### Concurrent (64 clients; requests completed in a fixed 200 ms slice; ratio = host/A, above 1 = more throughput than A)

| Payload | Request | C/A median [p25..p75] (pooled 3 seeds x 41 rounds) | C/A per seed (1/2/3) | B/A median [p25..p75] | B/A per seed | A2/A (floor) median [p25..p75] | A2/A per seed |
|---|---|---|---|---|---|---|---|
| Small_1Item | fixed | 1.056 [1.024..1.101] | 1.042 / 1.056 / 1.068 | 1.002 [0.974..1.039] | 1.000 / 1.002 / 1.019 | 1.008 [0.979..1.047] | 0.989 / 1.020 / 1.020 |
| Small_1Item | chunked | 1.054 [1.023..1.076] | 1.052 / 1.056 / 1.049 | 1.003 [0.964..1.028] | 1.015 / 0.995 / 1.005 | 1.004 [0.980..1.026] | 1.002 / 1.000 / 1.010 |
| Large_1000Items | fixed | 1.490 [1.439..1.560] | 1.484 / 1.485 / 1.498 | 0.977 [0.938..1.017] | 0.990 / 0.973 / 0.977 | 0.993 [0.955..1.036] | 0.987 / 0.994 / 0.998 |
| Large_1000Items | chunked | 1.486 [1.397..1.583] | 1.548 / 1.477 / 1.463 | 0.968 [0.915..1.025] | 0.951 / 0.968 / 0.988 | 0.983 [0.923..1.050] | 1.017 / 0.979 / 0.969 |

Absolute:

| Payload | Request | A median per seed (1/2/3) | C median per seed |
|---|---|---|---|
| Small_1Item | fixed | 57895 req/s / 75255 req/s / 46010 req/s | 59300 req/s / 78775 req/s / 49545 req/s |
| Small_1Item | chunked | 85680 req/s / 63835 req/s / 57100 req/s | 89965 req/s / 67045 req/s / 58565 req/s |
| Large_1000Items | fixed | 2750 req/s / 2505 req/s / 2700 req/s | 3925 req/s / 3850 req/s / 4020 req/s |
| Large_1000Items | chunked | 2150 req/s / 1845 req/s / 1770 req/s | 3320 req/s / 2660 req/s / 2545 req/s |

Reading:
* **A/A floor:** A2/A medians are 0.983–1.008 pooled (per-seed 0.969–1.020) with IQR about ±2% sequential and ±3–5% concurrent (min..max wider), so differences below about 3% are not distinguishable from no change. Across the three processes the absolute A latency differs by up to 1.31x sequential (Large chunked 630.5–826.1 µs, Large fixed 1.28x) and up to 1.64x concurrent (Small fixed 46,010–75,255 req/s), while the per-seed median C/A ranges are 0.016–0.063 sequential (Large chunked 0.657–0.720, Large fixed 0.681–0.724, Small 0.884–0.911) and 0.007–0.085 concurrent (Large chunked 1.463–1.548, Large fixed 1.484–1.498, Small 1.042–1.068): this is the drift the pairing removes, and the residual per-seed spread to expect.
* **JsonSrcGen (C) vs STJ reflection (A), sequential:** Large 0.68–0.70 (fixed and chunked; faster by about 30%), Small 0.89–0.90 (about 10% faster), consistent across all three seeds and outside the floor. **Concurrent, 64 clients:** Large 1.49x throughput (fixed and chunked), Small 1.05–1.06x (small but above the ±3% floor in all three seeds).
* **STJ source-gen (B) vs reflection (A):** 0.99–1.00 sequential (no difference); concurrent Small 1.00, Large 0.97–0.98 (at the edge of the floor, if anything slightly lower throughput).
* Differences from the BDN table below: the paired run shows the Large fixed-length request at 0.70, where BDN's single process reported 0.89 ± 0.21 (no measurable difference; that row was multimodal), and Small fixed at 0.89 vs BDN's 0.91 ± 0.12. The paired numbers supersede the BDN Kestrel ratios for small and medium claims.
* The 64-client table above (in-process paired, Kestrel/MVC echo) **supersedes** the older load tables below.
* Limits: client and servers share one process and 8 logical CPUs, loopback only, one machine; the host is shared with other agents (contention notes in the result files); Windows-only (the response Content-Length stall noted below is a Windows observation, and was not reproduced as a sequential latency penalty in the C_CL run above).

## Benchmark sessions

Every report states the commit it was produced at. Within one table all rows come from one BenchmarkDotNet invocation (one build, one session).

| Report | When (local) | Produced at |
|---|---|---|
| **Paired design alternatives + GC modes (C_CL, C_HANDREAD, C_VJ; workstation/server GC, per-batch collect; 3 processes each)** | 2026-11-30 12:50–13:40 | `15a850a` library/generator + [PairedKestrel.cs](PairedKestrel.cs) as committed in `350d09d` |
| **Content-Length control (C_PIPE; hosts A, A2, C, C_PIPE, C_CL; workstation GC, per-batch collect)** | 2026-11-30 13:59–14:10 | `350d09d` + the C_PIPE host in [PairedKestrel.cs](PairedKestrel.cs) |
| Paired in-process Kestrel A/B/C (sequential + 64 clients, 3 processes each) | 2026-11-30 11:35–11:46 | `d5b92cc` library/generator + the harness [PairedKestrel.cs](PairedKestrel.cs) as committed in `dac8009` |
| Kestrel (36 cases, one invocation of the whole class) | 2026-11-30 07:02–07:20 (rerun, uncontended) | `d489b80c8323d2490a21c6b742fb77e34a271d5b` (final PR head; working-tree generator, clean `bin`/`obj`) |
| [Windows](results/followup-windows-load.md) and [WSL2](results/followup-linux-load.md) load (24 rows each) | 2026-11-29 10:04–10:22 | `23fc8cc` (older template and converter parsing than the head; superseded by the paired concurrent run) |
| ShippedFormatterRead (24 cases, one invocation of the whole class) | 2026-11-30 07:20–07:39 (rerun, uncontended) | `d489b80c8323d2490a21c6b742fb77e34a271d5b` (same tree as the Kestrel row) |
| ShippedFormatterReadCompleted (4 cases) | 2026-11-29 02:35–02:40 | working tree on top of `a103398`, committed as `1924298`. Not rerun. |
| ShippedFormatterWrite (10 cases, one invocation of the whole class) | 2026-11-30 06:38–06:44 | `d489b80c8323d2490a21c6b742fb77e34a271d5b` (same tree as the Kestrel row) |
| MVC selection, TypeDispatch, Content-Length probes | 2026-11-28 19:50–22:22 (probes 2026-11-29 00:38) | working trees between `d188491` and `bc4d7dc` (probes: before `5053b63`). Not rerun; absolute numbers are from earlier sessions. |
| GuidSerialize (master vs branch, 6 interleaved runs) | 2026-11-30 05:33–05:50 | working tree on top of `490390e` (Guid hex table fix); see [Round 8 in REGRESSION.md](REGRESSION.md#round-8-guid-hex-table-fix) |
| Serializer-core `JsonUtf8Builder.Append` resize (CuriousBenchmarks A/B, builder micro-benchmarks) | 2026-11-29 03:40–09:45 | `23fc8cc` (the measured package also contained the `SkipProperty` rewrite, since removed from this PR); see [Round 5 in REGRESSION.md](REGRESSION.md#round-5-jsonutf8builderappend-resize-in-23fc8cc-vs-master) |

Headline (ratios vs the comparison named, ± propagated 99.9% error; Kestrel, Read and Write numbers are from the final head `d489b80`; load numbers from `23fc8cc`):
* Read formatter, vs the default shipped formatter (Small no CL, Small CL, Large no CL, Large CL): STJ reflection takes 2.23 ± 0.05 / 1.97 ± 0.07 / 2.50 ± 0.07 / 2.54 ± 0.05; STJ source-gen takes 2.23 ± 0.04 / 1.93 ± 0.10 / 2.62 ± 0.13 / 2.48 ± 0.06. The hand stream variant is 1.06 ± 0.02 / 0.89 ± 0.01 / 0.98 ± 0.04 / 0.96 ± 0.02 of the default shipped formatter (vs explicit `ValidateJson=false`, which runs the same code as the default: 1.04 ± 0.02 / 0.91 ± 0.02 / 0.97 ± 0.03 / 0.96 ± 0.02), i.e. within about 10% either way.
* Kestrel (real server, `d489b80`; Small fixed, Small chunked, Large fixed, Large chunked), shipped vs STJ **reflection**: 0.91 ± 0.12 (no measurable difference); 0.85 ± 0.10 (faster 15%); 0.89 ± 0.21 (no measurable difference); 0.69 ± 0.03 (faster 31%). Shipped vs STJ **source-gen**: 0.88 ± 0.12; 0.85 ± 0.09; 0.96 ± 0.21 (no measurable difference); 0.71 ± 0.03. STJ source-gen vs reflection: 1.04 ± 0.15; 1.00 ± 0.14; 0.93 ± 0.09; 0.97 ± 0.03 (no measurable difference). Where the interval contains 1 there is no measurable difference (see the verdict column in the Kestrel table; Small and Large-fixed rows have wide intervals).
* `ValidateJson=true` (Read report at `d489b80`; Small no CL, Small CL, Large no CL, Large CL): vs explicit `ValidateJson=false` (ratio of means ± propagated error; difference) 1.20 ± 0.03; +146.0 ns / 1.18 ± 0.02; +144.0 ns / 1.64 ± 0.02; +134.8 µs / 1.68 ± 0.04; +138.0 µs; vs the default shipped formatter 1.22 ± 0.03 / 1.16 ± 0.02 / 1.67 ± 0.04 / 1.67 ± 0.04. Allocation is identical (776 B / 145,248 B).
* Serializer-core change kept by this PR (`JsonUtf8Builder.Append` resize; `git diff master -- JsonSrcGen.Inputs` shows only `JsonUtf8Builder.cs`): CuriousBenchmarks A/B shows no measurable difference in 11 of 12 rows (one row 2.8% slower, inside run-to-run noise: the two baseline runs differ by 5% on that row), and on master a cold builder throws on long non-ASCII strings (an HTTP 500 through the output formatter), which the change fixes. The measured package also contained a `SkipProperty` rewrite that has since been removed from this PR (that benchmark never calls `SkipProperty`). Details and caveats in REGRESSION.md Round 5.
* The `SkipProperty` correctness fix (unknown properties containing arrays or escaped quotes, see the "Security limitation" section of the repository README) and its benchmarks (former rounds 6 and 6b, and the `CorePaths` project) moved to a separate PR, [#77](https://github.com/trampster/JsonSrcGen/pull/77). This PR leaves `SkipProperty` as on master.

### 64 concurrent clients (older, superseded)

> **Caveat.** These load tables are from `23fc8cc`, **not from the current head**. The converter's property parsing at that commit differed from the head (the `SkipProperty` changes were later moved to PR #77), and the formatter template was older. Host order was fixed (confounded with drift) and each cell had only two runs in separate processes. The **paired concurrent run in the section above (64 clients, same process, rotating host order, current head) supersedes this table**; keep the load tables only as history.

[Windows load: 24 rows](results/followup-windows-load.md) · [WSL2 Linux load: 24 rows](results/followup-linux-load.md). **Both were rerun at `23fc8cc`** (2026-11-29 10:04–10:22; Windows 64 workers, 15 s measured + 5 s warm-up, 2 runs per cell; Linux in WSL2 with a /tmp SDK 10.0.404, built from a copy of the same tree). Both runs per host/configuration use 5 s warmup and a 15 s request-start window, draining in-flight requests before taking end stats. HTTP/1.1 keeps connections alive; cleartext HTTP/2 multiplexes 64 workers over one connection. Server allocations are approximate process-wide GC deltas per attempt; client and server run on the same machine. Percentiles are full echo round-trip times, not just JSON. Host order was fixed (STJ reflection, STJ source-gen, AddJsonSrcGen); hardware and scheduling drift are confounded with host order. STJ reflection and STJ source-gen are separate variants and are compared separately below.

- **Windows:** AddJsonSrcGen had the highest req/s in 7 of 8 cell-run pairs (req/s run 1 / run 2: HTTP/1.1 Small 49,972 / 49,151 vs reflection 43,987 / 43,267 and source-gen 34,700 / 42,925; HTTP/1.1 Large 3,627 / 3,211 vs reflection 1,830 / 1,367 and source-gen 2,070 / 2,041; HTTP/2 Small 90,516 / 82,143 vs reflection 81,213 / 69,512 and source-gen 81,657 / 72,221; HTTP/2 Large run 1 1,525 vs reflection 1,430 and source-gen 1,440, a ~6% margin). The exception is HTTP/2 Large run 2, where AddJsonSrcGen (1,501) was below both STJ reflection (1,587) and STJ source-gen (1,694). Server allocation per request was lower than both STJ variants in every cell (e.g. HTTP/1.1 Large 150,029 B vs 152,343 / 152,337 B; Small 4,125 B vs 4,560 / 4,561 B). No errors.
- **WSL2:** AddJsonSrcGen led in 5 of 8 cell-run pairs (HTTP/1.1 Large 2,159 / 2,923 vs reflection 2,024 / 1,435 and source-gen 1,967 / 1,954; HTTP/1.1 Small run 1 73,188 vs 66,349 / 60,667; HTTP/2 Small run 1 47,359 vs 46,240 / 39,863; HTTP/2 Large run 2 1,124 vs 1,023 / 870). It was **not** first in HTTP/2 Large run 1 (694 vs reflection 796), nor in Small run 2 for HTTP/1.1 (13,051 vs reflection 15,465, source-gen 12,924) and HTTP/2 (24,398 vs reflection 27,637, source-gen 20,749). Run 2 of both Small cells was depressed for all hosts by 3–5x (HTTP/1.1 reflection 66,349 → 15,465 req/s), i.e. WSL scheduling noise; treat Small WSL2 run 2 as unreliable. It did not always win p99 (HTTP/1.1 Large run 1: 158.15 vs reflection 118.50 ms). Server allocation per request was lower than both STJ variants in every cell. No errors, no timeouts this time.

Compared with the previous load run (`5053b63`), no row is directly comparable: absolute throughput changed by up to several-fold in both directions on this shared machine. Each result file starts with the commit it was produced at.

### Is the response Content-Length stall Windows-only?

[Linux probe](results/followup-linux-probe.md) and [Windows probe](results/followup-windows-probe.txt), each 2,000 samples per pass. For Large with a fixed-length **request**, the hand pipe controls differ only by adding a **response** Content-Length: Windows p90 was 15.23 ms with the header vs 7.73 ms without (added-header repeat 11.11 ms; shipped repeat 1.70 ms); Ubuntu/WSL2 p90 was 0.92 vs 0.96 ms (added-header repeat 1.16 ms). The fixed-request stall reproduced on this Windows host, not in this Linux environment; this doesn't establish a universal OS boundary or mechanism. Large chunked requests were noisier. On WSL2 Large fixed, shipped p50/p90/p99 was 0.63/0.97/1.78 ms vs 1.06/1.48/2.40 for STJ source-gen and 1.65/4.96/6.08 for the initial STJ reflection pass (repeat 0.97/1.34/2.18). Small fixed and Large chunked do not show a consistent shipped win across percentiles and passes.

**Contention:** see "Machine contention" below. The Content-Length probes were gated by a pre-flight process check only (no foreign `cb-paper`/`cb-head` BDN process found, zero wait; produced before `5053b63`, not rerun). The `23fc8cc` Kestrel and load runs were sampled/gated as described there. None of this rules out other load, thermal drift or WSL scheduling noise.

## Historical benchmark suites

| Suite | Class | What it measures |
|---|---|---|
| A | `TypeDispatchN01..N64` | type -> index dispatch strategies (micro) |
| B | `MvcInputFormatterSelection`, `MvcOutputFormatterSelection` | MVC's formatter selection with 1 vs N formatters, real MVC types |
| Read | `ShippedFormatterRead` | real `JsonSrcGenInputFormatter.ReadAsync(InputFormatterContext)` vs hand variant vs STJ formatter |
| Write | `ShippedFormatterWrite` | real `JsonSrcGenOutputFormatter.WriteAsync(OutputFormatterWriteContext)` vs hand variants vs STJ formatter |
| Read (completed body) | `ShippedFormatterReadCompleted` | the shipped read's zero-copy branch vs copy path on identical bodies |
| Kestrel | `Kestrel` | real Kestrel on 127.0.0.1 (HTTP/1.1), MVC echo controller, shared keep-alive `HttpClient` |

Run (BDN children need the same SDK/runtime as the parent; with the repo-local toolchain set `DOTNET_ROOT` and put it first on PATH):
`dotnet run -c Release -- --filter "*Kestrel*"` (also `*ShippedFormatterRead.*`, `*ShippedFormatterWrite*`, `*MvcInput*` `*MvcOutput*`, `*TypeDispatch*`).
`dotnet run -c Release -- --probe` runs a stopwatch-percentile diagnostic over sequential Kestrel round trips (large payload).
All suites use `[MediumRunJob]` (2 launches x 15 iterations, 10 warm-ups). The project uses the working-tree generator (`../JsonSrcGen/JsonSrcGen.csproj`; override with `JsonSrcGenProjectPath`).
`GuidSerialize` (converter only, REGRESSION.md Round 8) is compiled only with `JsonSrcGenCoreOnly=true`, which builds just that suite so the project also builds against a generator without the MVC formatters, such as master. Set both properties as environment variables so BenchmarkDotNet's rebuild sees them, and delete `bin` and `obj` when switching: `$env:JsonSrcGenCoreOnly='true'; dotnet run -c Release -- --filter "*GuidSerialize*"`.
Raw reports: [results/](results/). The Kestrel, ShippedFormatterRead and ShippedFormatterWrite reports were rerun whole-class at the final head `d489b80` (2026-11-30); the load tests stay at `23fc8cc`; the ReadCompleted, MVC and TypeDispatch reports keep the commits stated under "Benchmark sessions". [REGRESSION.md](REGRESSION.md) and `results/regression/` hold the serializer regression evidence.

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

### Machine contention (checked before and during each suite)

**Final head (`d489b80c8323d2490a21c6b742fb77e34a271d5b`, 2026-11-30):** each suite was gated by a Win32_Process check (BenchmarkDotNet, `Paired.dll`, `--benchmarkName`, `anonymousPipes`, testhost, `dotnet build/test/run/pack`, csc, `Benchmarks.*`, excluding this run's own process tree) and sampled every 20 s during the run (CPU % is system-wide at the sample). Logs: [results/regression/final/](results/regression/final/).

| Suite | Preflight | In-run samples with another benchmark/build process | System CPU at samples |
|---|---|---|---|
| Kestrel, 07:02:08–07:20:34 (rerun) | 0 foreign, waited 0 min | 0 of 53 | 8–34% |
| ShippedFormatterRead, 07:20:42–07:39:32 (rerun) | 0 foreign, waited 0 min | 0 of 55 | 8–36% |
| ShippedFormatterWrite, 06:38:24–06:44:01 | 0 foreign, waited 0 min | 0 of 16 | 15–39% |

**Earlier attempt, superseded:** the first Kestrel (06:00–06:19) and Read (06:19–06:38) runs at this head overlapped another worker's PR #77 `Paired.dll` benchmark (26 of 54 and 11 of 54 samples) and were discarded and rerun alone; the Write run was clean and kept. Process lists cannot see non-benchmark load (browsers, antivirus, thermal state), so the error bars remain the real evidence of steadiness.

**Round 5 (`23fc8cc`):** the same sampling was used for the Kestrel rerun (preflight 0 foreign, waited 0 min; 54 in-run samples, 0 with a foreign process) and before/after each load run (Windows and Linux/WSL2: foreign=False at START and END; the load tests were not sampled in between). Logs: [results/regression/round5/](results/regression/round5/). Process lists cannot see non-BDN load; during the later builder micro-benchmark runs the machine was visibly noisier (see REGRESSION.md Round 5).

For the earlier `a103398` suites (Kestrel, ShippedFormatterRead, ShippedFormatterReadCompleted, run back to back by one script) the process list was checked (Win32_Process command lines mentioning BenchmarkDotNet, `--benchmarkName`, `anonymousPipes`, `cb-paper`, `cb-head`, `Benchmarks.AspNetCore` or `Benchmarks.Serializers`, excluding the suite's own process tree) before each suite and every ~20 s during it: **0 foreign processes in the 3 preflight checks (no waiting) and in all 120 in-run samples**. The log is [results/regression/round4/contention-runlog-hf.txt](results/regression/round4/contention-runlog-hf.txt). This only detects other BenchmarkDotNet/CuriousBenchmarks processes: other agents' builds, browsers, antivirus, thermal/boost state and non-BDN load cannot be excluded, so the error bars are the real evidence of steadiness. The load/probe suites in the follow-up section above were checked only by a pre-flight check (no continuous sampling).

| Suite | Finished (local, 2026-11-29) | Wall time | Foreign BDN processes seen |
|---|---|---|---|
| Kestrel (36 cases, one invocation), `23fc8cc` rerun | 10:04 | 18.6 min | none (preflight + 54 samples) |
| Windows load (24 rows), `23fc8cc` | 10:13 | 8.2 min | none at START/END (not sampled between) |
| WSL2 load (24 rows), `23fc8cc` | 10:22 | 8.3 min | none at START/END (not sampled between) |
| Kestrel (36 cases), superseded `a103398` session | 02:16 | 17.6 min | none (preflight + 51 samples) |
| ShippedFormatterRead (superseded, 24 cases, one invocation) | 02:35 | 19.0 min | none (preflight + 56 samples) |
| ShippedFormatterReadCompleted | 02:40 | 4.4 min | none (preflight + 13 samples) |

Older suites below (MVC selection, TypeDispatch) are from earlier sessions (2026-11-28), with a before/after process-list check only; absolute numbers drifted by up to ~45% between identical-code sessions on this laptop (e.g. small read 604 vs 887 ns), so treat absolutes across sessions as +/-30% and compare only within one table.
Setups verify behaviour first: every formatter returns the expected value / output; Kestrel hosts check formatter registration order, wire casing (JsonSrcGen keeps CLR names, MVC's STJ is camelCase; both honour `item_name`), that the shipped input formatter produced its own model-state error on malformed JSON, and call counts for the hand formatters.

## Read: real `JsonSrcGenInputFormatter` (MediumRun, one invocation)

> **BDN cross-process numbers: large effects only.** One process per table, subject to the cross-process drift described under "How to read the numbers"; the in-process paired data above is primary for design decisions.

The body is a `StreamPipeReader` with 4 KB segments (Kestrel's block size), exposed as `Request.BodyReader` and, via `AsStream`, as `Request.Body`; the `InputFormatterContext` has real `ModelMetadata` (`EmptyModelMetadataProvider`) and a `ModelStateDictionary`. The reader is created per invocation for every variant.
`Hand_StreamToContentLengthPooledBuffer` = hand `TextInputFormatter` reading `Request.Body` into one Content-Length-sized pooled buffer (growing buffer when chunked). STJ = MVC's `SystemTextJsonInputFormatter` (reflection, and with `JsonSerializerContext`). `Shipped_ValidateJson_True/False` = the shipped formatter with `JsonSrcGenFormatterOptions.ValidateJson` explicitly on/off; the unsuffixed `Shipped_JsonSrcGenInputFormatter` uses default options.

The whole `ShippedFormatterRead` class (24/24 cases) ran in one MediumRun at the final head `d489b80c8323d2490a21c6b742fb77e34a271d5b` on the working-tree generator, 2026-11-30 07:20–07:39 local (clean `bin`/`obj`; uncontended rerun replacing a 06:19–06:38 attempt that overlapped another worker's benchmark). Contention was gated and sampled (0 of 55 samples saw another process; see "Machine contention"). Ratios compare each mean to the default shipped formatter in the same group, with propagated BDN 99.9% errors; the default row runs the same code as `Shipped_ValidateJson_False` and the two agree within 2%.

| Method | Payload / request CL | Mean ± error | Ratio vs default | Verdict | Allocated |
|---|---|---:|---:|---|---:|
| Shipped_JsonSrcGenInputFormatter | Small_1Item / False | 727.7 ns ± 4.91 ns | 1.00 | (baseline) | 776 B |
| Shipped_ValidateJson_True | Small_1Item / False | 885.3 ns ± 19.51 ns | 1.22 ± 0.03 | slower 22% | 776 B |
| Shipped_ValidateJson_False | Small_1Item / False | 739.3 ns ± 7.33 ns | 1.02 ± 0.01 | slower 2% | 776 B |
| Hand_StreamToContentLengthPooledBuffer | Small_1Item / False | 770.6 ns ± 10.18 ns | 1.06 ± 0.02 | slower 6% | 776 B |
| STJ_InputFormatter_Reflection | Small_1Item / False | 1,623.9 ns ± 34.91 ns | 2.23 ± 0.05 | slower 123% | 1072 B |
| STJ_InputFormatter_SourceGen | Small_1Item / False | 1,625.9 ns ± 27.36 ns | 2.23 ± 0.04 | slower 123% | 1072 B |
| Shipped_JsonSrcGenInputFormatter | Small_1Item / True | 799.4 ns ± 7.79 ns | 1.00 | (baseline) | 776 B |
| Shipped_ValidateJson_True | Small_1Item / True | 927.4 ns ± 13.44 ns | 1.16 ± 0.02 | slower 16% | 776 B |
| Shipped_ValidateJson_False | Small_1Item / True | 783.4 ns ± 10.75 ns | 0.98 ± 0.02 | faster 2% | 776 B |
| Hand_StreamToContentLengthPooledBuffer | Small_1Item / True | 709.5 ns ± 8.02 ns | 0.89 ± 0.01 | faster 11% | 776 B |
| STJ_InputFormatter_Reflection | Small_1Item / True | 1,578.2 ns ± 52.69 ns | 1.97 ± 0.07 | slower 97% | 1072 B |
| STJ_InputFormatter_SourceGen | Small_1Item / True | 1,545.7 ns ± 79.55 ns | 1.93 ± 0.10 | slower 93% | 1072 B |
| Shipped_JsonSrcGenInputFormatter | Large_1000Items / False | 206,220.3 ns ± 4,130.91 ns | 1.00 | (baseline) | 145248 B |
| Shipped_ValidateJson_True | Large_1000Items / False | 345,127.9 ns ± 2,215.55 ns | 1.67 ± 0.04 | slower 67% | 145248 B |
| Shipped_ValidateJson_False | Large_1000Items / False | 210,286.0 ns ± 2,337.58 ns | 1.02 ± 0.02 | no measurable difference | 145248 B |
| Hand_StreamToContentLengthPooledBuffer | Large_1000Items / False | 203,106.7 ns ± 6,431.36 ns | 0.98 ± 0.04 | no measurable difference | 145248 B |
| STJ_InputFormatter_Reflection | Large_1000Items / False | 516,080.9 ns ± 9,837.59 ns | 2.50 ± 0.07 | slower 150% | 146743 B |
| STJ_InputFormatter_SourceGen | Large_1000Items / False | 540,390.9 ns ± 24,550.48 ns | 2.62 ± 0.13 | slower 162% | 146743 B |
| Shipped_JsonSrcGenInputFormatter | Large_1000Items / True | 204,833.1 ns ± 3,889.13 ns | 1.00 | (baseline) | 145248 B |
| Shipped_ValidateJson_True | Large_1000Items / True | 341,432.0 ns ± 3,579.69 ns | 1.67 ± 0.04 | slower 67% | 145248 B |
| Shipped_ValidateJson_False | Large_1000Items / True | 203,418.5 ns ± 3,855.84 ns | 0.99 ± 0.03 | no measurable difference | 145248 B |
| Hand_StreamToContentLengthPooledBuffer | Large_1000Items / True | 195,768.7 ns ± 2,350.32 ns | 0.96 ± 0.02 | faster 4% | 145248 B |
| STJ_InputFormatter_Reflection | Large_1000Items / True | 519,413.3 ns ± 4,381.45 ns | 2.54 ± 0.05 | slower 154% | 146743 B |
| STJ_InputFormatter_SourceGen | Large_1000Items / True | 508,273.9 ns ± 6,554.65 ns | 2.48 ± 0.06 | slower 148% | 146743 B |

Raw: [results/Benchmarks.AspNetCore.ShippedFormatterRead-report-github.md](results/Benchmarks.AspNetCore.ShippedFormatterRead-report-github.md)

### ValidateJson cost (read path)
Both comparisons come from the same report (`results/Benchmarks.AspNetCore.ShippedFormatterRead-report-github.md`, final head `d489b80`, uncontended rerun). The **explicit** `ValidateJson=false` row is the like-for-like comparison; the default row runs the same code and now agrees with it within 2% (false/default 1.02 ± 0.01 / 0.98 ± 0.02 / 1.02 ± 0.02 / 0.99 ± 0.03). Ratios are ratios of means ± propagated BDN 99.9% error.

| Payload | request CL | default | ValidateJson=false | ValidateJson=true | true vs explicit false (ratio ± error; difference) | true vs default (ratio ± error) |
|---|---|---:|---:|---:|---:|---:|
| Small (~120 B) | no | 727.7 ns ± 4.91 ns | 739.3 ns ± 7.33 ns | 885.3 ns ± 19.51 ns | 1.20 ± 0.03; +146.0 ns | 1.22 ± 0.03 |
| Small (~120 B) | yes | 799.4 ns ± 7.79 ns | 783.4 ns ± 10.75 ns | 927.4 ns ± 13.44 ns | 1.18 ± 0.02; +144.0 ns | 1.16 ± 0.02 |
| Large (115,393 B) | no | 206,220.3 ns ± 4,130.91 ns | 210,286.0 ns ± 2,337.58 ns | 345,127.9 ns ± 2,215.55 ns | 1.64 ± 0.02; +134.8 µs | 1.67 ± 0.04 |
| Large (115,393 B) | yes | 204,833.1 ns ± 3,889.13 ns | 203,418.5 ns ± 3,855.84 ns | 341,432.0 ns ± 3,579.69 ns | 1.68 ± 0.04; +138.0 µs | 1.67 ± 0.04 |

Allocations are identical with and without validation (776 B / 145,248 B). Validation adds about 144-146 ns on Small and 135-138 µs on Large (about 1.2 ns/byte); the relative cost is 1.18-1.20x on Small and 1.64-1.68x on Large, consistent across the Content-Length and non-Content-Length rows. This run replaces a contended one, whose Large figures (1.69-2.00x) were inflated.

### Reading the table
* Shipped vs hand stream (compared against explicit `ValidateJson=false`, same code path as the default): hand/shipped 1.04 ± 0.02 / 0.91 ± 0.02 / 0.97 ± 0.03 / 0.96 ± 0.02 (Small no CL, Small CL, Large no CL, Large CL); against the default row 1.06 ± 0.02 / 0.89 ± 0.01 / 0.98 ± 0.04 / 0.96 ± 0.02. The hand variant is 3-9% faster in three groups and 4-6% slower on Small without Content-Length; all differences are under 80 ns on Small and under 8 µs on Large.
* STJ reflection takes (vs default shipped, then vs explicit `ValidateJson=false`; Small no CL, Small CL, Large no CL, Large CL) 2.23 ± 0.05 / 1.97 ± 0.07 / 2.50 ± 0.07 / 2.54 ± 0.05, then 2.20 ± 0.05 / 2.01 ± 0.07 / 2.45 ± 0.05 / 2.55 ± 0.05 as long; STJ source-gen takes 2.23 ± 0.04 / 1.93 ± 0.10 / 2.62 ± 0.13 / 2.48 ± 0.06, then 2.20 ± 0.04 / 1.97 ± 0.11 / 2.57 ± 0.12 / 2.50 ± 0.06. The two STJ variants are reported separately. Shipped allocates the same as hand and 28% less than either STJ variant on Small (776 B vs 1,072 B).
* The reviewer's claim (hand Stream/Content-Length buffer 253 vs 579 ns small, 183 vs 198 us large) is **not reproduced** once the real formatter and a real pipe are used.

### Completed-body fixture (zero-copy branch)
`ShippedFormatterReadCompleted` (whole class, separate invocation at HEAD, 02:35–02:40) presents the identical contiguous body to the generated formatter in two ways. Setup checks the parsed model and observes `ArrayPoolEventSource.BufferRented` outside timing: completed with data takes one read and **zero rents**; incomplete with data then an empty completed read takes two reads and **one rent**. This proves the zero-copy branch is exercised, not that transport reads normally reach it (Kestrel/`StreamPipeReader` do not report completion with data).

| Payload | Copy path | Zero-copy path | Ratio | Verdict | Allocated either way |
|---|---:|---:|---:|---|---:|
| Small (110 B) | 560.4 ± 9.3 ns | 501.5 ± 8.2 ns | 0.90 ± 0.02 | faster 10% | 232 B |
| Large (115,393 B) | 191.3 ± 3.9 µs | 186.6 ± 1.6 µs | 0.98 ± 0.02 | faster 2.5% (borderline) | 144,704 B |

Raw: [results/Benchmarks.AspNetCore.ShippedFormatterReadCompleted-report-github.md](results/Benchmarks.AspNetCore.ShippedFormatterReadCompleted-report-github.md)

## Write: real `JsonSrcGenOutputFormatter` before dropping Content-Length (MediumRun)

> **BDN cross-process numbers: large effects only.** One process per table, subject to the cross-process drift described under "How to read the numbers"; the in-process paired data above is primary for design decisions.

`Response.BodyWriter` is a real `Pipe` (64 KB pause threshold) drained by a reader task; `Response.Body` is a stream over the same writer.
`Hand_ToArray_BodyWriteAsync` = `ToJsonUtf8().ToArray()` + `Response.Body.WriteAsync` (with Content-Length); `Hand_PipeWrite_NoContentLength` = the prior writer minus the Content-Length header, matching the framing of the current formatter. The whole class (10 cases) was rerun in one MediumRun at `d489b80c8323d2490a21c6b742fb77e34a271d5b`, 2026-11-30 06:38–06:44 (Ratio = row mean / shipped mean with propagated BDN 99.9% error; the report's own Ratio/RatioSD columns are in the raw file).

| Method | Payload | Mean ± error | Ratio vs shipped | Verdict | Allocated |
|---|---|---:|---:|---|---:|
| Shipped_JsonSrcGenOutputFormatter | Small_1Item | 1.70 µs ± 77.0 ns | 1.00 | (baseline) | - |
| Hand_ToArray_BodyWriteAsync | Small_1Item | 1.60 µs ± 26.9 ns | 0.94 ± 0.05 | faster 6% | 136 B |
| Hand_PipeWrite_NoContentLength | Small_1Item | 1.67 µs ± 62.9 ns | 0.98 ± 0.06 | no measurable difference | - |
| STJ_OutputFormatter_Reflection | Small_1Item | 1.99 µs ± 28.3 ns | 1.17 ± 0.06 | slower 17% | 136 B |
| STJ_OutputFormatter_SourceGen | Small_1Item | 1.93 µs ± 50.6 ns | 1.14 ± 0.06 | slower 14% | - |
| Shipped_JsonSrcGenOutputFormatter | Large_1000Items | 240.0 µs ± 11.32 µs | 1.00 | (baseline) | 120 B |
| Hand_ToArray_BodyWriteAsync | Large_1000Items | 325.4 µs ± 13.53 µs | 1.36 ± 0.09 | slower 36% | 115759 B |
| Hand_PipeWrite_NoContentLength | Large_1000Items | 249.8 µs ± 10.83 µs | 1.04 ± 0.07 | no measurable difference | 120 B |
| STJ_OutputFormatter_Reflection | Large_1000Items | 314.9 µs ± 12.40 µs | 1.31 ± 0.08 | slower 31% | 455 B |
| STJ_OutputFormatter_SourceGen | Large_1000Items | 330.1 µs ± 9.81 µs | 1.38 ± 0.08 | slower 38% | 508 B |

Raw: [results/Benchmarks.AspNetCore.ShippedFormatterWrite-report-github.md](results/Benchmarks.AspNetCore.ShippedFormatterWrite-report-github.md)

* Reviewer's "ToArray wins on small (209 vs 272 ns)" is **not reproduced** through the formatter: shipped 1.70 µs ± 77.0 ns vs ToArray 1.60 µs ± 26.9 ns (ratio 0.94 ± 0.05, faster 6%; a few percent at most) because `OutputFormatter.WriteAsync` framework work (~1.6 us) dominates.
* Large: ToArray takes 1.36 ± 0.09 of the shipped time (240.0 µs ± 11.32 µs vs 325.4 µs ± 13.53 µs) and allocates 115,759 B (LOH copy) vs 120 B. STJ output formatter takes Small 1.17 ± 0.06 (reflection) / 1.14 ± 0.06 (source-gen) and Large 1.31 ± 0.08 / 1.38 ± 0.08 of the shipped time.
* Omitting Content-Length costs nothing in this micro suite (`Hand_PipeWrite_NoContentLength` vs shipped: Small 0.98 ± 0.06, Large 1.04 ± 0.07, no measurable difference), see Kestrel for why it matters.

## Kestrel: real server end-to-end (MediumRun, one invocation at the final head)

> **BDN cross-process numbers: large effects only.** One process per table, subject to the cross-process drift described under "How to read the numbers"; the in-process paired data above is primary for design decisions.

> Per-process BDN numbers: subject to the cross-process drift described under "How to read the numbers". Only the large effects (Large chunked 0.69/0.71; the hand ToArray/Content-Length controls on Large) are supported by this table; for small and medium ratios use the [paired in-process run](#paired-in-process-kestrel-abc-primary-end-to-end-evidence).

Real Kestrel (`UseKestrel`, `Listen(127.0.0.1:0)`, HTTP/1.1 only), `[ApiController]` echo of `Item` / `List<Item>`, one shared `HttpClient` (`SocketsHttpHandler`, keep-alive, HTTP/1.1 exact). `Chunked` = request sent with `Transfer-Encoding: chunked` (no Content-Length), which exercises the shipped formatter's unknown-length path.
Hosts: `STJ_Reflection` (MVC default, baseline), `STJ_SourceGen` (`JsonOptions` resolver = source-gen context), `JsonSrcGen_Shipped` (`AddJsonSrcGen()`), plus hand-written variants registered first in MVC's lists to settle the read/write strategy on the real server:
`Hand_Read_Hand_Write` (Stream->Content-Length buffer / ToArray+Body.WriteAsync), `Hand_Read_Shipped_Write`, `Shipped_Read_Hand_Write`, `Shipped_Read_PipeWrite_WithContentLength` (control: previous response framing), `Shipped_Read_PipeWrite_NoContentLength` (same framing as the current generated writer), `Shipped_Read_ToArrayWrite_NoContentLength`.

**All 36 cases (9 hosts x 2 payloads x 2 request framings) ran in ONE BenchmarkDotNet invocation of the whole `Kestrel` class against the final PR head `d489b80c8323d2490a21c6b742fb77e34a271d5b` (working-tree generator, clean `bin`/`obj`), 2026-11-30 07:02–07:20 local (uncontended rerun; replaces the earlier 06:00–06:19 attempt, which overlapped another worker's benchmark).** Ratio = row mean / `STJ_Reflection` mean in the same payload/framing group, with ± = propagated BDN 99.9% errors; where the interval contains 1 the verdict is "no measurable difference". No other benchmark process was seen (0 of 53 samples, see "Machine contention"); Small rows and Large-fixed rows still have wide intervals.

| Host / variant | Payload / Chunked | Mean ± error | Ratio vs STJ_Reflection | Verdict | Allocated |
|---|---|---:|---:|---|---:|
| STJ_Reflection | Small_1Item / False | 126.7 μs ± 12.75 μs | 1.00 | (baseline) | 7.35 KB |
| STJ_SourceGen | Small_1Item / False | 132.0 μs ± 13.77 μs | 1.04 ± 0.15 | no measurable difference | 7.35 KB |
| JsonSrcGen_Shipped | Small_1Item / False | 115.9 μs ± 9.93 μs | 0.91 ± 0.12 | no measurable difference | 6.92 KB |
| Hand_Read_Hand_Write | Small_1Item / False | 110.0 μs ± 5.37 μs | 0.87 ± 0.10 | faster 13% | 7.11 KB |
| Hand_Read_Shipped_Write | Small_1Item / False | 115.0 μs ± 8.11 μs | 0.91 ± 0.11 | no measurable difference | 6.92 KB |
| Shipped_Read_Hand_Write | Small_1Item / False | 106.3 μs ± 4.39 μs | 0.84 ± 0.09 | faster 16% | 7.11 KB |
| Shipped_Read_PipeWrite_WithContentLength | Small_1Item / False | 107.6 μs ± 3.77 μs | 0.85 ± 0.09 | faster 15% | 6.99 KB |
| Shipped_Read_PipeWrite_NoContentLength | Small_1Item / False | 119.7 μs ± 11.56 μs | 0.94 ± 0.13 | no measurable difference | 6.92 KB |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item / False | 108.5 μs ± 5.58 μs | 0.86 ± 0.10 | faster 14% | 7.05 KB |
| STJ_Reflection | Small_1Item / True | 135.4 μs ± 13.97 μs | 1.00 | (baseline) | 8.48 KB |
| STJ_SourceGen | Small_1Item / True | 134.9 μs ± 12.26 μs | 1.00 ± 0.14 | no measurable difference | 8.46 KB |
| JsonSrcGen_Shipped | Small_1Item / True | 114.6 μs ± 5.29 μs | 0.85 ± 0.10 | faster 15% | 8.04 KB |
| Hand_Read_Hand_Write | Small_1Item / True | 116.7 μs ± 9.28 μs | 0.86 ± 0.11 | faster 14% | 8.24 KB |
| Hand_Read_Shipped_Write | Small_1Item / True | 120.2 μs ± 10.39 μs | 0.89 ± 0.12 | no measurable difference | 8.04 KB |
| Shipped_Read_Hand_Write | Small_1Item / True | 112.8 μs ± 8.46 μs | 0.83 ± 0.11 | faster 17% | 8.23 KB |
| Shipped_Read_PipeWrite_WithContentLength | Small_1Item / True | 113.3 μs ± 8.19 μs | 0.84 ± 0.11 | faster 16% | 8.1 KB |
| Shipped_Read_PipeWrite_NoContentLength | Small_1Item / True | 120.4 μs ± 10.07 μs | 0.89 ± 0.12 | no measurable difference | 8.04 KB |
| Shipped_Read_ToArrayWrite_NoContentLength | Small_1Item / True | 115.4 μs ± 9.04 μs | 0.85 ± 0.11 | faster 15% | 8.18 KB |
| STJ_Reflection | Large_1000Items / False | 1,562.3 μs ± 131.56 μs | 1.00 | (baseline) | 377.93 KB |
| STJ_SourceGen | Large_1000Items / False | 1,450.6 μs ± 78.95 μs | 0.93 ± 0.09 | no measurable difference | 377.98 KB |
| JsonSrcGen_Shipped | Large_1000Items / False | 1,396.4 μs ± 301.20 μs | 0.89 ± 0.21 | no measurable difference | 375.79 KB |
| Hand_Read_Hand_Write | Large_1000Items / False | 3,234.7 μs ± 639.56 μs | 2.07 ± 0.44 | slower 107% | 489.12 KB |
| Hand_Read_Shipped_Write | Large_1000Items / False | 1,154.6 μs ± 109.31 μs | 0.74 ± 0.09 | faster 26% | 375.71 KB |
| Shipped_Read_Hand_Write | Large_1000Items / False | 2,778.1 μs ± 387.13 μs | 1.78 ± 0.29 | slower 78% | 489.23 KB |
| Shipped_Read_PipeWrite_WithContentLength | Large_1000Items / False | 2,664.7 μs ± 444.58 μs | 1.71 ± 0.32 | slower 71% | 376.02 KB |
| Shipped_Read_PipeWrite_NoContentLength | Large_1000Items / False | 1,324.0 μs ± 312.14 μs | 0.85 ± 0.21 | no measurable difference | 375.95 KB |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items / False | 1,703.8 μs ± 399.47 μs | 1.09 ± 0.27 | no measurable difference | 488.83 KB |
| STJ_Reflection | Large_1000Items / True | 1,384.6 μs ± 35.42 μs | 1.00 | (baseline) | 382.33 KB |
| STJ_SourceGen | Large_1000Items / True | 1,347.7 μs ± 24.71 μs | 0.97 ± 0.03 | no measurable difference | 382.21 KB |
| JsonSrcGen_Shipped | Large_1000Items / True | 960.3 μs ± 37.83 μs | 0.69 ± 0.03 | faster 31% | 379.29 KB |
| Hand_Read_Hand_Write | Large_1000Items / True | 1,748.7 μs ± 185.85 μs | 1.26 ± 0.14 | slower 26% | 491.22 KB |
| Hand_Read_Shipped_Write | Large_1000Items / True | 952.4 μs ± 30.01 μs | 0.69 ± 0.03 | faster 31% | 379.58 KB |
| Shipped_Read_Hand_Write | Large_1000Items / True | 1,465.6 μs ± 159.51 μs | 1.06 ± 0.12 | no measurable difference | 491.12 KB |
| Shipped_Read_PipeWrite_WithContentLength | Large_1000Items / True | 1,447.4 μs ± 177.01 μs | 1.05 ± 0.13 | no measurable difference | 378.24 KB |
| Shipped_Read_PipeWrite_NoContentLength | Large_1000Items / True | 923.4 μs ± 34.44 μs | 0.67 ± 0.03 | faster 33% | 378.91 KB |
| Shipped_Read_ToArrayWrite_NoContentLength | Large_1000Items / True | 978.0 μs ± 39.42 μs | 0.71 ± 0.03 | faster 29% | 492.53 KB |

Raw: [results/Benchmarks.AspNetCore.Kestrel-report-github.md](results/Benchmarks.AspNetCore.Kestrel-report-github.md) (BDN's own Ratio/RatioSD columns are included there).

### What this table shows
* **Large:** shipped vs STJ reflection, chunked request 0.69 ± 0.03 (faster 31%) and vs STJ source-gen 0.71 ± 0.03 (faster 29%). With a fixed-length request the shipped row is 0.89 ± 0.21 vs reflection and 0.96 ± 0.21 vs source-gen: no measurable difference (the shipped row has a StdDev of 432 µs, 31% of its mean, i.e. the case is multimodal).
* **Small:** shipped vs reflection: fixed 0.91 ± 0.12 (no measurable difference), chunked 0.85 ± 0.10 (faster 15%); vs source-gen: fixed 0.88 ± 0.12 (faster 12%, the interval 0.76-1.00 only just excludes 1), chunked 0.85 ± 0.09 (faster 15%). STJ source-gen vs reflection: Small fixed 1.04 ± 0.15; Small chunked 1.00 ± 0.14; Large fixed 0.93 ± 0.09; Large chunked 0.97 ± 0.03 (no measurable difference in all four).
* **Response Content-Length control** (`Shipped_Read_PipeWrite_WithContentLength` vs the same pipe write without the header; ratio of means ± error): Small fixed 0.90 ± 0.09 (faster 10%, only just outside the error), Small chunked 0.94 ± 0.10 (no measurable difference), Large fixed 2.01 ± 0.58 (slower 101%), Large chunked 1.57 ± 0.20 (slower 57%). Vs reflection the with-header control is 0.87 ± 0.12 / 0.85 ± 0.14 / 1.73 ± 0.46 / 1.05 ± 0.18 and the no-header variant 0.96 ± 0.18 / 0.91 ± 0.16 / 0.86 ± 0.32 / 0.67 ± 0.04. The with-header control is slower on Large in both framings (the reason the formatter does not set the header, below); no header effect on Small survives the error bars.
* **ToArray writers** (`Hand_Read_Hand_Write` / `Shipped_Read_Hand_Write`, which set Content-Length) allocate ≈ 489-493 KB vs ≈ 376-379 KB for the pipe write on Large (+29%); vs reflection: Small fixed 0.88 ± 0.13 / 0.85 ± 0.12; Small chunked 0.88 ± 0.15 / 0.85 ± 0.14; Large fixed 2.10 ± 0.66 / 1.80 ± 0.42 (slower); Large chunked 1.26 ± 0.20 / 1.06 ± 0.17. The no-header ToArray control (`Shipped_Read_ToArrayWrite_NoContentLength`: Large fixed 1.11 ± 0.40, chunked 0.71 ± 0.05) is in the same range as the no-header pipe write apart from its extra allocation.
* Small-host rows have StdDev of 5-20% of the mean; differences between the hand/shipped variants on Small (e.g. 106-120 µs) are within error and should not be ranked. Large with a fixed-length request has several rows with errors of 100-650 µs.

Absolute numbers on this laptop drift between sessions; compare rows only within this one table.

The optional stopwatch probe below (older run, **before the zero-copy read path**; not rerun) used large, fixed-length requests. Each pass measured 1,000 round trips after 300 warm-ups (milliseconds):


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

> **BDN cross-process numbers: large effects only.** One process per table, subject to the cross-process drift described under "How to read the numbers"; the in-process paired data above is primary for design decisions.

These formatter-selection numbers are cross-process BDN (measured 2026-11-28, not re-measured in-process): only the large effects (about 1.2x or more) are supported.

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

> **BDN cross-process numbers: large effects only.** One process per table, subject to the cross-process drift described under "How to read the numbers"; the in-process paired data above is primary for design decisions.

These dispatch numbers are cross-process BDN (2026-11-28, one process per N, not re-measured in-process): only large effects are supported; the few-ns if-chain vs `FrozenDictionary` differences at small N are below that limit.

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

1. **Read strategy: keep.** Primary (in-process paired, end to end): the hand `Request.Body` reader vs the shipped reader is 1.001–1.005 sequential in all four configurations (no measurable difference). BDN, large effects only: in the Read report at the final head (`d489b80`, uncontended rerun), against explicit `ValidateJson=false` (same path as the default), hand stream / shipped is 1.04 ± 0.02 / 0.91 ± 0.02 / 0.97 ± 0.03 / 0.96 ± 0.02 (Small no CL, Small CL, Large no CL, Large CL): the hand variant is 3-9% faster in three of the four groups (about 7 µs on Large, about 70 ns on Small with Content-Length) and 4% slower on Small without Content-Length (about 31 ns). Those are small absolute differences that do not change the choice; the default-options row now agrees with `ValidateJson=false` (false/default 1.02 / 0.98 / 1.02 / 0.99).
2. **Write strategy: keep the pipe write and leave the response length unset.** Primary (in-process paired): setting the response Content-Length is at most 1.5–3.5% faster sequentially on Large and about 11% slower in throughput with 64 clients (C_CL/C 0.887–0.889); no difference on Small. Older BDN/probe evidence follows. The historical writer micro suite showed why the pipe write is preferable to `ToArray` + `Body.WriteAsync`: it avoided a 116 KB LOH copy on large responses and tied on small ones. On Windows loopback, setting the response `Content-Length` caused long stalls for large responses with a fixed-length request; omitting it showed no measurable cost for small responses in the original run. The current formatter matches the no-header control on large bodies in the final-head Kestrel run (`JsonSrcGen_Shipped` vs `Shipped_Read_PipeWrite_NoContentLength`: 1.396 vs 1.324 ms fixed-length and 0.960 vs 0.923 ms chunked; the with-header control took 2.665 ms and 1.447 ms). Keep framing server-owned for all sizes; no cutoff has been measured.
3. **Small payloads on a real server:** compare the Kestrel results with their measured spread; small changes seen in the micro suites need not be visible in a complete HTTP round trip.
4. **Single formatter vs per-type formatters:** a tie at N=1 or when the type is first (selection ~250 ns input / ~510-580 ns output either way); the single formatter wins by 1.2x at N=8/last and by 1.8x (input) / 2.3x (output) at N=32/last. For dispatch alone, an if-chain/per-type scan is a few ns faster than `FrozenDictionary` for N<=16, the dictionary wins from N~32 up.
5. **Housekeeping:** superseded suites (hand-written BodyRead, ResponseWrite, TestServer EndToEnd) and their reports were removed; the hand-written candidates remain in [Harness.cs](Harness.cs) only as comparison variants.
