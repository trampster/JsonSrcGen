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
    // In-process interleaved Kestrel comparison. Four real Kestrel hosts (HTTP/1.1, 127.0.0.1) live in ONE process:
    //   A  = AddControllers() default System.Text.Json reflection
    //   A2 = identical second STJ-reflection host (A/A noise floor)
    //   B  = STJ source-generated context
    //   C  = AddJsonSrcGen()
    // Each round runs one short batch per host in a random order, so slow drift (thermal, other processes, GC state) hits all hosts alike
    // and the per-round ratio against A cancels it. Usage:
    //   --paired-kestrel --mode seq|conc --seed N [--rounds 41] [--batch-ms 50] [--slice-ms 200] [--clients 64] [--affinity 0xFF] --out dir
    //   --paired-report dir      (aggregates every CSV in dir into markdown tables)
    public static class PairedKestrel
    {
        static readonly string[] HostNames = { "A", "A2", "B", "C" };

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
            string outDir = Arg(args, "--out", "results/paired-kestrel");
            Directory.CreateDirectory(outDir);
            if (affinity.Length > 0)
                Process.GetCurrentProcess().ProcessorAffinity = (IntPtr)Convert.ToInt64(affinity.Replace("0x", ""), 16);
            Console.WriteLine($"paired-kestrel mode={mode} seed={seed} rounds={rounds} batchMs={batchMs} sliceMs={sliceMs} clients={clients} affinity={Process.GetCurrentProcess().ProcessorAffinity} gc={(System.Runtime.GCSettings.IsServerGC ? "server" : "workstation")}");

            var hosts = new List<Host>();
            hosts.Add(await Start("A", _ => { }));
            hosts.Add(await Start("A2", _ => { }));
            hosts.Add(await Start("B", mvc => mvc.AddJsonOptions(o => o.JsonSerializerOptions.TypeInfoResolver = MvcStjContext.Default)));
            hosts.Add(await Start("C", mvc => mvc.AddJsonSrcGen()));

            var csv = new StringBuilder("mode,seed,payload,chunked,round,order,host,count,elapsed_ms,value\n");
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
                    GC.Collect(); GC.WaitForPendingFinalizers();
                    int pos = 0;
                    foreach (var h in order)
                    {
                        (int n, double ms) = mode == "seq"
                            ? await SeqBatch(h, path, body, chunked, batchMs)
                            : await ConcSlice(h, path, body, chunked, sliceMs, clients);
                        double v = mode == "seq" ? ms / n : n / (ms / 1000.0); // mean latency ms, or requests/s
                        csv.AppendLine(string.Join(",", mode, seed, payload, chunked ? "chunked" : "fixed", r, pos++, h.Name, n, ms.ToString("F4"), v.ToString("F5")));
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
                if (pascal != (h.Name == "C")) throw new InvalidOperationException(h.Name + ": wrong serializer wrote the response (casing check).");
            }
            // Only the JsonSrcGen input formatter produces this model-state message.
            foreach (var h in hosts)
            {
                using var bad = new StringContent("{\"Id\": oops", Encoding.UTF8, "application/json");
                using var r = await h.Client.PostAsync(new Uri(h.Address, "/echo/item"), bad);
                var t = await r.Content.ReadAsStringAsync();
                bool jsg = t.Contains("The JSON request body is invalid.");
                if (jsg != (h.Name == "C") || (h.Name == "C" && (int)r.StatusCode != 400)) throw new InvalidOperationException(h.Name + ": input formatter identity check failed: " + (int)r.StatusCode + " " + t);
            }
            var o = hosts[3].App.Services.GetRequiredService<IOptions<MvcOptions>>().Value;
            int ii = o.InputFormatters.ToList().FindIndex(x => x is JsonSrcGenInputFormatter), ij = o.InputFormatters.ToList().FindIndex(x => x is SystemTextJsonInputFormatter);
            int oi = o.OutputFormatters.ToList().FindIndex(x => x is JsonSrcGenOutputFormatter), oj = o.OutputFormatters.ToList().FindIndex(x => x is SystemTextJsonOutputFormatter);
            if (ii < 0 || oi < 0 || ii > ij || oi > oj)
                throw new InvalidOperationException("C is not using the JsonSrcGen formatters first.");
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

        // ---- Report: per (mode, payload, variant, seed): median ratio vs A over rounds with IQR and range ----
        public static void Report(string dir)
        {
            var rows = new List<(string mode, int seed, string payload, string variant, int round, string host, double v)>();
            foreach (var f in Directory.GetFiles(dir, "*.csv"))
                foreach (var line in File.ReadLines(f).Skip(1))
                {
                    var p = line.Split(',');
                    rows.Add((p[0], int.Parse(p[1]), p[2], p[3], int.Parse(p[4]), p[6], double.Parse(p[9], System.Globalization.CultureInfo.InvariantCulture)));
                }
            var sb = new StringBuilder();
            foreach (var mode in new[] { "seq", "conc" })
            {
                var m = rows.Where(r => r.mode == mode).ToList();
                if (m.Count == 0) continue;
                sb.AppendLine(mode == "seq"
                    ? "### Sequential (mean latency per ~50 ms batch; ratio = host / A, <1 means faster than A)\n"
                    : "### Concurrent, 64 clients (requests completed per fixed slice; ratio = host / A, >1 means more throughput than A)\n");
                sb.AppendLine("| Payload | Variant | Seed | Host | Median ratio | p25..p75 | min..max | A median |");
                sb.AppendLine("|---|---|---|---|---|---|---|---|");
                foreach (var g in m.GroupBy(r => (r.payload, r.variant)).OrderBy(g => g.Key.payload).ThenBy(g => g.Key.variant))
                {
                    foreach (var seed in g.Select(r => r.seed).Distinct().OrderBy(x => x).Cast<int?>().Append(null))
                    {
                        var sel = g.Where(r => seed == null || r.seed == seed).ToList();
                        foreach (var host in new[] { "C", "B", "A2" })
                        {
                            var ratios = new List<double>();
                            foreach (var rr in sel.GroupBy(r => (r.seed, r.round)))
                            {
                                double a = rr.First(r => r.host == "A").v, x = rr.First(r => r.host == host).v;
                                ratios.Add(x / a);
                            }
                            var aVals = sel.Where(r => r.host == "A").Select(r => r.v).ToList();
                            sb.AppendLine($"| {g.Key.payload} | {g.Key.variant} | {(seed?.ToString() ?? "all")} | {host}/A | {Pct(ratios, 50):F3} | {Pct(ratios, 25):F3}..{Pct(ratios, 75):F3} | {ratios.Min():F3}..{ratios.Max():F3} | {Median(aVals):G4} {(mode == "seq" ? "ms" : "req/s")} |");
                        }
                    }
                }
                sb.AppendLine();
            }
            File.WriteAllText(Path.Combine(dir, "summary.md"), sb.ToString());
            Console.WriteLine(sb);
        }
    }
}
