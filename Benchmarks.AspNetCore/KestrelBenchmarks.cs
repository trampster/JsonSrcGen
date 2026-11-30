using System;
using JsonSrcGen;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Benchmarks.AspNetCore
{
    [JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
    [JsonSerializable(typeof(Item))]
    [JsonSerializable(typeof(List<Item>))]
    internal partial class MvcStjContext : JsonSerializerContext
    {
    }

    [ApiController]
    [Route("echo")]
    public sealed class EchoController : ControllerBase
    {
        [HttpPost("item")]
        public Item EchoItem([FromBody] Item item) => item;

        [HttpPost("items")]
        public List<Item> EchoItems([FromBody] List<Item> items) => items;
    }

    // HTTP/1.1 chunked request body (no Content-Length).
    sealed class UnknownLengthContent : HttpContent
    {
        readonly byte[] _bytes;
        public UnknownLengthContent(byte[] bytes) { _bytes = bytes; Headers.ContentType = new MediaTypeHeaderValue("application/json"); }
        protected override Task SerializeToStreamAsync(System.IO.Stream stream, TransportContext context) => stream.WriteAsync(_bytes).AsTask();
        protected override bool TryComputeLength(out long length) { length = 0; return false; }
    }

    /// <summary>Real Kestrel on 127.0.0.1 (HTTP/1.1), MVC echo controller, shared keep-alive HttpClient.</summary>
    [MemoryDiagnoser]
    [MediumRunJob]
    public class Kestrel
    {
        [Params(PayloadSize.Small_1Item, PayloadSize.Large_1000Items)]
        public PayloadSize Payload { get; set; }

        [Params(false, true)]
        public bool Chunked { get; set; }

        sealed class Host
        {
            public string Name; public WebApplication App; public Uri Address;
        }

        readonly List<Host> _hosts = new();
        HttpClient _client;
        byte[] _body;
        string _path;
        Host _stjReflection, _stjSourceGen, _jsonSrcGen, _handBoth, _handReadShippedWrite, _shippedReadHandWrite, _shippedReadPipeNoCL, _shippedReadArrayNoCL, _shippedReadPipeCL;

        [GlobalSetup]
        public async Task Setup()
        {
            _path = Bodies.IsLarge(Payload) ? "/echo/items" : "/echo/item";
            _body = Bodies.RequestBytes(Payload);
            _client = new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromHours(1), UseProxy = false })
            {
                DefaultRequestVersion = HttpVersion.Version11,
                DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact,
            };

            _stjReflection = await Start("STJ reflection (MVC default)", _ => { });
            _stjSourceGen = await Start("STJ source-gen context", mvc => mvc.AddJsonOptions(o => o.JsonSerializerOptions.TypeInfoResolver = MvcStjContext.Default));
            _jsonSrcGen = await Start("AddJsonSrcGen() (shipped)", mvc => mvc.AddJsonSrcGen());
            _handBoth = await Start("hand read (Body->CL buffer) + hand write (ToArray)", mvc => mvc.Services.Configure<MvcOptions>(o =>
            {
                o.InputFormatters.Insert(0, new HandStreamInputFormatter());
                o.OutputFormatters.Insert(0, new HandToArrayOutputFormatter());
            }));
            _handReadShippedWrite = await Start("hand read + shipped write", mvc =>
            {
                mvc.AddJsonSrcGen();
                mvc.Services.Configure<MvcOptions>(o => o.InputFormatters.Insert(0, new HandStreamInputFormatter()));
            });
            _shippedReadHandWrite = await Start("shipped read + hand write", mvc =>
            {
                mvc.AddJsonSrcGen();
                mvc.Services.Configure<MvcOptions>(o => o.OutputFormatters.Insert(0, new HandToArrayOutputFormatter()));
            });

            _shippedReadPipeCL = await Start("shipped read + pipe write WITH Content-Length (historical control)", mvc =>
            {
                mvc.AddJsonSrcGen();
                mvc.Services.Configure<MvcOptions>(o => o.OutputFormatters.Insert(0, new HandPipeOutputFormatter(true)));
            });
            _shippedReadPipeNoCL = await Start("shipped read + pipe write, no Content-Length", mvc =>
            {
                mvc.AddJsonSrcGen();
                mvc.Services.Configure<MvcOptions>(o => o.OutputFormatters.Insert(0, new HandPipeOutputFormatter(false)));
            });
            _shippedReadArrayNoCL = await Start("shipped read + ToArray write, no Content-Length", mvc =>
            {
                mvc.AddJsonSrcGen();
                mvc.Services.Configure<MvcOptions>(o => o.OutputFormatters.Insert(0, new HandToArrayOutputFormatter(false)));
            });

            // Registration: which formatter is first in MVC's lists on each host.
            Expect(_jsonSrcGen, typeof(JsonSrcGenInputFormatter), typeof(JsonSrcGenOutputFormatter));
            Expect(_handBoth, typeof(HandStreamInputFormatter), typeof(HandToArrayOutputFormatter));
            Expect(_handReadShippedWrite, typeof(HandStreamInputFormatter), typeof(JsonSrcGenOutputFormatter));
            Expect(_shippedReadHandWrite, typeof(JsonSrcGenInputFormatter), typeof(HandToArrayOutputFormatter));
            Expect(_shippedReadPipeCL, typeof(JsonSrcGenInputFormatter), typeof(HandPipeOutputFormatter));
            Expect(_shippedReadPipeNoCL, typeof(JsonSrcGenInputFormatter), typeof(HandPipeOutputFormatter));
            Expect(_shippedReadArrayNoCL, typeof(JsonSrcGenInputFormatter), typeof(HandToArrayOutputFormatter));
            Expect(_stjReflection, typeof(SystemTextJsonInputFormatter), typeof(SystemTextJsonOutputFormatter));
            Expect(_stjSourceGen, typeof(SystemTextJsonInputFormatter), typeof(SystemTextJsonOutputFormatter));

            // Behaviour: every host echoes the payload, and the wire shows who serialized it.
            // JsonSrcGen keeps CLR casing ("Id"), MVC's STJ default is camelCase ("id"); both honour the renamed property item_name.
            foreach (var h in _hosts)
            {
                var bytes = await Post(h);
                Bodies.AssertOutput(Payload, bytes, h.Name);
                var text = Encoding.UTF8.GetString(bytes);
                bool pascal = text.Contains("\"Id\":");
                bool shippedWrite = h != _stjReflection && h != _stjSourceGen;
                if (pascal != shippedWrite) throw new InvalidOperationException(h.Name + ": unexpected output casing, the wrong serializer wrote the response.");
            }

            // Shipped input formatter in use: only it produces this exact model-state message on malformed JSON.
            foreach (var h in new[] { _jsonSrcGen, _shippedReadHandWrite, _shippedReadPipeCL, _shippedReadPipeNoCL, _shippedReadArrayNoCL })
            {
                using var bad = new StringContent("{\"Id\": oops", Encoding.UTF8, "application/json");
                using var r = await _client.PostAsync(new Uri(h.Address, "/echo/item"), bad);
                var t = await r.Content.ReadAsStringAsync();
                if ((int)r.StatusCode != 400 || !t.Contains("The JSON request body is invalid."))
                    throw new InvalidOperationException(h.Name + ": JsonSrcGenInputFormatter was not used for the request body: " + (int)r.StatusCode + " " + t);
            }

            long before = HandStreamInputFormatter.Calls, beforeW = HandToArrayOutputFormatter.Calls;
            await Post(_handBoth);
            await Post(_handReadShippedWrite);
            await Post(_shippedReadHandWrite);
            if (HandStreamInputFormatter.Calls - before != 2 || HandToArrayOutputFormatter.Calls - beforeW != 2)
                throw new InvalidOperationException("Hand-written formatter call counts do not match the expected hosts.");

            Console.WriteLine($"[{Payload}, Chunked={Chunked}] request bytes: {_body.Length}; 9 Kestrel hosts validated");
        }

        // The expected formatter must be present and come before MVC's System.Text.Json formatter (or be it).
        static void Expect(Host h, Type input, Type output)
        {
            var o = h.App.Services.GetRequiredService<IOptions<MvcOptions>>().Value;
            Check(h, "input", o.InputFormatters.Select(f => f.GetType()).ToList(), input, typeof(SystemTextJsonInputFormatter));
            Check(h, "output", o.OutputFormatters.Select(f => f.GetType()).ToList(), output, typeof(SystemTextJsonOutputFormatter));
        }

        static void Check(Host h, string kind, List<Type> types, Type expected, Type stj)
        {
            int e = types.IndexOf(expected), j = types.IndexOf(stj);
            if (e < 0 || (expected != stj && e > j))
                throw new InvalidOperationException(h.Name + ": " + kind + " formatters are not ordered as expected: " + string.Join(", ", types.Select(t => t.Name)));
        }

        async Task<Host> Start(string name, Action<IMvcBuilder> configureMvc)
        {
            var builder = WebApplication.CreateBuilder();
            builder.WebHost.UseKestrel(o => o.Listen(IPAddress.Loopback, 0, l => l.Protocols = HttpProtocols.Http1));
            builder.Logging.ClearProviders();
            configureMvc(builder.Services.AddControllers().AddApplicationPart(typeof(EchoController).Assembly));
            var app = builder.Build();
            app.MapControllers();
            await app.StartAsync();
            var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>().Addresses.First();
            var host = new Host { Name = name, App = app, Address = new Uri(address) };
            _hosts.Add(host);
            return host;
        }

        async Task<byte[]> Post(Host host)
        {
            using HttpContent content = Chunked ? new UnknownLengthContent(_body) : CreateContent();
            using var response = await _client.PostAsync(new Uri(host.Address, _path), content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }

        HttpContent CreateContent()
        {
            var c = new ByteArrayContent(_body);
            c.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            return c;
        }

        [Benchmark(Baseline = true)]
        public Task<byte[]> STJ_Reflection() => Post(_stjReflection);

        [Benchmark]
        public Task<byte[]> STJ_SourceGen() => Post(_stjSourceGen);

        [Benchmark]
        public Task<byte[]> JsonSrcGen_Shipped() => Post(_jsonSrcGen);

        [Benchmark]
        public Task<byte[]> Hand_Read_Hand_Write() => Post(_handBoth);

        [Benchmark]
        public Task<byte[]> Hand_Read_Shipped_Write() => Post(_handReadShippedWrite);

        [Benchmark]
        public Task<byte[]> Shipped_Read_Hand_Write() => Post(_shippedReadHandWrite);

        [Benchmark]
        public Task<byte[]> Shipped_Read_PipeWrite_WithContentLength() => Post(_shippedReadPipeCL);

        [Benchmark]
        public Task<byte[]> Shipped_Read_PipeWrite_NoContentLength() => Post(_shippedReadPipeNoCL);

        [Benchmark]
        public Task<byte[]> Shipped_Read_ToArrayWrite_NoContentLength() => Post(_shippedReadArrayNoCL);

        [GlobalCleanup]
        public async Task Cleanup()
        {
            _client?.Dispose();
            foreach (var h in _hosts) await h.App.DisposeAsync();
        }
    }
}
