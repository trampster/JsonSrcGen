using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using JsonSrcGen;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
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

    [MemoryDiagnoser]
    [MediumRunJob]
    public class EndToEnd
    {
        [Params(PayloadSize.Small_1Item, PayloadSize.Large_1000Items)]
        public PayloadSize Payload { get; set; }

        readonly List<WebApplication> _apps = new();
        HttpClient _reflection;
        HttpClient _stjSourceGen;
        HttpClient _jsonSrcGen;
        byte[] _body;
        string _path;

        [GlobalSetup]
        public async Task Setup()
        {
            // Same PascalCase request for all hosts: MVC's default STJ input is case-insensitive.
            bool large = Payload == PayloadSize.Large_1000Items;
            _path = large ? "/echo/items" : "/echo/item";
            _body = large
                ? JsonSerializer.SerializeToUtf8Bytes(Payloads.MakeList(1000))
                : JsonSerializer.SerializeToUtf8Bytes(Payloads.MakeItem(7));

            _reflection = await StartHost(_ => { });
            _stjSourceGen = await StartHost(mvc => mvc.AddJsonOptions(options =>
                options.JsonSerializerOptions.TypeInfoResolver = MvcStjContext.Default));
            _jsonSrcGen = await StartHost(mvc => mvc.AddJsonSrcGen());

            var options = _apps[2].Services.GetRequiredService<IOptions<MvcOptions>>().Value;
            if (options.InputFormatters[0] is not JsonSrcGenInputFormatter ||
                options.OutputFormatters[0] is not JsonSrcGenOutputFormatter)
                throw new InvalidOperationException("The generated formatters are not first in MVC's lists.");

            // MVC's default STJ output is camelCase, while JsonSrcGen preserves CLR names.
            // Check both wire conventions against the original values (not just against each other).
            byte[] expectedStj = large
                ? JsonSerializer.SerializeToUtf8Bytes(Payloads.MakeList(1000), MvcStjContext.Default.ListItem)
                : JsonSerializer.SerializeToUtf8Bytes(Payloads.MakeItem(7), MvcStjContext.Default.Item);
            AssertJsonEqual(expectedStj, await STJ_Reflection(), nameof(STJ_Reflection));
            AssertJsonEqual(expectedStj, await STJ_SourceGen(), nameof(STJ_SourceGen));
            AssertJsonEqual(_body, await JsonSrcGen_Formatter(), nameof(JsonSrcGen_Formatter));
            Console.WriteLine($"[{Payload}] validated all three hosts; request bytes: {_body.Length}");
        }

        static void AssertJsonEqual(byte[] expected, byte[] actual, string method)
        {
            using var expectedDoc = JsonDocument.Parse(expected);
            using var actualDoc = JsonDocument.Parse(actual);
            if (!JsonElement.DeepEquals(expectedDoc.RootElement, actualDoc.RootElement))
                throw new InvalidOperationException($"{method} did not echo the expected JSON.");
        }

        async Task<HttpClient> StartHost(Action<IMvcBuilder> configureMvc)
        {
            var builder = WebApplication.CreateBuilder();
            builder.WebHost.UseTestServer();
            builder.Logging.ClearProviders();
            configureMvc(builder.Services.AddControllers().AddApplicationPart(typeof(EchoController).Assembly));
            var app = builder.Build();
            _apps.Add(app);
            app.MapControllers();
            await app.StartAsync();
            return app.GetTestClient();
        }

        async Task<byte[]> Post(HttpClient client)
        {
            using var request = new ByteArrayContent(_body);
            request.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            using var response = await client.PostAsync(_path, request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }

        [Benchmark(Baseline = true)]
        public Task<byte[]> STJ_Reflection() => Post(_reflection);

        [Benchmark]
        public Task<byte[]> STJ_SourceGen() => Post(_stjSourceGen);

        [Benchmark]
        public Task<byte[]> JsonSrcGen_Formatter() => Post(_jsonSrcGen);

        [GlobalCleanup]
        public async Task Cleanup()
        {
            _reflection?.Dispose();
            _stjSourceGen?.Dispose();
            _jsonSrcGen?.Dispose();
            foreach (var app in _apps) await app.DisposeAsync();
        }
    }
}
