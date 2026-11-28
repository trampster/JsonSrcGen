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
    }
}
