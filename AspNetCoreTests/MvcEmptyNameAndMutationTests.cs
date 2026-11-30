using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using JsonSrcGen;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NUnit.Framework;

[assembly: JsonList(typeof(AspNetCoreTests.EqLen))]
[assembly: JsonDictionary(typeof(string), typeof(AspNetCoreTests.EqLen))]

namespace AspNetCoreTests
{
    // Property names all have length 4 with distinct initials.
    [Json]
    public class EqLen
    {
        public int Alfa { get; set; }
        public int Beta { get; set; }
        public int Cell { get; set; }
    }

    [Json]
    public struct EqLenStruct
    {
        public int Alfa { get; set; }
        public int Beta { get; set; }
        public int Cell { get; set; }
    }

    [ApiController]
    [Route("eqlen")]
    public class EqLenController : ControllerBase
    {
        [HttpPost("class")] public EqLen Class(EqLen value) => value;
        [HttpPost("struct")] public EqLenStruct Struct(EqLenStruct value) => value;
        [HttpPost("list")] public List<EqLen> List(List<EqLen> value) => value;
        [HttpPost("dict")] public Dictionary<string, EqLen> Dict(Dictionary<string, EqLen> value) => value;
    }

    // Empty property names ("") and bounded deterministic mutation of valid bodies:
    // the formatter must answer 200 or 400, never 500 or a dropped connection.
    public class MvcEmptyNameAndMutationTests
    {
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        static async Task<IHost> Start(bool validateJson) =>
            await new HostBuilder()
                .ConfigureWebHost(web => web
                    .UseTestServer()
                    .ConfigureServices(services => services.AddControllers()
                        .AddApplicationPart(typeof(EchoController).Assembly)
                        .AddJsonSrcGen(o => o.ValidateJson = validateJson))
                    .Configure(app =>
                    {
                        app.UseRouting();
                        app.UseEndpoints(e => e.MapControllers());
                    }))
                .StartAsync();

        static async Task<(HttpStatusCode Status, byte[] Body)> Post(HttpClient client, string url, byte[] body)
        {
            using var content = new ByteArrayContent(body);
            content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
            using var response = await client.PostAsync(url, content);
            return (response.StatusCode, await response.Content.ReadAsByteArrayAsync());
        }

        static Task<(HttpStatusCode Status, byte[] Body)> Post(HttpClient client, string url, string json) => Post(client, url, Utf8.GetBytes(json));

                const string Invalid = "The JSON request body is invalid.";

        static async Task<(HttpStatusCode Status, string Body)> PostText(HttpClient client, string url, string json)
        {
            using var content = new ByteArrayContent(Utf8.GetBytes(json));
            content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
            using var response = await client.PostAsync(url, content);
            return (response.StatusCode, await response.Content.ReadAsStringAsync());
        }

        // Valid JSON whose only property name is empty: no EqLen property matches, so the body must be rejected
        // with the generic parse error. All EqLen names have the same length, forcing the character hash path.
        [TestCase(false, "/eqlen/class", "{\"\":1}")]
        [TestCase(false, "/eqlen/struct", "{\"\":1}")]
        [TestCase(false, "/eqlen/list", "{\"\":1}")]
        [TestCase(false, "/eqlen/list", "[{\"\":1}]")]
        [TestCase(false, "/eqlen/dict", "{\"\":1}")]
        [TestCase(false, "/eqlen/dict", "{\"a\":{\"\":1}}")]
        [TestCase(true, "/eqlen/class", "{\"\":1}")]
        [TestCase(true, "/eqlen/struct", "{\"\":1}")]
        [TestCase(true, "/eqlen/list", "{\"\":1}")]
        [TestCase(true, "/eqlen/list", "[{\"\":1}]")]
        [TestCase(true, "/eqlen/dict", "{\"\":1}")]
        [TestCase(true, "/eqlen/dict", "{\"a\":{\"\":1}}")]
        public async Task EmptyPropertyName_Returns400WithGenericError(bool validateJson, string url, string json)
        {
            using var host = await Start(validateJson);
            using var client = host.GetTestClient();
            var (status, body) = await PostText(client, url, json);
            Assert.That(status, Is.EqualTo(HttpStatusCode.BadRequest), body);
            Assert.That(body, Does.Contain(Invalid));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task EqualLengthNames_StillBind(bool validateJson)
        {
            using var host = await Start(validateJson);
            using var client = host.GetTestClient();
            var (s1, b1) = await PostText(client, "/eqlen/class", "{\"Alfa\":1,\"Beta\":2,\"Cell\":3}");
            Assert.That(s1, Is.EqualTo(HttpStatusCode.OK), b1);
            Assert.That(b1, Does.Contain("\"Beta\":2"));
            var (s2, b2) = await PostText(client, "/eqlen/struct", "{\"Alfa\":1,\"Beta\":2,\"Cell\":3}");
            Assert.That(s2, Is.EqualTo(HttpStatusCode.OK), b2);
            var (s3, b3) = await PostText(client, "/eqlen/list", "[{\"Cell\":9}]");
            Assert.That(s3, Is.EqualTo(HttpStatusCode.OK), b3);
            var (s4, b4) = await PostText(client, "/eqlen/dict", "{\"a\":{\"Alfa\":7}}");
            Assert.That(s4, Is.EqualTo(HttpStatusCode.OK), b4);
        }

        // Valid seeds per endpoint.
        static readonly (string Url, string Json)[] Seeds =
        {
            ("/api/item", "{\"Id\":123,\"full_name\":\"abc\"}"),
            ("/api/outer", "{\"the_inner\":{\"Id\":1,\"full_name\":\"x\"},\"Items\":[{\"Id\":2,\"full_name\":\"y\"}]}"),
            ("/api/struct", "{\"X\":10,\"why\":-20}"),
            ("/api/list", "[{\"Id\":1,\"full_name\":\"a\"},{\"Id\":2,\"full_name\":\"b\"}]"),
            ("/api/dict", "{\"k1\":{\"Id\":1,\"full_name\":\"a\"},\"k2\":{\"Id\":2,\"full_name\":\"b\"}}"),
            ("/api/value", "12345"),
        };

        static readonly byte[][] Inserts =
        {
            Utf8.GetBytes(","), Utf8.GetBytes(":"), Utf8.GetBytes("{"), Utf8.GetBytes("}"), Utf8.GetBytes("["),
            Utf8.GetBytes("]"), Utf8.GetBytes("\""), Utf8.GetBytes("\\"), Utf8.GetBytes("0"), Utf8.GetBytes("9"),
            Utf8.GetBytes("-"), Utf8.GetBytes("+"), Utf8.GetBytes("."), Utf8.GetBytes("e"), Utf8.GetBytes("E"),
            Utf8.GetBytes("e+"), Utf8.GetBytes("1e999"), Utf8.GetBytes("\\u"), Utf8.GetBytes("\\ud800"),
            Utf8.GetBytes("\u00e9"), Utf8.GetBytes("\u4e2d"), Utf8.GetBytes("\U0001F600"),
            new byte[] { 0xFF }, new byte[] { 0xC0, 0x80 }, new byte[] { 0x80 }, new byte[] { 0xED, 0xA0, 0x80 },
            new byte[] { 0xF4, 0x90, 0x80, 0x80 }, new byte[] { 0xE2, 0x82 }, new byte[] { 0x00 },
        };

        static byte[] Mutate(byte[] seed, Random rng)
        {
            var list = new List<byte>(seed);
            switch (rng.Next(5))
            {
                case 0: // truncate
                    return seed.AsSpan(0, rng.Next(seed.Length + 1)).ToArray();
                case 1: // flip one bit/byte
                    list[rng.Next(list.Count)] ^= (byte)(1 << rng.Next(8));
                    break;
                case 2: // replace byte with random value
                    list[rng.Next(list.Count)] = (byte)rng.Next(256);
                    break;
                case 3: // insert sequence
                    list.InsertRange(rng.Next(list.Count + 1), Inserts[rng.Next(Inserts.Length)]);
                    break;
                default: // delete a byte then insert another
                    list.RemoveAt(rng.Next(list.Count));
                    list.InsertRange(rng.Next(list.Count + 1), Inserts[rng.Next(Inserts.Length)]);
                    break;
            }
            return list.ToArray();
        }

        // A 200/201 response body must always be valid JSON (e.g. never a bare Infinity token).
        static void AssertValidJson(byte[] response, string context)
        {
            try
            {
                using var document = JsonDocument.Parse(response);
            }
            catch (JsonException e)
            {
                Assert.Fail("Response is not valid JSON (" + e.Message + "): " + context + " response=" + Utf8.GetString(response));
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task MutatedBodies_OnlyYield200Or400_AndEndpointsKeepWorking(bool validateJson)
        {
            using var host = await Start(validateJson);
            using var client = host.GetTestClient();
            var rng = new Random(validateJson ? 50_001 : 50_000);
            const int perEndpoint = 400; // 6 endpoints * 400 * 2 settings = 4800 mutations
            int ok = 0, bad = 0;
            foreach (var (url, json) in Seeds)
            {
                var seed = Utf8.GetBytes(json);
                for (int i = 0; i < perEndpoint; i++)
                {
                    var body = Mutate(seed, rng);
                    var (status, response) = await Post(client, url, body);
                    Assert.That(status, Is.AnyOf(HttpStatusCode.OK, HttpStatusCode.BadRequest),
                        url + " body=" + BitConverter.ToString(body));
                    if (status == HttpStatusCode.OK || status == HttpStatusCode.Created)
                        AssertValidJson(response, url + " request=" + BitConverter.ToString(body));
                    if (status == HttpStatusCode.OK) ok++; else bad++;
                }
            }
            Assert.That(ok, Is.GreaterThan(0));
            Assert.That(bad, Is.GreaterThan(0));

            // Every endpoint must still round-trip its valid seed.
            foreach (var (url, json) in Seeds)
            {
                using var content = new ByteArrayContent(Utf8.GetBytes(json));
                content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
                using var response = await client.PostAsync(url, content);
                var text = await response.Content.ReadAsStringAsync();
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), url + " " + text);
                Assert.That(text, Is.Not.Empty);
            }
        }
    }
}




