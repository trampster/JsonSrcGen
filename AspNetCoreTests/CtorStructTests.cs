using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using JsonSrcGen;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NUnit.Framework;

namespace AspNetCoreTests
{
    public class CtorStructTests
    {
        [TestCase("{\"Value\":7}", "\"Marker\":42")]
        [TestCase("{\"Marker\":5,\"Value\":7}", "\"Marker\":5")]
        public async Task StructWithExplicitParameterlessConstructor_RunsConstructorBeforeBinding(string json, string expected)
        {
            using var host = await new HostBuilder()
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
            using var client = host.GetTestClient();
            using var content = new ByteArrayContent(new UTF8Encoding(false).GetBytes(json));
            content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
            using var response = await client.PostAsync("/api/ctor-struct", content);
            var body = await response.Content.ReadAsStringAsync();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);
            Assert.That(body, Does.Contain(expected));
            Assert.That(body, Does.Contain("\"Value\":7"));
        }
    }
}
