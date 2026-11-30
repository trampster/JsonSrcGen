using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using JsonSrcGen;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;

namespace AspNetCoreTests.Integration
{
    // Content-Length does not always describe the bytes Request.BodyReader returns: UseRequestDecompression keeps the
    // compressed length, and middleware can replace Request.Body. The input formatter must treat the declared length as a
    // size hint only and keep growing its buffer geometrically; growing to exactly the received length on each read once the
    // declared length is exceeded is quadratic (an 8.5 MB decompressed body used to allocate about 8.7 GB).
    // NonParallelizable: the allocation measurements use process-wide GC.GetTotalAllocatedBytes, so no other fixture may allocate while they run.
    // Margin: the observed allocation is about 6x the body (see the TestContext output) against the 10x bound (AllocationFactorBound), so unrelated background allocation does not threaten the bound.
    [TestFixture, NonParallelizable]
    public class RequestBodyGrowthTests
    {
        WebApplication _app = null!;
        HttpClient _client = null!;
        string _h1 = "", _h2 = "";
        static byte[] _swapBody = Array.Empty<byte>();

        // Generous but meaningful: geometric growth needs at most about 4x the body for buffers, plus the parsed model
        // (a UTF-16 string about 2x the body). Quadratic growth allocated more than 100x.
        const long AllocationFactorBound = 10;

        [OneTimeSetUp]
        public async Task SetUp()
        {
            _swapBody = TestData.ToWire(TestData.Build(10_000, 4_000_000));
            var builder = WebApplication.CreateBuilder();
            builder.Logging.ClearProviders();
            builder.WebHost.ConfigureKestrel(k =>
            {
                k.Listen(IPAddress.Loopback, 0, o => o.Protocols = HttpProtocols.Http1);
                k.Listen(IPAddress.Loopback, 0, o => o.Protocols = HttpProtocols.Http2);
            });
            builder.Services.AddRequestDecompression();
            builder.Services.AddControllers()
                .AddApplicationPart(typeof(EchoController).Assembly)
                .AddJsonSrcGen();
            _app = builder.Build();
            _app.UseRequestDecompression();
            _app.Use(async (context, next) =>
            {
                // Replaces the body with a longer stream; the request keeps the client's (much smaller) Content-Length.
                if (context.Request.Headers.ContainsKey("X-Swap-Body"))
                    context.Request.Body = new MemoryStream(_swapBody, writable: false);
                context.Response.Headers["X-Declared-Length"] = context.Request.ContentLength?.ToString() ?? "none";
                await next();
            });
            _app.MapControllers();
            await _app.StartAsync();
            var addrs = _app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.ToList();
            _h1 = addrs[0].Replace("[::]", "127.0.0.1");
            _h2 = addrs[1].Replace("[::]", "127.0.0.1");
            _client = new HttpClient(new SocketsHttpHandler()) { Timeout = TimeSpan.FromMinutes(5) };
        }

        [OneTimeTearDown]
        public async Task TearDown()
        {
            _client.Dispose();
            await _app.StopAsync();
            await _app.DisposeAsync();
        }

        HttpRequestMessage Req(int version, string path, HttpContent content) => new HttpRequestMessage(HttpMethod.Post, (version == 2 ? _h2 : _h1) + path)
        {
            Version = version == 2 ? HttpVersion.Version20 : HttpVersion.Version11,
            VersionPolicy = HttpVersionPolicy.RequestVersionExact,
            Content = content,
        };

        static byte[] Gzip(byte[] data)
        {
            var output = new MemoryStream();
            using (var gzip = new GZipStream(output, CompressionLevel.Fastest, leaveOpen: true)) gzip.Write(data, 0, data.Length);
            return output.ToArray();
        }

        static HttpContent GzipContent(byte[] compressed)
        {
            var content = new ByteArrayContent(compressed);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            content.Headers.ContentEncoding.Add("gzip");
            return content;
        }

        static string Summary(Payload p) =>
            JsonSerializer.Serialize(new { Id = p.Blob.Length, full_name = p.Id + ":" + p.Items.Count + ":" + (p.Items.Count > 0 ? p.Items[^1].Name : "") + ":" + p.Blob.Trim('x').Length });

        static async Task<long> MeasureAllocations(Func<Task> request)
        {
            await Task.Delay(200);
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
            long before = GC.GetTotalAllocatedBytes(precise: true);
            await request();
            return GC.GetTotalAllocatedBytes(precise: true) - before;
        }

        static void AssertSameJson(string expected, string actual)
        {
            using var e = JsonDocument.Parse(expected);
            using var a = JsonDocument.Parse(actual);
            Assert.That(JsonElement.DeepEquals(e.RootElement, a.RootElement), Is.True, actual);
        }

        [TestCase(1)]
        [TestCase(2)]
        public async Task DecompressedBody_LongerThanContentLength_GrowsGeometrically(int version)
        {
            var payload = TestData.Build(20_000, 7_500_000);
            var body = TestData.ToWire(payload);
            var compressed = Gzip(body);
            Assert.That(body.Length, Is.GreaterThan(8_000_000));

            async Task<string> Send()
            {
                using var response = await _client.SendAsync(Req(version, "/api/payload-summary", GzipContent(compressed)));
                var text = await response.Content.ReadAsStringAsync();
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), text);
                // The scenario under test: the declared length is the compressed size, far below the bytes the formatter reads.
                Assert.That(long.Parse(response.Headers.GetValues("X-Declared-Length").Single()), Is.EqualTo(compressed.Length));
                return text;
            }

            AssertSameJson(Summary(payload), await Send()); // warm-up (JIT, pools)
            string? result = null;
            long allocated = await MeasureAllocations(async () => result = await Send());
            TestContext.Out.WriteLine($"h{version}: gzip body {compressed.Length:N0} bytes (declared) inflating to {body.Length:N0} bytes: allocated {allocated:N0} bytes ({(double)allocated / body.Length:F1}x body)");
            AssertSameJson(Summary(payload), result!);
            Assert.That(allocated, Is.LessThan(AllocationFactorBound * body.Length));
        }

        [TestCase(1)]
        [TestCase(2)]
        public async Task DecompressedBody_RoundTrips(int version)
        {
            var payload = TestData.Build(20_000, 7_500_000);
            payload.Blob = string.Concat(Enumerable.Range(0, 7_500_000 / 10).Select(i => (i % 100_000).ToString("D10")));
            var body = TestData.ToWire(payload);
            using var response = await _client.SendAsync(Req(version, "/api/payload", GzipContent(Gzip(body))));
            var bytes = await response.Content.ReadAsByteArrayAsync();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            using var expected = JsonDocument.Parse(body);
            using var actual = JsonDocument.Parse(bytes);
            Assert.That(JsonElement.DeepEquals(expected.RootElement, actual.RootElement), Is.True);
        }

        [TestCase(1)]
        [TestCase(2)]
        public async Task ReplacedRequestBody_LongerThanContentLength_GrowsGeometrically(int version)
        {
            var payload = TestData.Build(10_000, 4_000_000);
            Assert.That(_swapBody, Is.EqualTo(TestData.ToWire(payload)));
            const string declaredBody = "{}";

            async Task<string> Send()
            {
                var content = new StringContent(declaredBody, System.Text.Encoding.UTF8, "application/json");
                var request = Req(version, "/api/payload-summary", content);
                request.Headers.Add("X-Swap-Body", "1");
                using var response = await _client.SendAsync(request);
                var text = await response.Content.ReadAsStringAsync();
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), text);
                Assert.That(response.Headers.GetValues("X-Declared-Length").Single(), Is.EqualTo(declaredBody.Length.ToString()));
                return text;
            }

            AssertSameJson(Summary(payload), await Send()); // warm-up
            string? result = null;
            long allocated = await MeasureAllocations(async () => result = await Send());
            TestContext.Out.WriteLine($"h{version}: Content-Length {declaredBody.Length}, replaced body {_swapBody.Length:N0} bytes: allocated {allocated:N0} bytes ({(double)allocated / _swapBody.Length:F1}x body)");
            AssertSameJson(Summary(payload), result!);
            Assert.That(allocated, Is.LessThan(AllocationFactorBound * _swapBody.Length));
        }
    }
}
