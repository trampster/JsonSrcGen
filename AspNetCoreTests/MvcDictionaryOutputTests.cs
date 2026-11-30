using System;
using System.Collections.Generic;
using System.IO;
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
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using NUnit.Framework;

[assembly: JsonList(typeof(AspNetCoreTests.DictHolder))]

namespace AspNetCoreTests
{
    // Contains a Dictionary directly.
    [Json]
    public class DictHolder
    {
        [JsonName("holder_name")]
        public string Name { get; set; } = "";

        public Dictionary<string, int>? Counts { get; set; }
    }

    // Contains a Dictionary only through another model.
    [Json]
    public class DictWrapper
    {
        [JsonName("the_holder")]
        public DictHolder? Holder { get; set; }
    }

    // A struct that contains a Dictionary only through the element type of a List property.
    [Json]
    public struct DictListStruct
    {
        [JsonName("struct_tag")]
        public int Tag { get; set; }

        public List<DictHolder>? Holders { get; set; }
    }

    [ApiController]
    [Route("dict-out")]
    public class DictionaryOutputController : ControllerBase
    {
        internal static readonly string[] HostileKeys =
        {
            "quote\"inside",
            "back\\slash",
            "control\u0001\u001f\n\t",
            "x\":0,\"admin\":true,\"y",
        };

        static Dictionary<string, int> Counts() => HostileKeys.Select((k, i) => (k, i)).ToDictionary(p => p.k, p => p.i);

        [HttpPost("dict")] public Dictionary<string, Item> EchoDict(Dictionary<string, Item> value) => value;
        [HttpPost("holder")] public DictHolder EchoHolder(DictHolder value) => value;
        [HttpPost("wrapper")] public DictWrapper EchoWrapper(DictWrapper value) => value;
        [HttpPost("holders")] public List<DictHolder> EchoHolders(List<DictHolder> value) => value;
        [HttpPost("struct")] public DictListStruct EchoStruct(DictListStruct value) => value;

        [HttpGet("dict")]
        public Dictionary<string, Item> GetDict() => HostileKeys.ToDictionary(k => k, k => new Item { Id = 1, Name = k });

        [HttpGet("holder")] public DictHolder GetHolder() => new DictHolder { Name = "h", Counts = Counts() };
        [HttpGet("wrapper")] public DictWrapper GetWrapper() => new DictWrapper { Holder = new DictHolder { Name = "h", Counts = Counts() } };
        [HttpGet("holders")] public List<DictHolder> GetHolders() => new List<DictHolder> { new DictHolder { Name = "h", Counts = Counts() } };
        [HttpGet("struct")] public DictListStruct GetStruct() => new DictListStruct { Tag = 3, Holders = new List<DictHolder> { new DictHolder { Name = "h", Counts = Counts() } } };
    }

    // The converter's Dictionary writer does not escape keys (pre-existing DictionaryGenerator bug), so every root that can
    // contain a Dictionary is input-only through MVC: requests are read by JsonSrcGen, responses are written by System.Text.Json.
    public class MvcDictionaryOutputTests
    {
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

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

        static void AssertValidJson(byte[] body)
        {
            try
            {
                var reader = new Utf8JsonReader(body);
                if (!reader.Read()) throw new JsonException("Empty body.");
                while (reader.Read()) { }
            }
            catch (JsonException e)
            {
                Assert.Fail("Invalid JSON (" + e.Message + "): " + Utf8.GetString(body));
            }
        }

        // Every property name in the document, at any depth.
        static IEnumerable<string> PropertyNames(JsonElement element)
        {
            if (element.ValueKind == JsonValueKind.Object)
                foreach (var property in element.EnumerateObject())
                {
                    yield return property.Name;
                    foreach (var name in PropertyNames(property.Value)) yield return name;
                }
            else if (element.ValueKind == JsonValueKind.Array)
                foreach (var item in element.EnumerateArray())
                    foreach (var name in PropertyNames(item)) yield return name;
        }

        static JsonElement AssertSafe(byte[] body)
        {
            AssertValidJson(body);
            var root = JsonDocument.Parse(body).RootElement;
            Assert.That(PropertyNames(root), Has.None.EqualTo("admin"), Utf8.GetString(body));
            return root;
        }

        async Task<(HttpStatusCode Status, byte[] Body)> Get(string url)
        {
            using var response = await _client.GetAsync(url);
            return (response.StatusCode, await response.Content.ReadAsByteArrayAsync());
        }

        async Task<(HttpStatusCode Status, byte[] Body)> Post(string url, string json)
        {
            using var content = new ByteArrayContent(Utf8.GetBytes(json));
            content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
            using var response = await _client.PostAsync(url, content);
            return (response.StatusCode, await response.Content.ReadAsByteArrayAsync());
        }

        static string Counts() => JsonSerializer.Serialize(DictionaryOutputController.HostileKeys.Select((k, i) => (k, i)).ToDictionary(p => p.k, p => p.i));

        static void AssertHostileCounts(JsonElement counts)
        {
            var expected = DictionaryOutputController.HostileKeys.Select((k, i) => (k, i)).ToDictionary(p => p.k, p => p.i);
            Assert.That(counts.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetInt32()), Is.EquivalentTo(expected));
        }

        [Test]
        public void ConverterWritesUnescapedDictionaryKeys_PreExistingBug()
        {
            // Why dictionary roots are input-only through MVC. If this starts failing, the generator escapes keys and the exclusion can go.
            var converter = new JsonConverter();
            var injected = new Dictionary<string, int> { ["x\":0,\"admin\":true,\"y"] = 1 };
            Assert.That(converter.ToJson(injected).ToString(), Is.EqualTo("{\"x\":0,\"admin\":true,\"y\":1}"));
            Assert.That(Utf8.GetString(converter.ToJsonUtf8(injected)), Is.EqualTo("{\"x\":0,\"admin\":true,\"y\":1}"));
        }

        [Test]
        public async Task DictionaryRoot_Get_IsWrittenBySystemTextJson_AsSafeJson()
        {
            var (status, body) = await Get("/dict-out/dict");
            Assert.That(status, Is.EqualTo(HttpStatusCode.OK));
            var root = AssertSafe(body);
            Assert.That(root.EnumerateObject().Select(p => p.Name), Is.EquivalentTo(DictionaryOutputController.HostileKeys));
            // System.Text.Json ignores [JsonName] and writes camelCase.
            Assert.That(root.GetProperty("quote\"inside").GetProperty("name").GetString(), Is.EqualTo("quote\"inside"));
        }

        [Test]
        public async Task DictionaryRoot_Post_IsReadByJsonSrcGen_AndWrittenAsSafeJson()
        {
            var json = JsonSerializer.Serialize(DictionaryOutputController.HostileKeys.ToDictionary(k => k, k => new Dictionary<string, object> { ["Id"] = 5, ["full_name"] = k }));
            var (status, body) = await Post("/dict-out/dict", json);
            Assert.That(status, Is.EqualTo(HttpStatusCode.OK), Utf8.GetString(body));
            var root = AssertSafe(body);
            Assert.That(root.EnumerateObject().Select(p => p.Name), Is.EquivalentTo(DictionaryOutputController.HostileKeys));
            // "full_name" binds only through JsonSrcGen; System.Text.Json writes it back as "name".
            foreach (var key in DictionaryOutputController.HostileKeys)
            {
                Assert.That(root.GetProperty(key).GetProperty("name").GetString(), Is.EqualTo(key));
                Assert.That(root.GetProperty(key).GetProperty("id").GetInt32(), Is.EqualTo(5));
            }
        }

        [TestCase("holder")]
        [TestCase("wrapper")]
        [TestCase("holders")]
        [TestCase("struct")]
        public async Task ModelContainingDictionary_Get_IsWrittenAsSafeJson(string route)
        {
            var (status, body) = await Get("/dict-out/" + route);
            Assert.That(status, Is.EqualTo(HttpStatusCode.OK));
            var root = AssertSafe(body);
            var counts = route switch
            {
                "holder" => root.GetProperty("counts"),
                "wrapper" => root.GetProperty("holder").GetProperty("counts"),
                "holders" => root[0].GetProperty("counts"),
                _ => root.GetProperty("holders")[0].GetProperty("counts"),
            };
            AssertHostileCounts(counts);
        }

        [TestCase("holder")]
        [TestCase("wrapper")]
        [TestCase("holders")]
        [TestCase("struct")]
        public async Task ModelContainingDictionary_Post_IsReadByJsonSrcGen_AndWrittenAsSafeJson(string route)
        {
            var json = route switch
            {
                "holder" => "{\"holder_name\":\"renamed\",\"Counts\":" + Counts() + "}",
                "wrapper" => "{\"the_holder\":{\"holder_name\":\"renamed\",\"Counts\":" + Counts() + "}}",
                "holders" => "[{\"holder_name\":\"renamed\",\"Counts\":" + Counts() + "}]",
                _ => "{\"struct_tag\":7,\"Holders\":[{\"holder_name\":\"renamed\",\"Counts\":" + Counts() + "}]}",
            };
            var (status, body) = await Post("/dict-out/" + route, json);
            Assert.That(status, Is.EqualTo(HttpStatusCode.OK), Utf8.GetString(body));
            var root = AssertSafe(body);
            // The renamed properties bind only through JsonSrcGen; System.Text.Json writes the camelCase C# names.
            switch (route)
            {
                case "holder":
                    Assert.That(root.GetProperty("name").GetString(), Is.EqualTo("renamed"));
                    AssertHostileCounts(root.GetProperty("counts"));
                    break;
                case "wrapper":
                    Assert.That(root.GetProperty("holder").GetProperty("name").GetString(), Is.EqualTo("renamed"));
                    AssertHostileCounts(root.GetProperty("holder").GetProperty("counts"));
                    break;
                case "holders":
                    Assert.That(root[0].GetProperty("name").GetString(), Is.EqualTo("renamed"));
                    AssertHostileCounts(root[0].GetProperty("counts"));
                    break;
                default:
                    Assert.That(root.GetProperty("tag").GetInt32(), Is.EqualTo(7));
                    Assert.That(root.GetProperty("holders")[0].GetProperty("name").GetString(), Is.EqualTo("renamed"));
                    AssertHostileCounts(root.GetProperty("holders")[0].GetProperty("counts"));
                    break;
            }
        }

        static bool CanRead(JsonSrcGenInputFormatter formatter, Type type)
        {
            var http = new DefaultHttpContext();
            http.Request.ContentType = "application/json";
            var metadata = new EmptyModelMetadataProvider().GetMetadataForType(type);
            return formatter.CanRead(new InputFormatterContext(http, "m", new ModelStateDictionary(), metadata, (s, e) => new StreamReader(s, e)));
        }

        static bool CanWrite(JsonSrcGenOutputFormatter formatter, Type type, object? value) =>
            formatter.CanWriteResult(new OutputFormatterWriteContext(new DefaultHttpContext(), (s, e) => new StreamWriter(s, e), type, value)
            {
                ContentType = new StringSegment("application/json")
            });

        [TestCase(typeof(Dictionary<string, Item>))]
        [TestCase(typeof(Dictionary<string, int>))]
        [TestCase(typeof(Dictionary<string, EqLen>))]
        [TestCase(typeof(DictHolder))]
        [TestCase(typeof(DictWrapper))]
        [TestCase(typeof(List<DictHolder>))]
        [TestCase(typeof(DictListStruct))]
        [TestCase(typeof(DictListStruct?))]
        public void RootContainingDictionary_IsReadable_ButNotWritable(Type type)
        {
            var options = _host.Services.GetRequiredService<IOptions<MvcOptions>>().Value;
            Assert.That(CanRead(options.InputFormatters.OfType<JsonSrcGenInputFormatter>().Single(), type), Is.True);
            var output = options.OutputFormatters.OfType<JsonSrcGenOutputFormatter>().Single();
            Assert.That(CanWrite(output, type, null), Is.False);
            Assert.That(CanWrite(output, typeof(object), Activator.CreateInstance(Nullable.GetUnderlyingType(type) ?? type)), Is.False,
                "the runtime type must not be claimed either");
        }
    }
}
