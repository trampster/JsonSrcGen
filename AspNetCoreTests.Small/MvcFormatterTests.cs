using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using JsonSrcGen;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NUnit.Framework;

namespace AspNetCoreTests.Small
{
    public class MvcFormatterTests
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

        // The renamed properties must be read and written by the generated formatters.
        [TestCase("item", "item_name", "\"bob\"")]
        [TestCase("point", "x_coordinate", "42")]
        public async Task SmallRoot_RoundTrips_WithJsonName(string route, string property, string value)
        {
            using var content = new StringContent($"{{\"{property}\":{value}}}", Encoding.UTF8, "application/json");
            using var response = await _client.PostAsync("/api/" + route, content);
            var body = await response.Content.ReadAsStringAsync();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);
            using var expected = JsonDocument.Parse(value);
            using var actual = JsonDocument.Parse(body);
            Assert.That(JsonElement.DeepEquals(expected.RootElement, actual.RootElement.GetProperty(property)), Is.True, body);
        }

        async Task<HttpStatusCode> PostStatus(string url, string json)
        {
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await _client.PostAsync(url, content);
            return response.StatusCode;
        }

        [TestCase("node", false)]
        [TestCase("node-list", true)]
        public async Task RecursiveRoots_UseSystemTextJson_AndRecoverAfterBadInput(string route, bool list)
        {
            const string invalid = "{\"label\":42}";
            var url = "/api/" + route;
            Assert.That(await PostStatus(url, list ? "[" + invalid + "]" : invalid), Is.EqualTo(HttpStatusCode.BadRequest));

            const string node = "{\"label\":\"root\",\"child\":{\"label\":\"leaf\"}}";
            using var content = new StringContent(list ? "[" + node + "]" : node, Encoding.UTF8, "application/json");
            using var response = await _client.PostAsync(url, content);
            var body = await response.Content.ReadAsStringAsync();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);
            using var json = JsonDocument.Parse(body);
            var root = json.RootElement;
            if (list)
            {
                Assert.That(root.GetArrayLength(), Is.EqualTo(1));
                root = root[0];
            }
            Assert.That(root.GetProperty("label").GetString(), Is.EqualTo("root"));
            Assert.That(root.GetProperty("child").GetProperty("label").GetString(), Is.EqualTo("leaf"));
            Assert.That(root.TryGetProperty("node_label", out _), Is.False);
        }

        [Test]
        public async Task NullableStruct_RoundTrips_AndNullIsNoContent()
        {
            using var content = new StringContent("{\"x_coordinate\":7}", Encoding.UTF8, "application/json");
            using var response = await _client.PostAsync("/api/nullable-point", content);
            var body = await response.Content.ReadAsStringAsync();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);
            Assert.That(JsonDocument.Parse(body).RootElement.GetProperty("x_coordinate").GetInt32(), Is.EqualTo(7));
            Assert.That(await PostStatus("/api/nullable-point", "null"), Is.EqualTo(HttpStatusCode.NoContent));
        }
    }
}
