using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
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
    public class UnknownPropModel
    {
        public string? Name { get; set; }
        public string? Role { get; set; }
        public int Age { get; set; }
        public bool Active { get; set; }
    }

    [ApiController]
    [Route("api/unknownprop")]
    public class UnknownPropController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] UnknownPropModel model) =>
            new JsonResult(new { model.Name, model.Role, model.Age, model.Active });
    }

    // Unknown (skipped) properties.
    //
    // KNOWN SECURITY LIMITATION: the converter's SkipProperty (JsonSrcGen.Inputs) tracks only {} depth and
    // toggles string state on every quote. An unknown property whose value contains an array with a comma,
    // or a string with an escaped quote, ends the skip early or late, and the following bytes are read as
    // property names. Valid JSON can then set known properties it never names, or lose later properties.
    // This affects all JsonSrcGen deserialization, not only MVC, and ValidateJson does not help because the
    // bodies are valid JSON. The fix is a separate PR (https://github.com/trampster/JsonSrcGen/pull/77); the KnownLimitation_*
    // tests pin today's behaviour so that fix has to flip them.
    public class MvcUnknownPropertyTests
    {
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        // Relaxed escaping keeps non-ASCII characters raw and control characters short-escaped.
        static readonly JsonSerializerOptions RequestOptions = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        // Strings the current SkipProperty skips correctly: no quote or escaped quote, and braces balanced in order.
        static readonly string[] SafeStrings =
        {
            "", "{[}],:", "\\", "line\nbreak\ttab", "[[]]{{}}", "\u00e9\u4e2d", "a,b", "x:y",
        };

        static async Task<IHost> StartAsync(bool validateJson = false) =>
            await new HostBuilder()
                .ConfigureWebHost(web => web
                    .UseTestServer()
                    .ConfigureServices(s => s.AddControllers()
                        .AddApplicationPart(typeof(UnknownPropController).Assembly)
                        .AddJsonSrcGen(o => o.ValidateJson = validateJson))
                    .Configure(app =>
                    {
                        app.UseRouting();
                        app.UseEndpoints(e => e.MapControllers());
                    }))
                .StartAsync();

        static async Task<JsonElement> PostAsync(HttpClient client, string json, string ctx)
        {
            using var content = new ByteArrayContent(Utf8.GetBytes(json));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            using var resp = await client.PostAsync("/api/unknownprop", content);
            var body = Utf8.GetString(await resp.Content.ReadAsByteArrayAsync());
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK), ctx + "\n" + body);
            using var doc = JsonDocument.Parse(body);
            return doc.RootElement.Clone();
        }

        static async Task<JsonElement> PostOnceAsync(string json, bool validateJson, string ctx)
        {
            using var host = await StartAsync(validateJson);
            using var client = host.GetTestClient();
            return await PostAsync(client, json, ctx);
        }

        // Missing or wrong-typed fields fail GetProperty/GetString/GetInt32/GetBoolean instead of reading as null.
        static void AssertMatches(JsonElement actual, UnknownPropModel expected, string ctx)
        {
            AssertString(actual.GetProperty("name"), expected.Name, ctx + " Name");
            AssertString(actual.GetProperty("role"), expected.Role, ctx + " Role");
            Assert.That(actual.GetProperty("age").GetInt32(), Is.EqualTo(expected.Age), ctx + " Age");
            Assert.That(actual.GetProperty("active").GetBoolean(), Is.EqualTo(expected.Active), ctx + " Active");
        }

        static void AssertString(JsonElement e, string? expected, string ctx)
        {
            if (expected == null)
                Assert.That(e.ValueKind, Is.EqualTo(JsonValueKind.Null), ctx);
            else
            {
                Assert.That(e.ValueKind, Is.EqualTo(JsonValueKind.String), ctx);
                Assert.That(e.GetString(), Is.EqualTo(expected), ctx);
            }
        }

        static UnknownPropModel Stj(string json) => JsonSerializer.Deserialize<UnknownPropModel>(json)!;

        const string SmuggleJson = """{"Name":"bob","tags":[0,"Role"],"x":"admin"}""";

        // Pins current behaviour (security limitation): the body never names Role, yet Role binds "admin".
        // The SkipProperty fix flips this to Role == null, as System.Text.Json reads it.
        [TestCase(false)]
        [TestCase(true)]
        public async Task KnownLimitation_UnknownArrayProperty_CanSmuggleKnownProperty(bool validateJson)
        {
            var stj = Stj(SmuggleJson);
            Assert.That(stj.Name, Is.EqualTo("bob"));
            Assert.That(stj.Role, Is.Null);

            var r = await PostOnceAsync(SmuggleJson, validateJson, "smuggle");
            AssertString(r.GetProperty("name"), "bob", "Name");
            AssertString(r.GetProperty("role"), "admin", "Role (known limitation; the SkipProperty fix makes this null)");
        }

        // Pins current behaviour: the converter itself, without MVC, binds the smuggled property (string and UTF-8 input).
        [Test]
        public void KnownLimitation_UnknownArrayProperty_AffectsConverterDirectly()
        {
            var converter = new JsonConverter();
            var fromString = new UnknownPropModel();
            converter.FromJson(fromString, SmuggleJson);
            Assert.That(fromString.Role, Is.EqualTo("admin"), "string input (known limitation)");

            var fromUtf8 = new UnknownPropModel();
            converter.FromJson(fromUtf8, Utf8.GetBytes(SmuggleJson));
            Assert.That(fromUtf8.Role, Is.EqualTo("admin"), "UTF-8 input (known limitation)");
        }

        const string EscapedNameJson = """{"Name":"bob","x\":0,\"Role":"admin"}""";

        // Pins current behaviour (separate core flaw, not fixed by the SkipProperty PR): property names are read with a
        // ReadToQuote that is not escape-aware, so the unknown name x":0,"Role is split and Role binds "admin".
        // System.Text.Json reads one unknown property and leaves Role null. A core fix for property-name escapes flips this.
        [TestCase(false)]
        [TestCase(true)]
        public async Task KnownLimitation_EscapedQuoteInUnknownPropertyName_CanSmuggleKnownProperty(bool validateJson)
        {
            var stj = Stj(EscapedNameJson);
            Assert.That(stj.Name, Is.EqualTo("bob"));
            Assert.That(stj.Role, Is.Null);

            var r = await PostOnceAsync(EscapedNameJson, validateJson, "escaped property name");
            AssertString(r.GetProperty("name"), "bob", "Name");
            AssertString(r.GetProperty("role"), "admin", "Role (known limitation; a core property-name escape fix makes this null)");

            var converter = new JsonConverter();
            var fromString = new UnknownPropModel();
            converter.FromJson(fromString, EscapedNameJson);
            Assert.That(fromString.Role, Is.EqualTo("admin"), "string input (known limitation; a core fix makes this null)");

            var fromUtf8 = new UnknownPropModel();
            converter.FromJson(fromUtf8, Utf8.GetBytes(EscapedNameJson));
            Assert.That(fromUtf8.Role, Is.EqualTo("admin"), "UTF-8 input (known limitation; a core fix makes this null)");
        }

        const string ArrayOfObjectsOverwrite = """{"Name":"root","children":[{"Name":"a"},{"Name":"b"}]}""";
        const string ArrayOfObjectsLoss = """{"Name":"root","children":[{"Age":1},{"Age":2}],"Role":"user","Age":5}""";

        // Pins current behaviour: in the converter, a known name inside an unknown array of objects overwrites the
        // real top-level value, and the object ends early so later properties are lost (string and UTF-8 input).
        [TestCase(false)]
        [TestCase(true)]
        public void KnownLimitation_UnknownArrayOfObjects_ConverterOverwritesAndLosesProperties(bool utf8)
        {
            var converter = new JsonConverter();
            void Read(UnknownPropModel m, string json)
            {
                if (utf8) converter.FromJson(m, Utf8.GetBytes(json));
                else converter.FromJson(m, json);
            }

            Assert.That(Stj(ArrayOfObjectsOverwrite).Name, Is.EqualTo("root"));
            var overwritten = new UnknownPropModel();
            Read(overwritten, ArrayOfObjectsOverwrite);
            Assert.That(overwritten.Name, Is.EqualTo("b"), "Name (known limitation; the SkipProperty fix makes this \"root\")");

            var stj = Stj(ArrayOfObjectsLoss);
            Assert.That(stj.Role, Is.EqualTo("user"));
            Assert.That(stj.Age, Is.EqualTo(5));
            var lost = new UnknownPropModel();
            Read(lost, ArrayOfObjectsLoss);
            Assert.That(lost.Name, Is.EqualTo("root"));
            Assert.That(lost.Role, Is.Null, "Role (known limitation; the fix makes this \"user\")");
            Assert.That(lost.Age, Is.EqualTo(2), "Age (known limitation; the fix makes this 5)");
        }

        // Pins current behaviour: through MVC the formatter sees content after the early end of the object and returns
        // 400, so these valid bodies are rejected (System.Text.Json accepts them). The fix makes them 200.
        [TestCase(ArrayOfObjectsOverwrite, false)]
        [TestCase(ArrayOfObjectsOverwrite, true)]
        [TestCase(ArrayOfObjectsLoss, false)]
        [TestCase(ArrayOfObjectsLoss, true)]
        public async Task KnownLimitation_UnknownArrayOfObjects_RejectedByMvc(string json, bool validateJson)
        {
            Assert.That(Stj(json).Name, Is.EqualTo("root"));
            using var host = await StartAsync(validateJson);
            using var client = host.GetTestClient();
            using var content = new ByteArrayContent(Utf8.GetBytes(json));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            using var resp = await client.PostAsync("/api/unknownprop", content);
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await resp.Content.ReadAsStringAsync());
        }

        // Pins current behaviour: an escaped quote in an unknown string flips the string state, so later properties are lost.
        [TestCase("""{"Name":"bob","note":"\"","Role":"admin"}""", "bob", false)]
        [TestCase("""{"Name":"bob","note":"\"","Role":"admin"}""", "bob", true)]
        [TestCase("""{"x":"a\"b","Role":"admin","Name":"bob"}""", null, false)]
        [TestCase("""{"x":"a\"b","Role":"admin","Name":"bob"}""", null, true)]
        public async Task KnownLimitation_EscapedQuoteInUnknownString_LosesLaterProperties(string json, string? name, bool validateJson)
        {
            var stj = Stj(json);
            Assert.That(stj.Name, Is.EqualTo("bob"));
            Assert.That(stj.Role, Is.EqualTo("admin"));

            var r = await PostOnceAsync(json, validateJson, "escaped quote");
            AssertString(r.GetProperty("name"), name, "Name");
            AssertString(r.GetProperty("role"), null, "Role (known limitation; the fix makes this \"admin\")");
        }

        // Only values the current SkipProperty handles: scalars, safe strings and nested objects without arrays.
        // Arrays and strings with quotes are covered by the KnownLimitation_* tests above.
        static object? UnknownValue(Random r, int depth)
        {
            switch (r.Next(depth >= 3 ? 5 : 6))
            {
                case 0: return null;
                case 1: return r.Next(-1000, 1000);
                case 2: return r.Next(2) == 0;
                case 3: return Math.Round(r.NextDouble() * 100, 3);
                case 4: return SafeStrings[r.Next(SafeStrings.Length)];
                default:
                {
                    var dict = new Dictionary<string, object?>();
                    int n = r.Next(0, 4);
                    for (int i = 0; i < n; i++)
                        dict[i + "_" + SafeStrings[r.Next(SafeStrings.Length)]] = UnknownValue(r, depth + 1);
                    return dict;
                }
            }
        }

        [Test]
        public async Task UnknownScalarsAndNestedObjectsMatchCaseSensitiveStj()
        {
            using var host = await StartAsync();
            using var client = host.GetTestClient();
            var r = new Random(20240607);
            // Case variants of known names are unknown to a case-sensitive reader.
            string[] unknownKeys = { "name", "role", "age", "active", "NAME", "tags", "children", "Nam", "Names" };
            string[] ordinary = { "alice", "bob", "root", "Admin", "x1" };

            for (int i = 0; i < 2000; i++)
            {
                var entries = new List<KeyValuePair<string, object?>>();
                if (r.Next(10) < 8) entries.Add(new("Name", ordinary[r.Next(ordinary.Length)] + i));
                if (r.Next(10) < 6) entries.Add(new("Role", r.Next(4) == 0 ? null : ordinary[r.Next(ordinary.Length)]));
                if (r.Next(10) < 7) entries.Add(new("Age", r.Next(-5000, 5000)));
                if (r.Next(10) < 7) entries.Add(new("Active", r.Next(2) == 0));
                var used = new HashSet<string>();
                for (int u = r.Next(1, 5); u > 0; u--)
                {
                    var key = r.Next(3) == 0 ? "u" + u + "_" + i : unknownKeys[r.Next(unknownKeys.Length)];
                    if (used.Add(key)) entries.Add(new(key, UnknownValue(r, 0)));
                }
                for (int k = entries.Count - 1; k > 0; k--)
                {
                    int j = r.Next(k + 1);
                    (entries[k], entries[j]) = (entries[j], entries[k]);
                }
                var obj = new Dictionary<string, object?>();
                foreach (var e in entries) obj.Add(e.Key, e.Value);
                var json = JsonSerializer.Serialize(obj, RequestOptions);

                var expected = JsonSerializer.Deserialize<UnknownPropModel>(json)!;
                var ctx = "case " + i + ": " + json;
                AssertMatches(await PostAsync(client, json, ctx), expected, ctx);
            }
        }
    }
}
