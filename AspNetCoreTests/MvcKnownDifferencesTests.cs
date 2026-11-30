using System.Collections.Generic;
using System.Net;
using System.Net.Http;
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
    public class DoubleHolder
    {
        public double D { get; set; }
        public float F { get; set; }
    }

    [ApiController]
    [Route("api/doubleholder")]
    public class DoubleHolderController : ControllerBase
    {
        [HttpPost] public DoubleHolder Echo(DoubleHolder value) => value;
    }

    [Json]
    public class IntHolder
    {
        public int I { get; set; }
        public List<int> LI { get; set; } = new List<int>();
    }

    [ApiController]
    [Route("api/intholder")]
    public class IntHolderController : ControllerBase
    {
        [HttpPost] public IntHolder Echo(IntHolder value) => value;
    }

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

        // Pre-existing converter behaviour: a non-numeric byte in an integer position is bound as a computed value
        // (byte - '0', so 'x' becomes 72) instead of failing. ValidateJson rejects these bodies.
        [TestCase("/api/value-roots/int-list", """[x]""", "[72]")]
        [TestCase("/api/value-roots/int-list", """[1,x]""", "[1,72]")]
        [TestCase("/api/intholder", """{"LI":[1,x,3]}""", """{"I":0,"LI":[1,72,3]}""")]
        // A trailing comma in an object is accepted too (arrays: see InvalidGrammar_AcceptedByDefaultButRejectedByValidation).
        [TestCase("/api/intholder", """{"I":1,}""", """{"I":1,"LI":[]}""")]
        public async Task IntegerPosition_NonNumericBytesAndTrailingObjectComma_BindByDefault_ValidationRejectsThem(string route, string json, string expected)
        {
            var baseline = await Post(route, json, null);
            Assert.That(baseline.Status, Is.EqualTo(HttpStatusCode.BadRequest), baseline.Body);

            var permissive = await Post(route, json, false);
            Assert.That(permissive.Status, Is.EqualTo(HttpStatusCode.OK), permissive.Body);
            Assert.That(permissive.Body, Is.EqualTo(expected));

            var validated = await Post(route, json, true);
            Assert.That(validated.Status, Is.EqualTo(HttpStatusCode.BadRequest), validated.Body);
        }

        // Valid JSON that a double cannot represent. The default JsonSrcGen mode binds Infinity and
        // the echoed response is then invalid JSON (200 with a bare Infinity). ValidateJson rejects it with a generic 400.
        static readonly string FourHundredDigits = new string('9', 400);

        [Test]
        public async Task DoubleProperty_ExponentOutOfRange_BindsInfinityByDefault_ValidationRejectsIt()
        {
            const string json = """{"D":1e999}""";
            // System.Text.Json also binds Infinity here, then fails when it writes the response (it cannot write a non-finite number): not a 400 either.
            Assert.CatchAsync(async () => await Post("/api/doubleholder", json, null));

            var permissive = await Post("/api/doubleholder", json, false);
            Assert.That(permissive.Status, Is.EqualTo(HttpStatusCode.OK), permissive.Body);
            Assert.That(permissive.Body, Does.Contain("\"D\":Infinity"));
            Assert.That(() => JsonDocument.Parse(permissive.Body), Throws.InstanceOf<JsonException>(), "the echoed body is not valid JSON");

            var validated = await Post("/api/doubleholder", json, true);
            Assert.That(validated.Status, Is.EqualTo(HttpStatusCode.BadRequest), validated.Body);
            Assert.That(validated.Body, Does.Contain("The JSON request body is invalid."));
        }

        [TestCase("D")]
        [TestCase("F")]
        public async Task FloatingPointProperty_FourHundredDigitInteger_IsRejectedByValidation(string property)
        {
            string json = "{\"" + property + "\":" + FourHundredDigits + "}";
            var validated = await Post("/api/doubleholder", json, true);
            Assert.That(validated.Status, Is.EqualTo(HttpStatusCode.BadRequest), validated.Body);
            Assert.That(validated.Body, Does.Contain("The JSON request body is invalid."));
        }

        [Test]
        public async Task FloatingPointProperty_FiniteExtremes_StillPassValidation()
        {
            const string json = """{"D":1.7976931348623157e308,"F":-3.4028235e38}""";
            var validated = await Post("/api/doubleholder", json, true);
            Assert.That(validated.Status, Is.EqualTo(HttpStatusCode.OK), validated.Body);
        }

        // Pre-existing: a fraction of "1." followed by many 9s is truncated (binds 1) for int, double and float properties, with or without validation.
        [TestCase("Id", "/api/item", false)]
        [TestCase("Id", "/api/item", true)]
        [TestCase("D", "/api/doubleholder", false)]
        [TestCase("D", "/api/doubleholder", true)]
        [TestCase("F", "/api/doubleholder", false)]
        [TestCase("F", "/api/doubleholder", true)]
        public async Task NumberWithLongFraction_BindsTruncatedToOne(string property, string route, bool validateJson)
        {
            string json = "{\"" + property + "\":1." + new string('9', 40) + "}";
            var result = await Post(route, json, validateJson);
            Assert.That(result.Status, Is.EqualTo(HttpStatusCode.OK), result.Body);
            using var body = JsonDocument.Parse(result.Body);
            Assert.That(body.RootElement.GetProperty(property).GetDouble(), Is.EqualTo(1));
        }

        // A float property is only range-checked as a double: 1e39 is finite as a double, so even ValidateJson lets it bind float Infinity.
        [TestCase(false)]
        [TestCase(true)]
        public async Task FloatProperty_ValueAboveFloatRange_BindsInfinity(bool validateJson)
        {
            var result = await Post("/api/doubleholder", """{"F":1e39}""", validateJson);
            Assert.That(result.Status, Is.EqualTo(HttpStatusCode.OK), result.Body);
            Assert.That(result.Body, Does.Contain("\"F\":Infinity"));
        }
    }
}
