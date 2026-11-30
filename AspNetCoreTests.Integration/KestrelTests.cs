using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using JsonSrcGen;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NUnit.Framework;

namespace AspNetCoreTests.Integration
{
    // Streams a byte[] in small chunks. Optionally declares a Content-Length (even a false one), and optionally
    // stops after N bytes and stalls until the token is cancelled (to simulate an aborted upload).
    sealed class SlowContent : HttpContent
    {
        readonly byte[] _data;
        readonly long? _declared;
        readonly int _stopAfter;
        readonly CancellationToken _stall;
        readonly int _chunk;

        public SlowContent(byte[] data, long? declaredLength, int stopAfter = -1, CancellationToken stall = default, int chunk = 16 * 1024)
        {
            _data = data; _declared = declaredLength; _stopAfter = stopAfter; _stall = stall; _chunk = chunk;
            Headers.ContentType = new MediaTypeHeaderValue("application/json");
        }

        protected override bool TryComputeLength(out long length)
        {
            length = _declared ?? 0;
            return _declared.HasValue;
        }

        protected override async Task SerializeToStreamAsync(Stream stream, System.Net.TransportContext? context)
        {
            int pos = 0, n = 0;
            while (pos < _data.Length)
            {
                if (_stopAfter >= 0 && pos >= _stopAfter)
                {
                    await Task.Delay(Timeout.Infinite, _stall);
                }
                int len = Math.Min(_chunk, _data.Length - pos);
                await stream.WriteAsync(_data.AsMemory(pos, len));
                await stream.FlushAsync();
                pos += len;
                if (++n % 8 == 0) await Task.Delay(1);
            }
        }

        protected override Task SerializeToStreamAsync(Stream stream, System.Net.TransportContext? context, CancellationToken ct)
            => SerializeToStreamAsync(stream, context);
    }

    // NonParallelizable: the allocation-bound tests use process-wide GC.GetTotalAllocatedBytes, so no other fixture may allocate while they measure.
    [TestFixture, NonParallelizable]
    public class KestrelTests
    {
        WebApplication _app = null!;
        HttpClient _client = null!;
        string _h1 = "", _h2 = "";

        [OneTimeSetUp]
        public async Task SetUp()
        {
            var builder = WebApplication.CreateBuilder();
            builder.Logging.ClearProviders();
            builder.WebHost.ConfigureKestrel(k =>
            {
                k.Limits.MaxRequestBodySize = 1024L * 1024 * 1024; // the 500 MB declared-length test needs this
                k.Listen(IPAddress.Loopback, 0, o => o.Protocols = HttpProtocols.Http1);
                k.Listen(IPAddress.Loopback, 0, o => o.Protocols = HttpProtocols.Http2);
            });
            builder.Services.AddControllers()
                .AddApplicationPart(typeof(EchoController).Assembly)
                .AddJsonSrcGen();
            _app = builder.Build();
            _app.MapControllers();
            await _app.StartAsync();
            var addrs = _app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.ToList();
            Assert.That(addrs.Count, Is.EqualTo(2));
            _h1 = addrs[0].Replace("[::]", "127.0.0.1");
            _h2 = addrs[1].Replace("[::]", "127.0.0.1");
            _client = new HttpClient(new SocketsHttpHandler()) { Timeout = TimeSpan.FromMinutes(3) };
        }

        [OneTimeTearDown]
        public async Task TearDown()
        {
            _client.Dispose();
            await _app.StopAsync();
            await _app.DisposeAsync();
        }

        HttpRequestMessage Req(int version, HttpMethod method, string path, HttpContent? content = null)
        {
            var url = (version == 2 ? _h2 : _h1) + path;
            return new HttpRequestMessage(method, url)
            {
                Version = version == 2 ? HttpVersion.Version20 : HttpVersion.Version11,
                VersionPolicy = HttpVersionPolicy.RequestVersionExact,
                Content = content,
            };
        }

        static void DeepEqual(JsonElement a, JsonElement b, string path = "$")
        {
            Assert.That(b.ValueKind, Is.EqualTo(a.ValueKind), path);
            switch (a.ValueKind)
            {
                case JsonValueKind.Object:
                    Assert.That(b.EnumerateObject().Count(), Is.EqualTo(a.EnumerateObject().Count()), path);
                    foreach (var p in a.EnumerateObject())
                    {
                        Assert.That(b.TryGetProperty(p.Name, out var bv), Is.True, path + "." + p.Name);
                        DeepEqual(p.Value, bv, path + "." + p.Name);
                    }
                    break;
                case JsonValueKind.Array:
                    Assert.That(b.GetArrayLength(), Is.EqualTo(a.GetArrayLength()), path);
                    int i = 0;
                    foreach (var (x, y) in a.EnumerateArray().Zip(b.EnumerateArray())) DeepEqual(x, y, path + "[" + i++ + "]");
                    break;
                case JsonValueKind.String:
                    Assert.That(b.GetString(), Is.EqualTo(a.GetString()), path); // compare decoded: the server need not re-escape non-ASCII
                    break;
                default:
                    Assert.That(b.GetRawText(), Is.EqualTo(a.GetRawText()), path);
                    break;
            }
        }

        // sizes: items, blob chars. small, ~100 KB, > 2 MB (above Kestrel's 1 MB MaxRequestBufferSize and the default h2 windows).
        static readonly object[] Sizes =
        {
            new object[] { 2, 10 },
            new object[] { 1500, 30_000 },
            new object[] { 40_000, 1_200_000 },
        };

        static IEnumerable<TestCaseData> Matrix()
        {
            foreach (int v in new[] { 1, 2 })
                foreach (bool chunked in new[] { false, true })
                    foreach (object[] s in Sizes)
                        yield return new TestCaseData(v, chunked, s[0], s[1]);
        }

        [TestCaseSource(nameof(Matrix))]
        public async Task Payload_RoundTrips(int version, bool chunked, int items, int blob)
        {
            var body = TestData.ToWire(TestData.Build(items, blob));
            Assert.That(body.Length, Is.GreaterThan(0));
            using var content = new SlowContent(body, chunked ? null : body.Length);
            using var resp = await _client.SendAsync(Req(version, HttpMethod.Post, "/api/payload", content));
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(resp.Version.Major, Is.EqualTo(version));
            Assert.That(resp.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
            var bytes = await resp.Content.ReadAsByteArrayAsync();
            DeepEqual(JsonDocument.Parse(body).RootElement, JsonDocument.Parse(bytes).RootElement);
        }

        [Test]
        public void Sanity_LargestBodyExceedsTwoMegabytes()
        {
            Assert.That(TestData.ToWire(TestData.Build(40_000, 1_200_000)).Length, Is.GreaterThan(2 * 1024 * 1024));
        }

        [TestCase(1)]
        [TestCase(2)]
        public async Task LargeResponse_IsCompleteWithoutContentLength(int version)
        {
            const int items = 60_000, blob = 1_000_000;
            var expected = TestData.ToWire(TestData.Build(items, blob));
            Assert.That(expected.Length, Is.GreaterThan(2 * 1024 * 1024));
            using var resp = await _client.SendAsync(Req(version, HttpMethod.Get, $"/api/big?items={items}&blob={blob}"), HttpCompletionOption.ResponseHeadersRead);
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(resp.Version.Major, Is.EqualTo(version));
            Assert.That(resp.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
            Assert.That(resp.Content.Headers.ContentType?.CharSet, Is.EqualTo("utf-8").IgnoreCase);
            Assert.That(resp.Content.Headers.ContentLength, Is.Null, "The formatter must not set Content-Length");
            if (version == 1) Assert.That(resp.Headers.TransferEncodingChunked, Is.True);
            var bytes = await resp.Content.ReadAsByteArrayAsync();
            DeepEqual(JsonDocument.Parse(expected).RootElement, JsonDocument.Parse(bytes).RootElement);
        }

        async Task AssertHealthy(int version)
        {
            using var resp = await _client.SendAsync(Req(version, HttpMethod.Get, "/api/health"));
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(await resp.Content.ReadAsStringAsync(), Is.EqualTo("ok"));
            // and JsonSrcGen still works
            var body = TestData.ToWire(TestData.Build(3, 5));
            using var content = new SlowContent(body, body.Length);
            using var echo = await _client.SendAsync(Req(version, HttpMethod.Post, "/api/payload", content));
            Assert.That(echo.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            DeepEqual(JsonDocument.Parse(body).RootElement, JsonDocument.Parse(await echo.Content.ReadAsByteArrayAsync()).RootElement);
        }

        [TestCase(1)]
        [TestCase(2)]
        public async Task ClientCancellationMidUpload_LeavesServerHealthy(int version)
        {
            var body = TestData.ToWire(TestData.Build(40_000, 1_200_000));
            for (int round = 0; round < 3; round++)
            {
                using var cts = new CancellationTokenSource();
                using var content = new SlowContent(body, null, stopAfter: 1024 * 1024, stall: cts.Token);
                cts.CancelAfter(500);
                Assert.ThrowsAsync<TaskCanceledException>(async () =>
                {
                    using var _ = await _client.SendAsync(Req(version, HttpMethod.Post, "/api/payload", content), cts.Token);
                });
            }
            await AssertHealthy(version);
        }

        // Measures process-wide allocations (client + server share the process) around N aborted uploads that declare
        // 500 MB and deliver ~64 KB. A server that pre-sized its buffer to the declared length would allocate >= 500 MB each.
        const int HugeRounds = 10;
        const long HugeDeclared = 500L * 1024 * 1024;
        // Process-wide GC.GetTotalAllocatedBytes (hence the NonParallelizable fixture); the reported bytes/request are far below this bound (see the test output).
        const long PerRequestAllocationBound = 1024 * 1024; // 1 MB per request, client + server combined

        [TestCase(1)]
        [TestCase(2)]
        public async Task HugeDeclaredContentLength_DoesNotAllocateDeclaredSize(int version)
        {
            await AssertHealthy(version); // warm up so JIT/pool allocations are not counted
            await AssertHealthy(version);
            var body = TestData.ToWire(TestData.Build(1000, 300_000)); // a valid-looking prefix source
            // one unmeasured abort first: warms the abort path
            await AbortedHugeUpload(version, body);
            await Task.Delay(500);
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
            long before = GC.GetTotalAllocatedBytes(precise: true);
            for (int round = 0; round < HugeRounds; round++) await AbortedHugeUpload(version, body);
            await Task.Delay(1000); // let the server observe the aborts
            long delta = GC.GetTotalAllocatedBytes(precise: true) - before;
            TestContext.Out.WriteLine($"h{version} (HttpClient): allocated {delta:N0} bytes for {HugeRounds} aborted uploads declaring {HugeDeclared:N0} => {delta / HugeRounds:N0} bytes/request");
            Assert.That(delta / HugeRounds, Is.LessThan(PerRequestAllocationBound));
            await AssertHealthy(version);
        }

        async Task AbortedHugeUpload(int version, byte[] body)
        {
            using var cts = new CancellationTokenSource();
            // Declare 500 MB, deliver only part of the document, then abort.
            using var content = new SlowContent(body, HugeDeclared, stopAfter: 64 * 1024, stall: cts.Token);
            cts.CancelAfter(150);
            Assert.ThrowsAsync<TaskCanceledException>(async () =>
            {
                using var _ = await _client.SendAsync(Req(version, HttpMethod.Post, "/api/payload", content), cts.Token);
            });
        }

        async Task<Socket> RawConnect()
        {
            var s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
            await s.ConnectAsync(IPAddress.Loopback, new Uri(_h1).Port);
            return s;
        }

        static byte[] RawRequest(long declared, int bodyBytes)
        {
            var head = System.Text.Encoding.ASCII.GetBytes(
                "POST /api/payload HTTP/1.1\r\nHost: localhost\r\nContent-Type: application/json\r\nContent-Length: " + declared + "\r\n\r\n");
            var all = new byte[head.Length + bodyBytes];
            head.CopyTo(all, 0);
            var prefix = System.Text.Encoding.ASCII.GetBytes("{\"pay_id\":1,\"text_blob\":\"");
            for (int i = 0; i < bodyBytes; i++) all[head.Length + i] = i < prefix.Length ? prefix[i] : (byte)'a';
            return all;
        }

        // Raw sockets: the client side allocates (almost) nothing, so this isolates the server.
        [Test]
        public async Task HugeDeclaredContentLength_RawSocket_ServerAllocatesLittle()
        {
            await AssertHealthy(1);
            await AssertHealthy(1);
            var request = RawRequest(HugeDeclared, 64 * 1024);
            async Task One()
            {
                using var s = await RawConnect();
                await s.SendAsync(request, SocketFlags.None);
                await Task.Delay(150); // the server is now waiting for the rest of the body
            }
            await One();
            await Task.Delay(500);
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
            long before = GC.GetTotalAllocatedBytes(precise: true);
            for (int i = 0; i < HugeRounds; i++) await One();
            await Task.Delay(1000);
            long delta = GC.GetTotalAllocatedBytes(precise: true) - before;
            TestContext.Out.WriteLine($"h1 (raw socket): allocated {delta:N0} bytes for {HugeRounds} aborted uploads declaring {HugeDeclared:N0} => {delta / HugeRounds:N0} bytes/request");
            Assert.That(delta / HugeRounds, Is.LessThan(PerRequestAllocationBound));
            await AssertHealthy(1);
        }

        // Slow-upload amplification: many connections each declare 1 MB and send ~100 bytes, then pause.
        // The server must not hold a buffer sized to the declared length for each of them.
        [Test]
        public async Task SlowUploads_ManyConnections_DoNotAmplifyMemory()
        {
            const int connections = 50;
            const int declared = 1_000_000;
            await AssertHealthy(1);
            await AssertHealthy(1);
            await Task.Delay(500);
            var request = RawRequest(declared, 100);
            var sockets = new List<Socket>();
            try
            {
                long before = GC.GetTotalMemory(forceFullCollection: true);
                for (int i = 0; i < connections; i++)
                {
                    var s = await RawConnect();
                    sockets.Add(s);
                    await s.SendAsync(request, SocketFlags.None);
                }
                await Task.Delay(1500); // let every request reach the formatter and wait for the rest of its body
                long after = GC.GetTotalMemory(forceFullCollection: true);
                long growth = after - before;
                TestContext.Out.WriteLine($"{connections} stalled uploads declaring {declared:N0} bytes each: GC.GetTotalMemory grew {growth:N0} bytes ({growth / connections:N0} bytes/connection); declared total {(long)connections * declared:N0}");
                // Expect about 3.1 MiB of formatter buffers (50 x 64 KiB), plus Kestrel overhead,
                // rather than about 48 MiB from renting against each full declared length.
                Assert.That(growth, Is.LessThan(10L * 1024 * 1024));
            }
            finally
            {
                foreach (var s in sockets) s.Dispose();
            }
            await Task.Delay(500);
            await AssertHealthy(1);
        }

        // Guards the thread-static builder / span lifetime: many simultaneous requests of very different sizes must each
        // get back exactly their own payload.
        [TestCase(1)]
        [TestCase(2)]
        public async Task ConcurrentMixedSizeRequests_EachResponseEqualsItsRequest(int version)
        {
            var sizes = new[] { (2, 10), (1500, 30_000), (40_000, 1_200_000), (5, 200_000) };
            var tasks = Enumerable.Range(0, 64).Select(async i =>
            {
                var (items, blob) = sizes[i % sizes.Length];
                var p = TestData.Build(items, blob);
                p.Id = i;
                p.Blob = new string((char)('a' + i % 26), blob);
                p.Items.Add(new Item { Id = 1000 + i, Name = "unique" + i });
                var body = TestData.ToWire(p);
                using var content = new SlowContent(body, i % 2 == 0 ? body.Length : null, chunk: 4096 + 997 * i);
                using var resp = await _client.SendAsync(Req(version, HttpMethod.Post, "/api/payload", content));
                Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK), "request " + i);
                var bytes = await resp.Content.ReadAsByteArrayAsync();
                DeepEqual(JsonDocument.Parse(body).RootElement, JsonDocument.Parse(bytes).RootElement, "$[" + i + "]");
            }).ToArray();
            await Task.WhenAll(tasks);
        }

        [TestCase(1)]
        [TestCase(2)]
        public async Task NullResult_Is204(int version)
        {
            using var resp = await _client.SendAsync(Req(version, HttpMethod.Get, "/api/null"));
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That((await resp.Content.ReadAsByteArrayAsync()).Length, Is.EqualTo(0));
        }

        [TestCase(1)]
        [TestCase(2)]
        public async Task StringResult_IsTextPlain(int version)
        {
            using var resp = await _client.SendAsync(Req(version, HttpMethod.Get, "/api/string"));
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(resp.Content.Headers.ContentType?.MediaType, Is.EqualTo("text/plain"));
            Assert.That(await resp.Content.ReadAsStringAsync(), Is.EqualTo("plain text"));
        }

        [TestCase(1)]
        [TestCase(2)]
        public async Task UnknownType_FallsBackToSystemTextJson(int version)
        {
            using var resp = await _client.SendAsync(Req(version, HttpMethod.Get, "/api/unknown"));
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(resp.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
            Assert.That(await resp.Content.ReadAsStringAsync(), Is.EqualTo("{\"title\":\"hi\"}")); // STJ web defaults (camelCase)

            using var content = new StringContent("{\"title\":\"yo\"}", System.Text.Encoding.UTF8, "application/json");
            using var post = await _client.SendAsync(Req(version, HttpMethod.Post, "/api/unknown", content));
            Assert.That(await post.Content.ReadAsStringAsync(), Is.EqualTo("{\"title\":\"yo\"}"));
        }
    }
}
