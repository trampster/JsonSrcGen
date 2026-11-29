using System;
using JsonSrcGen;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Benchmarks.AspNetCore
{
    /// <summary>
    /// Deterministic closed-loop load harness (review S6). The Kestrel server runs in its OWN process (so allocation and CPU are the server's only);
    /// this process is the client: N concurrent workers, each one request in flight. HTTP/1.1 keep-alive = N connections; HTTP/2 (h2c, prior knowledge) = N streams on one connection.
    ///   dotnet run -c Release -- --load [--seconds 15] [--warmup 4] [--concurrency 64] [--runs 2] [--hosts stj,stjsg,jsg] [--protos h1,h2] [--payloads small,large] [--out file.md]
    /// </summary>
    public static class LoadHarness
    {
        static readonly string[] HostNames = { "stj", "stjsg", "jsg" };
        static string Label(string h) => h switch { "stj" => "STJ reflection", "stjsg" => "STJ source-gen", _ => "AddJsonSrcGen" };

        // ---- server process ----
        public static async Task Serve(string host, string proto)
        {
            var builder = WebApplication.CreateBuilder();
            builder.WebHost.UseKestrel(o => o.Listen(IPAddress.Loopback, 0, l => l.Protocols = proto == "h2" ? HttpProtocols.Http2 : HttpProtocols.Http1));
            builder.Logging.ClearProviders();
            var mvc = builder.Services.AddControllers().AddApplicationPart(typeof(EchoController).Assembly);
            if (host == "stjsg") mvc.AddJsonOptions(o => o.JsonSerializerOptions.TypeInfoResolver = MvcStjContext.Default);
            else if (host == "jsg") mvc.AddJsonSrcGen();
            var app = builder.Build();
            app.MapControllers();
            app.MapGet("/__stats", () =>
            {
                var p = Process.GetCurrentProcess();
                return string.Join(" ", GC.GetTotalAllocatedBytes(false).ToString(CultureInfo.InvariantCulture), ((long)p.TotalProcessorTime.TotalMilliseconds).ToString(CultureInfo.InvariantCulture),
                    GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2));
            });
            await app.StartAsync();
            var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>().Addresses.First();
            Console.WriteLine("LISTENING " + address);
            Console.Out.Flush();
            await Task.Delay(Timeout.Infinite);
        }

        // ---- client / orchestrator ----
        sealed class Result
        {
            public string Host, Proto, Payload; public int Run;
            public double Rps, P50, P90, P99, Max, AllocPerReq, CpuUsPerReq; public long Requests, Errors; public long Gen0, Gen1, Gen2;
        }

        static string Arg(string[] a, string n, string d) { int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }

        public static async Task Run(string[] args)
        {
            int seconds = int.Parse(Arg(args, "--seconds", "15")), warm = int.Parse(Arg(args, "--warmup", "4")), conc = int.Parse(Arg(args, "--concurrency", "64")), runs = int.Parse(Arg(args, "--runs", "2"));
            var hosts = Arg(args, "--hosts", string.Join(",", HostNames)).Split(',');
            var protos = Arg(args, "--protos", "h1,h2").Split(',');
            var payloads = Arg(args, "--payloads", "small,large").Split(',');
            string outFile = Arg(args, "--out", null);
            var results = new List<Result>();
            Console.WriteLine($"load: {seconds}s measured after {warm}s warm-up, {conc} concurrent workers, {runs} runs; {Environment.OSVersion}; {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");
            for (int run = 1; run <= runs; run++)
                foreach (var payload in payloads)
                    foreach (var proto in protos)
                        foreach (var host in hosts)
                        {
                            var r = await One(host, proto, payload, run, seconds, warm, conc);
                            results.Add(r);
                            Console.WriteLine(Row(r));
                        }
            var sb = new StringBuilder();
            sb.AppendLine($"Load: {conc} concurrent workers, {seconds} s measured (+{warm} s warm-up) per row, server in a separate process; {Environment.OSVersion}, {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}, {Environment.ProcessorCount} logical cores.");
            sb.AppendLine();
            sb.AppendLine("| Payload | Protocol | Host | Run | Req/s | p50 ms | p90 ms | p99 ms | max ms | Alloc B/req (server) | Server CPU us/req | GC 0/1/2 | Errors |");
            sb.AppendLine("|---|---|---|---|---:|---:|---:|---:|---:|---:|---:|---|---:|");
            foreach (var r in results.OrderBy(x => x.Payload).ThenBy(x => x.Proto).ThenBy(x => Array.IndexOf(HostNames, x.Host)).ThenBy(x => x.Run))
                sb.AppendLine($"| {r.Payload} | {(r.Proto == "h2" ? "HTTP/2 (1 conn, " + conc + " streams)" : "HTTP/1.1 (" + conc + " conns)")} | {Label(r.Host)} | {r.Run} | {r.Rps:N0} | {r.P50:F2} | {r.P90:F2} | {r.P99:F2} | {r.Max:F1} | {r.AllocPerReq:N0} | {r.CpuUsPerReq:F0} | {r.Gen0}/{r.Gen1}/{r.Gen2} | {r.Errors} |");
            Console.WriteLine();
            Console.WriteLine(sb);
            if (outFile != null) File.WriteAllText(outFile, sb.ToString());
        }

        static string Row(Result r) => $"{r.Payload,-5} {r.Proto} {Label(r.Host),-15} run{r.Run} {r.Rps,8:N0} req/s  p50 {r.P50:F2} p90 {r.P90:F2} p99 {r.P99:F2} ms  alloc {r.AllocPerReq:N0} B/req  cpu {r.CpuUsPerReq:F0} us/req  err {r.Errors}";

        static async Task<Result> One(string host, string proto, string payload, int run, int seconds, int warm, int conc)
        {
            bool large = payload == "large";
            var self = Process.GetCurrentProcess().MainModule.FileName;
            var psi = new ProcessStartInfo(self) { RedirectStandardOutput = true, UseShellExecute = false };
            if (Path.GetFileNameWithoutExtension(self) == "dotnet") psi.ArgumentList.Add(typeof(LoadHarness).Assembly.Location);
            psi.ArgumentList.Add("--serve"); psi.ArgumentList.Add(host); psi.ArgumentList.Add(proto);
            using var server = Process.Start(psi);
            try
            {
                string line = await server.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(60));
                if (line == null || !line.StartsWith("LISTENING ")) throw new InvalidOperationException("server did not start: " + line);
                var baseUri = new Uri(line.Substring("LISTENING ".Length));
                _ = Task.Run(async () => { while (await server.StandardOutput.ReadLineAsync() != null) { } });

                using var client = new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromHours(1), UseProxy = false, MaxConnectionsPerServer = proto == "h2" ? 1 : int.MaxValue, EnableMultipleHttp2Connections = false })
                {
                    DefaultRequestVersion = proto == "h2" ? HttpVersion.Version20 : HttpVersion.Version11,
                    DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact,
                    Timeout = TimeSpan.FromSeconds(60),
                };
                var size = large ? PayloadSize.Large_1000Items : PayloadSize.Small_1Item;
                var body = Bodies.RequestBytes(size);
                var uri = new Uri(baseUri, large ? "/echo/items" : "/echo/item");
                // Verify the echo once.
                Bodies.AssertOutput(size, await Post(client, uri, body), host);

                long errors = 0;
                async Task Worker(DateTime until, List<long> lat, bool record)
                {
                    while (DateTime.UtcNow < until)
                    {
                        long t0 = Stopwatch.GetTimestamp();
                        try
                        {
                            var bytes = await Post(client, uri, body);
                            if (bytes.Length < 10) Interlocked.Increment(ref errors);
                        }
                        catch { Interlocked.Increment(ref errors); }
                        if (record) lat.Add(Stopwatch.GetTimestamp() - t0);
                    }
                }
                async Task Phase(int secs, bool record, List<long>[] lats)
                {
                    var until = DateTime.UtcNow.AddSeconds(secs);
                    await Task.WhenAll(Enumerable.Range(0, conc).Select(i => Task.Run(() => Worker(until, lats[i], record))));
                }
                var lat0 = Enumerable.Range(0, conc).Select(_ => new List<long>()).ToArray();
                await Phase(warm, false, lat0);
                errors = 0;
                var s0 = await Stats(client, baseUri);
                var lats = Enumerable.Range(0, conc).Select(_ => new List<long>(4096)).ToArray();
                long w0 = Stopwatch.GetTimestamp();
                await Phase(seconds, true, lats);
                double secs2 = Stopwatch.GetElapsedTime(w0).TotalSeconds;
                var s1 = await Stats(client, baseUri);
                var all = lats.SelectMany(l => l).ToArray();
                Array.Sort(all);
                double ms(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;
                double pct(double p) => all.Length == 0 ? double.NaN : ms(all[Math.Min(all.Length - 1, (int)(p * all.Length))]);
                long n = all.Length;
                // The two /__stats calls themselves are tiny and excluded by subtracting the first call's own cost implicitly (negligible vs. n).
                return new Result
                {
                    Host = host, Proto = proto, Payload = payload, Run = run, Requests = n, Errors = errors, Rps = n / secs2,
                    P50 = pct(0.50), P90 = pct(0.90), P99 = pct(0.99), Max = all.Length == 0 ? double.NaN : ms(all[^1]),
                    AllocPerReq = (double)(s1[0] - s0[0]) / n, CpuUsPerReq = (s1[1] - s0[1]) * 1000.0 / n, Gen0 = s1[2] - s0[2], Gen1 = s1[3] - s0[3], Gen2 = s1[4] - s0[4],
                };
            }
            finally
            {
                try { server.Kill(entireProcessTree: true); server.WaitForExit(10000); } catch { }
            }
        }

        static async Task<byte[]> Post(HttpClient c, Uri uri, byte[] body)
        {
            using var content = new ByteArrayContent(body);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            using var resp = await c.PostAsync(uri, content);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadAsByteArrayAsync();
        }

        static async Task<long[]> Stats(HttpClient c, Uri baseUri)
        {
            var s = await c.GetStringAsync(new Uri(baseUri, "/__stats"));
            return s.Split(' ').Select(long.Parse).ToArray();
        }
    }
}
