using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using JsonSrcGen;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NUnit.Framework;

namespace AspNetCoreTests
{
    [Json]
    public class LongAfterString
    {
        public string A { get; set; } = "";
        public long X { get; set; }
    }

    [ApiController]
    [Route("api/utf16")]
    public class Utf16OutputController : ControllerBase
    {
        [HttpGet("long-after-string/{length}")]
        public LongAfterString Get(int length, [FromQuery] string fill = "a") => new LongAfterString
        {
            A = string.Concat(Enumerable.Repeat(fill, length)),
            X = long.MinValue,
        };
    }

    // Non-UTF-8 responses (UTF-16 through Accept-Charset) are transcoded from the converter's UTF-8 output. They used to be
    // written by JsonStringBuilder (ToJson), which reserves 19 characters before a long although long.MinValue needs 20, so
    // the value could be dropped silently ({"A":"...","X":}) depending on where the builder had to grow.
    public class MvcUtf16OutputTests
    {
        IHost _host = null!;
        HttpClient _client = null!;

        [OneTimeSetUp]
        public async Task SetUp()
        {
            _host = await new HostBuilder()
                .ConfigureWebHost(web => web
                    .UseTestServer()
                    .ConfigureServices(services => services.AddControllers()
                        .AddApplicationPart(typeof(EchoController).Assembly)
                        .AddJsonSrcGen())
                    .Configure(app =>
                    {
                        app.UseRouting();
                        app.UseEndpoints(e => e.MapControllers());
                    }))
                .StartAsync();
            _client = _host.GetTestClient();
        }

        [OneTimeTearDown]
        public async Task TearDown()
        {
            _client.Dispose();
            await _host.StopAsync();
            _host.Dispose();
        }

        async Task<(HttpResponseMessage Response, string Text)> GetUtf16(string url)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.AcceptCharset.Add(new StringWithQualityHeaderValue("utf-16"));
            var response = await _client.SendAsync(request);
            var bytes = await response.Content.ReadAsByteArrayAsync();
            return (response, Encoding.Unicode.GetString(bytes));
        }

        static void AssertExactValues(string text, string expectedA)
        {
            var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(text));
            string? a = null; long? x = null;
            Assert.That(reader.Read() && reader.TokenType == JsonTokenType.StartObject, Is.True, text);
            while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
            {
                string name = reader.GetString()!;
                Assert.That(reader.Read(), Is.True, text);
                switch (name)
                {
                    case "A": a = reader.GetString(); break;
                    case "X": x = reader.GetInt64(); break;
                    default: Assert.Fail("Unexpected property " + name + ": " + text); break;
                }
            }
            Assert.That(reader.TokenType, Is.EqualTo(JsonTokenType.EndObject), text);
            Assert.That(reader.Read(), Is.False, text);
            Assert.That(a, Is.EqualTo(expectedA), text);
            Assert.That(x, Is.EqualTo(long.MinValue), text);
        }

        [Test]
        public async Task Utf16Response_LongMinValueAfterStringsOfEveryLength_IsExact()
        {
            for (int length = 0; length <= 64; length++)
            {
                var (response, text) = await GetUtf16("/api/utf16/long-after-string/" + length);
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), text);
                Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
                Assert.That(response.Content.Headers.ContentType?.CharSet, Is.EqualTo("utf-16").IgnoreCase);
                AssertExactValues(text, new string('a', length));
            }
        }

        // Deterministic version of the test above, in-process: each length runs on a fresh thread whose converter builders were
        // first sized by one fixed response (as on MVC's pooled threads), which made the old ToJson-based UTF-16 path drop
        // long.MinValue for one of these lengths (see the test below).
        [Test]
        public void Utf16Write_LongMinValueAfterStringsOfEveryLength_OnPresizedBuilders_IsExact()
        {
            var converter = new JsonConverter();
            int index = JsonSrcGenMvcDispatch.GetTypeIndex(typeof(LongAfterString));
            Assert.That(index, Is.GreaterThanOrEqualTo(0));
            for (int length = 0; length <= 400; length++)
            {
                string text = "";
                Exception? error = null;
                var thread = new System.Threading.Thread(() =>
                {
                    try
                    {
                        var warm = new LongAfterString { A = new string('w', 64), X = 1 };
                        converter.ToJson(warm);
                        converter.ToJsonUtf8(warm);
                        var context = new Microsoft.AspNetCore.Http.DefaultHttpContext();
                        var body = new System.IO.MemoryStream();
                        context.Response.Body = body;
                        JsonSrcGenMvcDispatch.Write(context.Response, index, new LongAfterString { A = new string('a', length), X = long.MinValue }, Encoding.Unicode);
                        context.Response.BodyWriter.FlushAsync().AsTask().GetAwaiter().GetResult();
                        text = Encoding.Unicode.GetString(body.ToArray());
                    }
                    catch (Exception e) { error = e; }
                });
                thread.Start();
                thread.Join();
                Assert.That(error, Is.Null, error?.ToString());
                AssertExactValues(text, new string('a', length));
            }
        }

        // Multibyte and surrogate-pair characters across the transcoder's chunk boundaries.
        [TestCase("\u00e9", 5000)]
        [TestCase("\U0001F600", 4095)]
        [TestCase("a\U0001F600", 2731)]
        [TestCase("\u4e2d", 10000)]
        public async Task Utf16Response_MultibyteAcrossChunks_IsExact(string fill, int repeat)
        {
            var (response, text) = await GetUtf16("/api/utf16/long-after-string/" + repeat + "?fill=" + Uri.EscapeDataString(fill));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), text.Length > 200 ? text.Substring(0, 200) : text);
            Assert.That(response.Content.Headers.ContentType?.CharSet, Is.EqualTo("utf-16").IgnoreCase);
            AssertExactValues(text, string.Concat(Enumerable.Repeat(fill, repeat)));
        }

        [Test]
        public void ConverterToJson_StillDropsLongMinValue_PreExistingStringBuilderBug()
        {
            // Why the MVC path no longer uses ToJson. Direct ToJson callers are still affected (JsonStringBuilder is unchanged).
            // The value is dropped when exactly 19 characters are free before it. Building the same document shape with growing
            // lengths never gets there (the closing brace of the previous length grows the buffer first), but a thread whose
            // builder was sized by an earlier, different response does, as MVC's pooled threads are. Each length therefore runs
            // on a fresh thread whose builder is first sized by one fixed response.
            var converter = new JsonConverter();
            var dropped = new System.Collections.Generic.List<string>();
            for (int length = 0; length <= 400; length++)
            {
                string text = "";
                var thread = new System.Threading.Thread(() =>
                {
                    converter.ToJson(new LongAfterString { A = new string('w', 64), X = 1 });
                    text = converter.ToJson(new LongAfterString { A = new string('a', length), X = long.MinValue }).ToString();
                });
                thread.Start();
                thread.Join();
                if (!text.Contains("-9223372036854775808")) dropped.Add(text);
            }
            TestContext.Out.WriteLine(string.Join(System.Environment.NewLine, dropped));
            Assert.That(dropped, Is.Not.Empty, "JsonStringBuilder no longer drops long.MinValue; the README known-difference note can go.");
        }
    }
}
