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

    public class MvcUnknownPropertyTests
    {
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        // Relaxed escaping keeps quotes as backslash-escaped (\") rather than \u0022.
        static readonly JsonSerializerOptions RequestOptions = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        static readonly string[] Structural =
        {
            "", "{[}],:", "a\"b", "\\", "\\\"", "\"},{\"Role\":\"x", "\"Name\":\"evil\"",
            "line\nbreak\ttab", "[[]]{{}}", "\u00e9\u4e2d",
        };

        static async Task<IHost> StartAsync() =>
            await new HostBuilder()
                .ConfigureWebHost(web => web
                    .UseTestServer()
                    .ConfigureServices(s => s.AddControllers()
                        .AddApplicationPart(typeof(UnknownPropController).Assembly)
                        .AddJsonSrcGen())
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

        [Test]
        public async Task SuppliedCorrectedFixtures()
        {
            using var host = await StartAsync();
            using var client = host.GetTestClient();

            const string json1 = "{\"Name\":\"bob\",\"tags\":[0,\"Role\"],\"x\":\"admin\"}";
            var stj1 = JsonSerializer.Deserialize<UnknownPropModel>(json1)!;
            Assert.That(stj1.Name, Is.EqualTo("bob"));
            Assert.That(stj1.Role, Is.Null);
            var r1 = await PostAsync(client, json1, "fixture1");
            AssertString(r1.GetProperty("name"), "bob", "fixture1 Name");
            AssertString(r1.GetProperty("role"), null, "fixture1 Role");
            AssertMatches(r1, stj1, "fixture1");

            const string json2 = "{\"Name\":\"root\",\"children\":[{\"Name\":\"a\"},{\"Name\":\"b\"}]}";
            var stj2 = JsonSerializer.Deserialize<UnknownPropModel>(json2)!;
            Assert.That(stj2.Name, Is.EqualTo("root"));
            var r2 = await PostAsync(client, json2, "fixture2");
            AssertString(r2.GetProperty("name"), "root", "fixture2 Name");
            AssertMatches(r2, stj2, "fixture2");
        }

        static object? UnknownValue(Random r, int depth)
        {
            switch (r.Next(depth >= 3 ? 5 : 8))
            {
                case 0: return null;
                case 1: return r.Next(-1000, 1000);
                case 2: return r.Next(2) == 0;
                case 3: return Math.Round(r.NextDouble() * 100, 3);
                case 4: return Structural[r.Next(Structural.Length)];
                case 5:
                {
                    var list = new List<object?>();
                    for (int n = r.Next(0, 4); n > 0; n--) list.Add(UnknownValue(r, depth + 1));
                    return list;
                }
                default:
                {
                    var dict = new Dictionary<string, object?>();
                    int n = r.Next(0, 4);
                    for (int i = 0; i < n; i++)
                        dict[i + "_" + Structural[r.Next(Structural.Length)]] = UnknownValue(r, depth + 1);
                    return dict;
                }
            }
        }

        [Test]
        public async Task GeneratedUnknownPropertiesMatchCaseSensitiveStj()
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
