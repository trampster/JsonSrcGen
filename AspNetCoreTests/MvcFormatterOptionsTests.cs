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

        sealed class CustomJsonCharsetInput : InputFormatter
        {
            public CustomJsonCharsetInput() => SupportedMediaTypes.Add("application/json; charset=utf-8");
            public override Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context) => throw new NotSupportedException();
        }

        sealed class CustomJsonCharsetOutput : OutputFormatter
        {
            public CustomJsonCharsetOutput() => SupportedMediaTypes.Add("application/json; charset=utf-8");
            public override Task WriteResponseBodyAsync(OutputFormatterWriteContext context) => throw new NotSupportedException();
        }

        [Test]
        public async Task Registration_PrecedesCustomJsonFormatterListingMediaTypeWithParameters()
        {
            await using var s = await Start(b => b.AddMvcOptions(o =>
            {
                o.InputFormatters.Insert(0, new CustomJsonCharsetInput());
                o.OutputFormatters.Insert(0, new CustomJsonCharsetOutput());
            }).AddJsonSrcGen());
            var options = s.Host.Services.GetRequiredService<IOptions<MvcOptions>>().Value;
            int input = options.InputFormatters.ToList().FindIndex(f => f is JsonSrcGenInputFormatter);
            int customInput = options.InputFormatters.ToList().FindIndex(f => f is CustomJsonCharsetInput);
            Assert.That(input, Is.EqualTo(customInput - 1).And.GreaterThanOrEqualTo(0));
            int output = options.OutputFormatters.ToList().FindIndex(f => f is JsonSrcGenOutputFormatter);
            int customOutput = options.OutputFormatters.ToList().FindIndex(f => f is CustomJsonCharsetOutput);
            Assert.That(output, Is.EqualTo(customOutput - 1).And.GreaterThanOrEqualTo(0));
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

        [TestCase(false, HttpStatusCode.OK)]
        [TestCase(true, HttpStatusCode.BadRequest)]
        public async Task InvalidUtf8_OnlyRejectedWhenValidateJsonIsEnabled(bool validateJson, HttpStatusCode expected)
        {
            await using var s = await Start(b =>
            {
                if (validateJson) b.AddJsonSrcGen(o => o.ValidateJson = true);
                else b.AddJsonSrcGen();
            });
            // 0xFF cannot occur in well-formed UTF-8, even inside a quoted JSON string.
            var bytes = Utf8.GetBytes("{\"Id\":1,\"full_name\":\"before!after\"}");
            bytes[Array.IndexOf(bytes, (byte)'!')] = 0xFF;
            using var content = new ByteArrayContent(bytes);
            content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json; charset=utf-8");
            using var response = await s.Client.PostAsync("/api/item", content);
            var body = await response.Content.ReadAsStringAsync();
            Assert.That(response.StatusCode, Is.EqualTo(expected), body);
            if (expected == HttpStatusCode.OK)
            {
                using var result = JsonDocument.Parse(body);
                Assert.That(result.RootElement.GetProperty("full_name").GetString(), Is.EqualTo("before\uFFFDafter"));
            }
        }

        // ---- empty body handling ----

        sealed class UnknownLengthEmpty : HttpContent
        {
            public UnknownLengthEmpty() { Headers.ContentType = MediaTypeHeaderValue.Parse("application/json"); }
            protected override Task SerializeToStreamAsync(System.IO.Stream stream, System.Net.TransportContext? context) => Task.CompletedTask;
            protected override bool TryComputeLength(out long length) { length = -1; return false; }
        }

        public enum InputMode { SystemTextJson, JsonSrcGenDefault, JsonSrcGenValidated }

        [Test]
        public async Task EmptyBodyBehavior_MatchesSystemTextJson(
            [Values("whitespace", "chunked-empty", "null", "length-zero")] string bodyKind,
            [Values] bool allowEmpty, [Values] InputMode mode)
        {
            await using var s = await Start(b =>
            {
                if (mode == InputMode.JsonSrcGenDefault) b.AddJsonSrcGen();
                if (mode == InputMode.JsonSrcGenValidated) b.AddJsonSrcGen(o => o.ValidateJson = true);
            });
            using var request = new HttpRequestMessage(HttpMethod.Post, allowEmpty ? "/api/empty-allow" : "/api/empty-disallow");
            if (bodyKind == "chunked-empty")
            {
                request.Content = new UnknownLengthEmpty();
                request.Headers.TransferEncodingChunked = true;
            }
            else
            {
                var json = bodyKind switch
                {
                    "whitespace" => " \t\r\n",
                    "null" => "null",
                    "length-zero" => "",
                    _ => throw new ArgumentOutOfRangeException(nameof(bodyKind))
                };
                var bytes = Utf8.GetBytes(json);
                request.Content = new ByteArrayContent(bytes);
                request.Content.Headers.ContentLength = bytes.Length;
                request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
            }

            using var response = await s.Client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();
            // STJ rejects a body that can have bytes but contains no JSON token.
            bool parseFailure = bodyKind is "whitespace" or "chunked-empty";
            if (allowEmpty && !parseFailure)
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);
                Assert.That(body, Is.EqualTo("null"));
            }
            else
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), body);
                using var problem = JsonDocument.Parse(body);
                var errors = problem.RootElement.GetProperty("errors");
                if (parseFailure && mode == InputMode.SystemTextJson)
                {
                    Assert.That(errors.TryGetProperty("$", out _), Is.True, body);
                }
                else
                {
                    var messages = errors.EnumerateObject().SelectMany(e => e.Value.EnumerateArray()).Select(v => v.GetString());
                    Assert.That(messages, Does.Contain(parseFailure
                        ? "The JSON request body is invalid."
                        : "A non-empty request body is required."));
                }
            }
        }
    }
}
