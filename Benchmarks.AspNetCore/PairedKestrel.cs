using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using JsonSrcGen;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Benchmarks.AspNetCore
{
    // In-process interleaved Kestrel comparison. Real Kestrel hosts (HTTP/1.1, 127.0.0.1) live in ONE process (select with --hosts):
    //   A  = AddControllers() default System.Text.Json reflection
    //   A2 = identical second STJ-reflection host (A/A noise floor)
    //   B  = STJ source-generated context
    //   C  = AddJsonSrcGen()
    // Design alternatives (all built on the shipped C unless stated):
    //   C_CL       = shipped read + hand-written pipe writer that sets the response Content-Length (Shipped_Read_PipeWrite_WithContentLength)
    //   C_PIPE     = the SAME hand-written pipe writer as C_CL but WITHOUT Content-Length (HandPipeOutputFormatter(false)); C_CL/C_PIPE isolates the header
    //   C_HANDREAD = hand-written Request.Body-into-Content-Length-buffer reader + shipped write (Hand_Read_Shipped_Write)
    //   C_VJ       = AddJsonSrcGen(o => o.ValidateJson = true)
    // Each round runs one short batch per host in a random order, so slow drift (thermal, other processes, GC state) hits all hosts alike
    // and the per-round ratio against A cancels it. Usage:
    //   --paired-kestrel --mode seq|conc --seed N [--rounds 41] [--batch-ms 50] [--slice-ms 200] [--clients 64] [--affinity 0xFF] [--hosts A,A2,B,C,C_CL,C_PIPE,C_HANDREAD,C_VJ] [--gc-per-batch] --out dir
    //   --gc-per-batch forces GC.Collect + WaitForPendingFinalizers before EVERY host batch (default: once per round, before the shuffled batches).
    //   Server GC: set DOTNET_gcServer=1. Every CSV row also records the process-wide GC collection counts (gen0/1/2) during that batch.
    //   --paired-report dir      (aggregates every CSV in dir into markdown tables)
    public static class PairedKestrel
    {
        static readonly string[] AllHosts = { "A", "A2", "B", "C", "C_CL", "C_PIPE", "C_HANDREAD", "C_VJ" };
        static string[] HostNames;

        sealed class Host { public string Name; public WebApplication App; public Uri Address; public HttpClient Client; }

        static string Arg(string[] a, string name, string def)
        {
            int i = Array.IndexOf(a, name);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
        }

        public static async Task Run(string[] args)
        {
            string mode = Arg(args, "--mode", "seq");
            int seed = int.Parse(Arg(args, "--seed", "1"));
            int rounds = int.Parse(Arg(args, "--rounds", "41"));
            int batchMs = int.Parse(Arg(args, "--batch-ms", "50"));
            int sliceMs = int.Parse(Arg(args, "--slice-ms", "200"));
            int clients = int.Parse(Arg(args, "--clients", "64"));
            string affinity = Arg(args, "--affinity", "");
            HostNames = Arg(args, "--hosts", "A,A2,B,C").Split(',');
            bool gcPerBatch = args.Contains("--gc-per-batch");
            string outDir = Arg(args, "--out", "results/paired-kestrel");
            Directory.CreateDirectory(outDir);
            if (affinity.Length > 0 && (OperatingSystem.IsWindows() || OperatingSystem.IsLinux()))
                Process.GetCurrentProcess().ProcessorAffinity = (IntPtr)Convert.ToInt64(affinity.Replace("0x", ""), 16);
            Console.WriteLine($"paired-kestrel mode={mode} seed={seed} rounds={rounds} batchMs={batchMs} sliceMs={sliceMs} clients={clients} affinity={(OperatingSystem.IsWindows() || OperatingSystem.IsLinux() ? Process.GetCurrentProcess().ProcessorAffinity.ToString() : "n/a")} gc={(System.Runtime.GCSettings.IsServerGC ? "server" : "workstation")} gcPerBatch={gcPerBatch} hosts={string.Join(",", HostNames)}");

            var hosts = new List<Host>();
            foreach (var name in HostNames)
                hosts.Add(name switch
                {
                    "A" or "A2" => await Start(name, _ => { }),
                    "B" => await Start(name, mvc => mvc.AddJsonOptions(o => o.JsonSerializerOptions.TypeInfoResolver = MvcStjContext.Default)),
                    "C" => await Start(name, mvc => mvc.AddJsonSrcGen()),
                    "C_VJ" => await Start(name, mvc => mvc.AddJsonSrcGen(o => o.ValidateJson = true)),
                    "C_CL" => await Start(name, mvc =>
                    {
                        mvc.AddJsonSrcGen();
                        mvc.Services.Configure<MvcOptions>(o => o.OutputFormatters.Insert(0, new HandPipeOutputFormatter(true)));
                    }),
                    "C_PIPE" => await Start(name, mvc =>
                    {
                        mvc.AddJsonSrcGen();
                        mvc.Services.Configure<MvcOptions>(o => o.OutputFormatters.Insert(0, new HandPipeOutputFormatter(false)));
                    }),
                    "C_HANDREAD" => await Start(name, mvc =>
                    {
                        mvc.AddJsonSrcGen();
                        mvc.Services.Configure<MvcOptions>(o => o.InputFormatters.Insert(0, new HandStreamInputFormatter()));
                    }),
                    _ => throw new ArgumentException("unknown host " + name),
                });
            if (!HostNames.Contains("A") || !HostNames.Contains("C")) throw new ArgumentException("--hosts must include A and C");

            var csv = new StringBuilder("mode,seed,payload,chunked,round,order,host,count,elapsed_ms,value,gc0,gc1,gc2\n");
            foreach (var payload in new[] { PayloadSize.Small_1Item, PayloadSize.Large_1000Items })
            foreach (var chunked in new[] { false, true })
            {
                string path = Bodies.IsLarge(payload) ? "/echo/items" : "/echo/item";
                byte[] body = Bodies.RequestBytes(payload);
                await Verify(hosts, payload, chunked, path, body);
                // Warmup: ~1 s per host (more for concurrent so pools, JIT tiering and OSR settle).
                foreach (var h in hosts)
                {
                    if (mode == "seq") await SeqBatch(h, path, body, chunked, 1000);
                    else await ConcSlice(h, path, body, chunked, 1000, clients);
                }
                string cfg = $"{payload}/{(chunked ? "chunked" : "fixed")}";
                var rng = new Random(unchecked(seed * 7919 + (int)payload * 31 + (chunked ? 1 : 0)));
                var perHost = HostNames.ToDictionary(n => n, _ => new List<double>());
                for (int r = 0; r < rounds; r++)
                {
                    var order = hosts.OrderBy(_ => rng.Next()).ToList();
                    if (!gcPerBatch) { GC.Collect(); GC.WaitForPendingFinalizers(); }
                    int pos = 0;
                    foreach (var h in order)
                    {
                        if (gcPerBatch) { GC.Collect(); GC.WaitForPendingFinalizers(); }
                        int g0 = GC.CollectionCount(0), g1 = GC.CollectionCount(1), g2 = GC.CollectionCount(2);
                        (int n, double ms) = mode == "seq"
                            ? await SeqBatch(h, path, body, chunked, batchMs)
                            : await ConcSlice(h, path, body, chunked, sliceMs, clients);
                        double v = mode == "seq" ? ms / n : n / (ms / 1000.0); // mean latency ms, or requests/s
                        csv.AppendLine(string.Join(",", mode, seed, payload, chunked ? "chunked" : "fixed", r, pos++, h.Name, n, ms.ToString("F4"), v.ToString("F5"), GC.CollectionCount(0) - g0, GC.CollectionCount(1) - g1, GC.CollectionCount(2) - g2));
                        perHost[h.Name].Add(v);
                    }
                }
                Console.WriteLine($"  {cfg}: medians " + string.Join("  ", HostNames.Select(n => n + "=" + Median(perHost[n]).ToString("G4"))));
            }
            File.WriteAllText(Path.Combine(outDir, $"{mode}-seed{seed}.csv"), csv.ToString());
            foreach (var h in hosts) { h.Client.Dispose(); await h.App.DisposeAsync(); }
        }

        static async Task<Host> Start(string name, Action<IMvcBuilder> configureMvc)
        {
            var builder = WebApplication.CreateBuilder();
            builder.WebHost.UseKestrel(o => o.Listen(IPAddress.Loopback, 0, l => l.Protocols = HttpProtocols.Http1));
            builder.Logging.ClearProviders();
            configureMvc(builder.Services.AddControllers().AddApplicationPart(typeof(EchoController).Assembly));
            var app = builder.Build();
            app.MapControllers();
            await app.StartAsync();
            var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>().Addresses.First();
            var client = new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromHours(1), UseProxy = false, MaxConnectionsPerServer = int.MaxValue })
            {
                DefaultRequestVersion = HttpVersion.Version11,
                DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact,
            };
            return new Host { Name = name, App = app, Address = new Uri(address), Client = client };
        }

        static HttpContent Content(byte[] body, bool chunked)
        {
            if (chunked) return new UnknownLengthContent(body);
            var c = new ByteArrayContent(body);
            c.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            return c;
        }

        static async Task<byte[]> Post(Host h, string path, byte[] body, bool chunked)
        {
            using var content = Content(body, chunked);
            using var response = await h.Client.PostAsync(new Uri(h.Address, path), content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }

        static async Task Verify(List<Host> hosts, PayloadSize payload, bool chunked, string path, byte[] body)
        {
            foreach (var h in hosts)
            {
                var bytes = await Post(h, path, body, chunked);
                Bodies.AssertOutput(payload, bytes, h.Name);
                bool pascal = Encoding.UTF8.GetString(bytes).Contains("\"Id\":");
                if (pascal != h.Name.StartsWith("C")) throw new InvalidOperationException(h.Name + ": wrong serializer wrote the response (casing check).");
            }
            // Only the JsonSrcGen input formatter produces this model-state message.
            foreach (var h in hosts)
            {
                using var bad = new StringContent("{\"Id\": oops", Encoding.UTF8, "application/json");
                using var r = await h.Client.PostAsync(new Uri(h.Address, "/echo/item"), bad);
                var t = await r.Content.ReadAsStringAsync();
                bool jsg = t.Contains("The JSON request body is invalid.");
                bool expectJsg = h.Name == "C" || h.Name == "C_CL" || h.Name == "C_PIPE" || h.Name == "C_VJ"; // C_HANDREAD replaces the input formatter
                if (h.Name == "C_HANDREAD") continue;
                if (jsg != expectJsg || (expectJsg && (int)r.StatusCode != 400)) throw new InvalidOperationException(h.Name + ": input formatter identity check failed: " + (int)r.StatusCode + " " + t);
            }
            var o = hosts.First(x => x.Name == "C").App.Services.GetRequiredService<IOptions<MvcOptions>>().Value;
            int ii = o.InputFormatters.ToList().FindIndex(x => x is JsonSrcGenInputFormatter), ij = o.InputFormatters.ToList().FindIndex(x => x is SystemTextJsonInputFormatter);
            int oi = o.OutputFormatters.ToList().FindIndex(x => x is JsonSrcGenOutputFormatter), oj = o.OutputFormatters.ToList().FindIndex(x => x is SystemTextJsonOutputFormatter);
            if (ii < 0 || oi < 0 || ii > ij || oi > oj)
                throw new InvalidOperationException("C is not using the JsonSrcGen formatters first.");
            // Design alternatives: the hand-written formatters must be first (and called), and C_CL must really set Content-Length.
            Host Get(string n) => hosts.FirstOrDefault(x => x.Name == n);
            foreach (var (n, inT, outT) in new[] { ("C_CL", typeof(JsonSrcGenInputFormatter), typeof(HandPipeOutputFormatter)), ("C_PIPE", typeof(JsonSrcGenInputFormatter), typeof(HandPipeOutputFormatter)), ("C_HANDREAD", typeof(HandStreamInputFormatter), typeof(JsonSrcGenOutputFormatter)) })
            {
                var h = Get(n); if (h == null) continue;
                var mo = h.App.Services.GetRequiredService<IOptions<MvcOptions>>().Value;
                var ins = mo.InputFormatters.Select(x => x.GetType()).ToList(); var outs = mo.OutputFormatters.Select(x => x.GetType()).ToList();
                if (ins.IndexOf(inT) < 0 || ins.IndexOf(inT) > ins.IndexOf(typeof(SystemTextJsonInputFormatter)) || outs.IndexOf(outT) < 0 || outs.IndexOf(outT) > outs.IndexOf(typeof(SystemTextJsonOutputFormatter)))
                    throw new InvalidOperationException(n + ": first formatters are not the expected ones.");
            }
            foreach (var h in hosts)
            {
                using var content = Content(body, chunked);
                using var resp = await h.Client.SendAsync(new HttpRequestMessage(HttpMethod.Post, new Uri(h.Address, path)) { Content = content }, HttpCompletionOption.ResponseHeadersRead);
                bool hasCl = resp.Content.Headers.ContentLength.HasValue && resp.Headers.TransferEncodingChunked != true;
                if (h.Name == "C_CL" && !hasCl) throw new InvalidOperationException("C_CL did not set Content-Length.");
                if (h.Name == "C_PIPE" && hasCl) throw new InvalidOperationException("C_PIPE unexpectedly set Content-Length.");
                Console.WriteLine($"    {h.Name}: response Content-Length header {(hasCl ? "present" : "absent (chunked)")}");
            }
            if (Get("C_HANDREAD") != null)
            {
                long before = HandStreamInputFormatter.Calls;
                await Post(Get("C_HANDREAD"), path, body, chunked);
                if (HandStreamInputFormatter.Calls - before != 1) throw new InvalidOperationException("C_HANDREAD hand reader was not called.");
            }
        }

        static async Task<(int, double)> SeqBatch(Host h, string path, byte[] body, bool chunked, int ms)
        {
            long ticks = (long)(ms / 1000.0 * Stopwatch.Frequency);
            long start = Stopwatch.GetTimestamp();
            int n = 0;
            while (Stopwatch.GetTimestamp() - start < ticks) { await Post(h, path, body, chunked); n++; }
            return (n, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        }

        static async Task<(int, double)> ConcSlice(Host h, string path, byte[] body, bool chunked, int ms, int clients)
        {
            long start = Stopwatch.GetTimestamp();
            long end = start + (long)(ms / 1000.0 * Stopwatch.Frequency);
            int total = 0;
            var tasks = new Task[clients];
            for (int i = 0; i < clients; i++)
                tasks[i] = Task.Run(async () =>
                {
                    int n = 0;
                    while (Stopwatch.GetTimestamp() < end) { await Post(h, path, body, chunked); if (Stopwatch.GetTimestamp() <= end) n++; }
                    Interlocked.Add(ref total, n);
                });
            await Task.WhenAll(tasks);
            return (total, ms); // completions inside the fixed window
        }

        static double Median(List<double> v) => Pct(v, 50);
        static double Pct(List<double> v, double p)
        {
            var s = v.OrderBy(x => x).ToList();
            double pos = (s.Count - 1) * p / 100.0; int lo = (int)Math.Floor(pos), hi = (int)Math.Ceiling(pos);
            return s[lo] + (s[hi] - s[lo]) * (pos - lo);
        }

        // ---- Report: per (mode, payload, variant): median per-round ratio vs A and vs C, pooled IQR and min..max over all rounds,
        //      and the range of the per-seed medians. A2/A is the A/A noise floor. Also GC collections per 1000 requests. ----
        public static void Report(string dir)
        {
            var rows = new List<(string mode, int seed, string payload, string variant, int round, string host, double v, int n, int g0, int g1, int g2)>();
            foreach (var f in Directory.GetFiles(dir, "*.csv"))
                foreach (var line in File.ReadLines(f).Skip(1))
                {
                    var p = line.Split(',');
                    var ci = System.Globalization.CultureInfo.InvariantCulture;
                    rows.Add((p[0], int.Parse(p[1]), p[2], p[3], int.Parse(p[4]), p[6], double.Parse(p[9], ci), int.Parse(p[7]),
                        p.Length > 10 ? int.Parse(p[10]) : -1, p.Length > 11 ? int.Parse(p[11]) : -1, p.Length > 12 ? int.Parse(p[12]) : -1));
                }
            var sb = new StringBuilder();
            string[] order = { "A", "A2", "B", "C", "C_PIPE", "C_CL", "C_HANDREAD", "C_VJ" };
            foreach (var mode in new[] { "seq", "conc" })
            {
                var m = rows.Where(r => r.mode == mode).ToList();
                if (m.Count == 0) continue;
                int nSeeds = m.Select(r => r.seed).Distinct().Count();
                sb.AppendLine(mode == "seq"
                    ? "### Sequential (mean latency per ~50 ms batch; ratio = host / base, <1 means faster than base)\n"
                    : "### Concurrent, 64 clients (requests completed per fixed slice; ratio = host / base, >1 means more throughput than base)\n");
                sb.AppendLine($"Pooled over {nSeeds} seed(s) x rounds. 'IQR' = p25..p75 of per-round ratios; 'seed medians' = min..max of the per-seed median ratios.\n");
                sb.AppendLine("| Payload | Request | Host | vs | Median ratio | IQR | min..max | seed medians |");
                sb.AppendLine("|---|---|---|---|---|---|---|---|");
                var hostsPresent = order.Where(h => m.Any(r => r.host == h)).ToList();
                foreach (var g in m.GroupBy(r => (r.payload, r.variant)).OrderBy(g => g.Key.payload).ThenBy(g => g.Key.variant))
                {
                    foreach (var host in hostsPresent)
                    foreach (var bas in new[] { "A", "C", "C_PIPE" })
                    {
                        if (host == bas || (bas == "C" && host == "A2")) continue;
                        if (bas == "C_PIPE" && (host != "C_CL" || !hostsPresent.Contains("C_PIPE"))) continue; // C_CL/C_PIPE isolates the Content-Length header
                        if (bas != "A" && !hostsPresent.Contains(bas)) continue;
                        List<double> Ratios(IEnumerable<(string mode, int seed, string payload, string variant, int round, string host, double v, int n, int g0, int g1, int g2)> sel) =>
                            sel.GroupBy(r => (r.seed, r.round)).Select(rr => rr.First(r => r.host == host).v / rr.First(r => r.host == bas).v).ToList();
                        var all = Ratios(g);
                        var perSeed = g.Select(r => r.seed).Distinct().Select(s => Pct(Ratios(g.Where(r => r.seed == s)), 50)).ToList();
                        sb.AppendLine($"| {g.Key.payload} | {g.Key.variant} | {host} | {bas} | {Pct(all, 50):F3} | {Pct(all, 25):F3}..{Pct(all, 75):F3} | {all.Min():F3}..{all.Max():F3} | {perSeed.Min():F3}..{perSeed.Max():F3} |");
                    }
                }
                sb.AppendLine();
                sb.AppendLine("Absolute medians per host (" + (mode == "seq" ? "mean ms/request" : "requests/s") + ") and GC collections per 1000 requests (gen0/gen1/gen2, process-wide):\n");
                sb.AppendLine("| Payload | Request | " + string.Join(" | ", hostsPresent) + " |");
                sb.AppendLine("|---|---|" + string.Concat(hostsPresent.Select(_ => "---|")));
                foreach (var g in m.GroupBy(r => (r.payload, r.variant)).OrderBy(g => g.Key.payload).ThenBy(g => g.Key.variant))
                {
                    var cells = hostsPresent.Select(h =>
                    {
                        var hr = g.Where(r => r.host == h).ToList();
                        string gc = hr[0].g0 < 0 ? "" : $" ({hr.Sum(r => r.g0) * 1000.0 / hr.Sum(r => r.n):F1}/{hr.Sum(r => r.g1) * 1000.0 / hr.Sum(r => r.n):F1}/{hr.Sum(r => r.g2) * 1000.0 / hr.Sum(r => r.n):F2})";
                        return Median(hr.Select(r => r.v).ToList()).ToString("G4") + gc;
                    });
                    sb.AppendLine($"| {g.Key.payload} | {g.Key.variant} | " + string.Join(" | ", cells) + " |");
                }
                sb.AppendLine();
            }
            File.WriteAllText(Path.Combine(dir, "summary.md"), sb.ToString());
            Console.WriteLine(sb);
        }
    }
}
