using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using JsonSrcGen;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using NUnit.Framework;

namespace AspNetCoreTests
{
    public class MvcFormatterOptionsTests
    {
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        sealed class Server : IAsyncDisposable
        {
            public IHost Host = null!;
            public HttpClient Client = null!;

            public async ValueTask DisposeAsync()
            {
                Client.Dispose();
                await Host.StopAsync();
                Host.Dispose();
            }
        }

        static async Task<Server> Start(Action<IMvcBuilder> add)
        {
            var host = await new HostBuilder()
                .ConfigureWebHost(web => web
                    .UseTestServer()
                    .ConfigureServices(services => add(services.AddControllers().AddApplicationPart(typeof(EchoController).Assembly)))
                    .Configure(app =>
                    {
                        app.UseRouting();
                        app.UseEndpoints(e => e.MapControllers());
                    }))
                .StartAsync();
            return new Server { Host = host, Client = host.GetTestClient() };
        }

        static async Task<(HttpResponseMessage Response, string Body)> Post(Server s, string url, string json)
        {
            var content = new ByteArrayContent(Utf8.GetBytes(json));
            content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
            var response = await s.Client.PostAsync(url, content);
            return (response, await response.Content.ReadAsStringAsync());
        }

        [TestCase(true, 1, HttpStatusCode.BadRequest)]
        [TestCase(true, 2, HttpStatusCode.OK)]
        [TestCase(false, 1, HttpStatusCode.OK)]
        public async Task MaxDepth_OnlyLimitsValidatedJson(bool validateJson, int maxDepth, HttpStatusCode expected)
        {
            await using var s = await Start(b => b.AddJsonSrcGen(o =>
            {
                o.ValidateJson = validateJson;
                o.MaxDepth = maxDepth;
            }));
            // An acyclic JsonSrcGen root with exactly two nested JSON objects.
            var (response, body) = await Post(s, "/api/outer", "{\"the_inner\":{\"Id\":2,\"full_name\":\"nested\"}}");
            using (response)
            {
                Assert.That(response.StatusCode, Is.EqualTo(expected), body);
                if (expected == HttpStatusCode.OK)
                {
                    using var result = JsonDocument.Parse(body);
                    Assert.That(result.RootElement.GetProperty("the_inner").GetProperty("full_name").GetString(), Is.EqualTo("nested"));
                }
            }
        }

        [Test]
        public async Task ValidateJson_RejectsExtraClosingDelimiter_InArray()
        {
            await using var s = await Start(b => b.AddJsonSrcGen(o => o.ValidateJson = true));
            var r = await Post(s, "/api/array", "[{\"Id\":1,\"full_name\":\"a\"}]]");
            Assert.That(r.Response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), r.Body);
        }

        // ---- registration ----

        [Test]
        public async Task DoubleAddJsonSrcGen_RegistersSingleInstance_DirectlyBeforeSystemTextJson()
        {
            await using var s = await Start(b => b.AddJsonSrcGen().AddJsonSrcGen());
            var options = s.Host.Services.GetRequiredService<IOptions<MvcOptions>>().Value;

            var input = options.InputFormatters.ToList();
            Assert.That(input.OfType<JsonSrcGenInputFormatter>().Count(), Is.EqualTo(1));
            int i = input.FindIndex(f => f is JsonSrcGenInputFormatter);
            Assert.That(input[i + 1], Is.InstanceOf<SystemTextJsonInputFormatter>());

            var output = options.OutputFormatters.ToList();
            Assert.That(output.OfType<JsonSrcGenOutputFormatter>().Count(), Is.EqualTo(1));
            int o = output.FindIndex(f => f is JsonSrcGenOutputFormatter);
            Assert.That(output[o + 1], Is.InstanceOf<SystemTextJsonOutputFormatter>());
            foreach (var type in new[] { typeof(HttpNoContentOutputFormatter), typeof(StringOutputFormatter), typeof(StreamOutputFormatter) })
            {
                int p = output.FindIndex(f => f.GetType() == type);
                Assert.That(p, Is.GreaterThanOrEqualTo(0), type.Name + " missing");
                Assert.That(p, Is.LessThan(o), type.Name);
            }
            Assert.That(i, Is.GreaterThanOrEqualTo(0));
            Assert.That(o, Is.GreaterThanOrEqualTo(0));

            var ok = await Post(s, "/api/item", "{\"Id\":1,\"full_name\":\"a\"}");
            Assert.That(ok.Response.StatusCode, Is.EqualTo(HttpStatusCode.OK), ok.Body);
        }

        [Test]
        public async Task SecondConfigure_UsesTheFirstFormattersOptions()
        {
            await using var s = await Start(b => b.AddJsonSrcGen(o => o.MaxDepth = 1)
                .AddJsonSrcGen(o => o.ValidateJson = true));
            var response = await Post(s, "/api/outer", "{\"the_inner\":{\"Id\":3}}");
            Assert.That(response.Response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Body);
        }

        sealed class CustomJsonInput : InputFormatter
        {
            public CustomJsonInput() => SupportedMediaTypes.Add("application/json");
            public override Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context) => throw new NotSupportedException();
        }

        sealed class CustomJsonOutput : OutputFormatter
        {
            public CustomJsonOutput() => SupportedMediaTypes.Add("application/json");
            public override Task WriteResponseBodyAsync(OutputFormatterWriteContext context) => throw new NotSupportedException();
        }

        [Test]
        public async Task Registration_PrecedesFirstCustomJsonFormatter()
        {
            await using var s = await Start(b => b.AddMvcOptions(o =>
            {
                o.InputFormatters.Insert(0, new CustomJsonInput());
                o.OutputFormatters.Insert(0, new CustomJsonOutput());
            }).AddJsonSrcGen());
            var options = s.Host.Services.GetRequiredService<IOptions<MvcOptions>>().Value;
            Assert.That(options.InputFormatters[0], Is.InstanceOf<JsonSrcGenInputFormatter>());
            Assert.That(options.OutputFormatters[0], Is.InstanceOf<JsonSrcGenOutputFormatter>());
            Assert.That(options.InputFormatters[1], Is.InstanceOf<CustomJsonInput>());
            Assert.That(options.OutputFormatters[1], Is.InstanceOf<CustomJsonOutput>());
        }

        [Test]
        public void GeneratedFormatterTypes_AreInternal_WithBothConstructors()
        {
            foreach (var type in new[] { typeof(JsonSrcGenInputFormatter), typeof(JsonSrcGenOutputFormatter), typeof(JsonSrcGenFormatterOptions) })
            {
                Assert.That(type.IsPublic, Is.False, type.Name);
                Assert.That(type.Namespace, Is.EqualTo("JsonSrcGen"));
            }
            foreach (var type in new[] { typeof(JsonSrcGenInputFormatter), typeof(JsonSrcGenOutputFormatter) })
            {
                var ctors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
                Assert.That(ctors.Any(c => c.GetParameters().Length == 0), Is.True, type.Name);
                Assert.That(ctors.Any(c => c.GetParameters().Select(p => p.ParameterType).SequenceEqual(new[] { typeof(JsonSrcGenFormatterOptions) })), Is.True, type.Name);
            }
        }

        // ---- ValidateJson ----

        [Test]
        public async Task ValidateJson_RejectsTrailingComma_InClass()
        {
            await using var s = await Start(b => b.AddJsonSrcGen(o => o.ValidateJson = true));
            var bad = await Post(s, "/api/item", "{\"Id\":1,\"full_name\":\"a\",}");
            Assert.That(bad.Response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), bad.Body);
            var good = await Post(s, "/api/item", "{\"Id\":1,\"full_name\":\"a\"}");
            Assert.That(good.Response.StatusCode, Is.EqualTo(HttpStatusCode.OK), good.Body);
        }

        // ---- empty bodies of unknown length ----

        sealed class UnknownLengthEmpty : HttpContent
        {
            public UnknownLengthEmpty() { Headers.ContentType = MediaTypeHeaderValue.Parse("application/json"); }
            protected override Task SerializeToStreamAsync(System.IO.Stream stream, System.Net.TransportContext? context) => Task.CompletedTask;
            protected override bool TryComputeLength(out long length) { length = -1; return false; }
        }

        [Test]
        public async Task EmptyUnknownLengthBody_AllowEmpty_YieldsDefaultValue()
        {
            await using var s = await Start(b => b.AddJsonSrcGen());
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/empty-allow") { Content = new UnknownLengthEmpty() };
            request.Headers.TransferEncodingChunked = true;
            var response = await s.Client.SendAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo("null"));
        }

        [Test]
        public async Task EmptyUnknownLengthBody_DisallowEmpty_Returns400()
        {
            await using var s = await Start(b => b.AddJsonSrcGen());
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/empty-disallow") { Content = new UnknownLengthEmpty() };
            request.Headers.TransferEncodingChunked = true;
            var response = await s.Client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), body);
            Assert.That(body, Does.Not.Contain("The JSON request body is invalid."), "empty body must be NoValue, not a parse failure");
        }
    }
}
