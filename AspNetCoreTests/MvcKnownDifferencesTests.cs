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

        [TestCase("""{"Id":7,"full_name":"Ada"}""", 7, "Ada")]
        [TestCase("""{"id":7,"FULL_NAME":"Ada"}""", 0, "")]
        public async Task PropertyNames_AreCaseSensitiveAndUseCSharpNamesUnlessRenamed(string json, int id, string name)
        {
            var baseline = await Post("/api/item", json, null);
            Assert.That(baseline.Status, Is.EqualTo(HttpStatusCode.OK), baseline.Body);
            using var baselineBody = JsonDocument.Parse(baseline.Body);
            Assert.That(baselineBody.RootElement.GetProperty("id").GetInt32(), Is.EqualTo(7));
            Assert.That(baselineBody.RootElement.GetProperty("name").GetString(), Is.Empty);

            var result = await Post("/api/item", json, false);
            Assert.That(result.Status, Is.EqualTo(HttpStatusCode.OK), result.Body);
            using var body = JsonDocument.Parse(result.Body);
            Assert.That(body.RootElement.GetProperty("Id").GetInt32(), Is.EqualTo(id));
            Assert.That(body.RootElement.GetProperty("full_name").GetString(), Is.EqualTo(name));
            Assert.That(body.RootElement.TryGetProperty("id", out _), Is.False);
            Assert.That(body.RootElement.TryGetProperty("Name", out _), Is.False);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task IntegerProperty_WrapsOnOverflow(bool validateJson)
        {
            const string json = """{"Id":99999999999}""";
            var baseline = await Post("/api/item", json, null);
            Assert.That(baseline.Status, Is.EqualTo(HttpStatusCode.BadRequest), baseline.Body);

            var result = await Post("/api/item", json, validateJson);
            Assert.That(result.Status, Is.EqualTo(HttpStatusCode.OK), result.Body);
            using var body = JsonDocument.Parse(result.Body);
            Assert.That(body.RootElement.GetProperty("Id").GetInt32(), Is.EqualTo(1215752191));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task IntegerProperty_RejectsQuotedNumber(bool validateJson)
        {
            const string json = """{"Id":"12"}""";
            var baseline = await Post("/api/item", json, null);
            Assert.That(baseline.Status, Is.EqualTo(HttpStatusCode.OK), baseline.Body);
            using var baselineBody = JsonDocument.Parse(baseline.Body);
            Assert.That(baselineBody.RootElement.GetProperty("id").GetInt32(), Is.EqualTo(12));

            var result = await Post("/api/item", json, validateJson);
            Assert.That(result.Status, Is.EqualTo(HttpStatusCode.BadRequest), result.Body);
        }

        [TestCase("/api/item", """garbage {"Id":1}""")]
        [TestCase("/api/struct", """garbage {"X":1}""")]
        public async Task ObjectRoot_RejectsLeadingGarbageWithoutValidation(string route, string json)
        {
            var result = await Post(route, json, false);
            Assert.That(result.Status, Is.EqualTo(HttpStatusCode.BadRequest), result.Body);
        }

        // Container roots check only the first and last delimiters: content between the first value and the
        // last matching delimiter is ignored unless ValidateJson is on.
        [TestCase("/api/value-roots/int-list", """[1]xyz]""", "[1]")]
        [TestCase("/api/value-roots/int-list", """[1],[2]""", "[1]")]
        [TestCase("/api/value-roots/int-dict", """{"a":1} {"b":2}""", """{"a":1}""")]
        // Class roots skip unquoted and single-quoted property names, and accept a missing comma.
        [TestCase("/api/item", """{Id:1}""", """{"full_name":"","Id":0}""")]
        [TestCase("/api/item", """{'Id':1}""", """{"full_name":"","Id":0}""")]
        [TestCase("/api/item", """{"Id":1 "full_name":"a"}""", """{"full_name":"a","Id":1}""")]
        public async Task DefaultMode_AcceptsMalformedBodies_ValidationRejectsThem(string route, string json, string expected)
        {
            var permissive = await Post(route, json, false);
            Assert.That(permissive.Status, Is.EqualTo(HttpStatusCode.OK), permissive.Body);
            Assert.That(permissive.Body, Is.EqualTo(expected));

            var validated = await Post(route, json, true);
            Assert.That(validated.Status, Is.EqualTo(HttpStatusCode.BadRequest), validated.Body);

            var baseline = await Post(route, json, null);
            Assert.That(baseline.Status, Is.EqualTo(HttpStatusCode.BadRequest), baseline.Body);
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
