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

namespace AspNetCoreTests
{
    // These tests record existing converter behavior, not intended JSON semantics.
    public class MvcKnownDifferencesTests
    {
        static async Task<(HttpStatusCode Status, string Body)> Post(string route, string json, bool? validateJson)
        {
            using var host = await new HostBuilder()
                .ConfigureWebHost(web => web
                    .UseTestServer()
                    .ConfigureServices(services =>
                    {
                        var mvc = services.AddControllers().AddApplicationPart(typeof(EchoController).Assembly);
                        if (validateJson == true)
                            mvc.AddJsonSrcGen(options => options.ValidateJson = true);
                        else if (validateJson == false)
                            mvc.AddJsonSrcGen();
                        // null keeps MVC's default System.Text.Json formatter as the baseline.
                    })
                    .Configure(app =>
                    {
                        app.UseRouting();
                        app.UseEndpoints(endpoints => endpoints.MapControllers());
                    }))
                .StartAsync();
            using var client = host.GetTestClient();
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(route, content);
            return (response.StatusCode, await response.Content.ReadAsStringAsync());
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task IntegerProperty_BindsOnlyTheLeadingDigitOfExponentNotation(bool validateJson)
        {
            const string json = """{"Id":1e2}""";
            var baseline = await Post("/api/item", json, null);
            Assert.That(baseline.Status, Is.EqualTo(HttpStatusCode.BadRequest), baseline.Body);

            var result = await Post("/api/item", json, validateJson);
            Assert.That(result.Status, Is.EqualTo(HttpStatusCode.OK), result.Body);
            using var body = JsonDocument.Parse(result.Body);
            Assert.That(body.RootElement.GetProperty("Id").GetInt32(), Is.EqualTo(1));
        }

        [TestCase("""{"Id":1,"ignored":"{"}""", false)]
        [TestCase("""{"Id":1,"ignored":"{"}""", true)]
        [TestCase("""{"Id":1,"ignored":"a\",b"}""", false)]
        [TestCase("""{"Id":1,"ignored":"a\",b"}""", true)]
        public async Task UnknownStringProperty_CanRejectValidJson(string json, bool validateJson)
        {
            var baseline = await Post("/api/item", json, null);
            Assert.That(baseline.Status, Is.EqualTo(HttpStatusCode.OK), baseline.Body);

            var result = await Post("/api/item", json, validateJson);
            Assert.That(result.Status, Is.EqualTo(HttpStatusCode.BadRequest), result.Body);
        }

        [TestCase("/api/item", """{"Id":1,"full_name":"a\x"}""")]
        [TestCase("/api/array", """[{"Id":1},]""")]
        public async Task InvalidGrammar_AcceptedByDefaultButRejectedByValidation(string route, string json)
        {
            var baseline = await Post(route, json, null);
            Assert.That(baseline.Status, Is.EqualTo(HttpStatusCode.BadRequest), baseline.Body);

            var permissive = await Post(route, json, false);
            Assert.That(permissive.Status, Is.EqualTo(HttpStatusCode.OK), permissive.Body);

            var validated = await Post(route, json, true);
            Assert.That(validated.Status, Is.EqualTo(HttpStatusCode.BadRequest), validated.Body);
        }
    }
}
