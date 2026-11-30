using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Net;
using System.Net.Http;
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
    sealed class CapturingLoggerProvider : ILoggerProvider
    {
        public readonly ConcurrentQueue<string> Errors = new ConcurrentQueue<string>();

        public ILogger CreateLogger(string categoryName) => new L(this, categoryName);
        public void Dispose() { }

        sealed class L : ILogger
        {
            readonly CapturingLoggerProvider _p; readonly string _c;
            public L(CapturingLoggerProvider p, string c) { _p = p; _c = c; }
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Error;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                if (logLevel >= LogLevel.Error) _p.Errors.Enqueue($"[{logLevel}] {_c}: {formatter(state, exception)} {exception?.GetType().Name}");
            }
        }
    }

    [TestFixture]
    public class AbortTests
    {
        WebApplication _app = null!;
        HttpClient _client = null!;
        readonly CapturingLoggerProvider _log = new CapturingLoggerProvider();
        string _h1 = "", _h2 = "";

        [OneTimeSetUp]
        public async Task SetUp()
        {
            var builder = WebApplication.CreateBuilder();
            builder.Logging.ClearProviders();
            builder.Logging.AddProvider(_log);
            builder.WebHost.ConfigureKestrel(k =>
            {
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
            _h1 = addrs[0].Replace("[::]", "127.0.0.1");
            _h2 = addrs[1].Replace("[::]", "127.0.0.1");
            _client = new HttpClient(new SocketsHttpHandler()) { Timeout = TimeSpan.FromMinutes(2) };
        }

        [OneTimeTearDown]
        public async Task TearDown()
        {
            _client.Dispose();
            await _app.StopAsync();
            await _app.DisposeAsync();
        }

        HttpRequestMessage Req(int version, string path) => new HttpRequestMessage(HttpMethod.Get, (version == 2 ? _h2 : _h1) + path)
        {
            Version = version == 2 ? HttpVersion.Version20 : HttpVersion.Version11,
            VersionPolicy = HttpVersionPolicy.RequestVersionExact,
        };

        // The client stops reading a > 2 MB response part-way (the server blocks in FlushAsync), then aborts.
        // The formatter must swallow the resulting OperationCanceledException like SystemTextJsonOutputFormatter does.
        [TestCase(1)]
        [TestCase(2)]
        public async Task ClientAbortsWhileReadingLargeResponse_ServerStaysHealthyAndLogsNoErrors(int version)
        {
            const string big = "/api/big?items=60000&blob=1000000"; // > 2 MB
            for (int round = 0; round < 6; round++)
            {
                var resp = await _client.SendAsync(Req(version, big), HttpCompletionOption.ResponseHeadersRead);
                Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                using (var stream = await resp.Content.ReadAsStreamAsync())
                {
                    var buffer = new byte[64 * 1024];
                    int read = await stream.ReadAsync(buffer);
                    Assert.That(read, Is.GreaterThan(0));
                    await Task.Delay(round % 2 == 0 ? 50 : 300); // let the server fill its send buffers and block in FlushAsync
                }
                resp.Dispose(); // h1: closes the connection; h2: RST_STREAM
            }
            await Task.Delay(1000);

            using var health = await _client.SendAsync(Req(version, "/api/health"));
            Assert.That(health.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(await health.Content.ReadAsStringAsync(), Is.EqualTo("ok"));
            // and a full large response still works afterwards
            using var full = await _client.SendAsync(Req(version, big));
            Assert.That(full.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That((await full.Content.ReadAsByteArrayAsync()).Length, Is.GreaterThan(2 * 1024 * 1024));

            var errors = _log.Errors.ToArray();
            Assert.That(errors, Is.Empty, string.Join(Environment.NewLine, errors));
        }
    }
}
