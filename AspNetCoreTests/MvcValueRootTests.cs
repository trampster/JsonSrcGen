using System;
using System.Collections.Generic;
using System.Globalization;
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
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using NUnit.Framework;

// Every scalar type the generator supports as a JsonValue root (int and string are declared in Controllers.cs).
[assembly: JsonValue(typeof(bool))]
[assembly: JsonValue(typeof(bool?))]
[assembly: JsonValue(typeof(char))]
[assembly: JsonValue(typeof(byte))]
[assembly: JsonValue(typeof(byte?))]
[assembly: JsonValue(typeof(short))]
[assembly: JsonValue(typeof(short?))]
[assembly: JsonValue(typeof(ushort))]
[assembly: JsonValue(typeof(ushort?))]
[assembly: JsonValue(typeof(int?))]
[assembly: JsonValue(typeof(uint))]
[assembly: JsonValue(typeof(uint?))]
[assembly: JsonValue(typeof(long))]
[assembly: JsonValue(typeof(long?))]
[assembly: JsonValue(typeof(ulong))]
[assembly: JsonValue(typeof(ulong?))]
[assembly: JsonValue(typeof(float))]
[assembly: JsonValue(typeof(float?))]
[assembly: JsonValue(typeof(double))]
[assembly: JsonValue(typeof(double?))]
[assembly: JsonValue(typeof(decimal))]
[assembly: JsonValue(typeof(decimal?))]
[assembly: JsonValue(typeof(DateTime))]
[assembly: JsonValue(typeof(DateTime?))]
[assembly: JsonValue(typeof(DateTimeOffset))]
[assembly: JsonValue(typeof(DateTimeOffset?))]
[assembly: JsonValue(typeof(Guid))]
[assembly: JsonValue(typeof(Guid?))]
[assembly: JsonList(typeof(int))]
[assembly: JsonDictionary(typeof(string), typeof(int))]

namespace AspNetCoreTests
{
    [Json]
    public class GuidItem
    {
        public Guid Id { get; set; }
        public Guid? Maybe { get; set; }
    }

    static class ValueRootSamples
    {
        // Output samples for every JsonValue root the formatter writes. Guid and Guid? are excluded from output dispatch.
        internal static readonly Dictionary<string, (Type Type, object Value)> Writable = new Dictionary<string, (Type, object)>
        {
            ["bool-true"] = (typeof(bool), true),
            ["bool-false"] = (typeof(bool), false),
            ["nullable-bool"] = (typeof(bool?), false),
            ["char-a"] = (typeof(char), 'a'),
            ["char-quote"] = (typeof(char), '"'),
            ["char-backslash"] = (typeof(char), '\\'),
            ["char-newline"] = (typeof(char), '\n'),
            ["char-nonascii"] = (typeof(char), '\u00e9'),
            ["byte-min"] = (typeof(byte), byte.MinValue),
            ["byte-max"] = (typeof(byte), byte.MaxValue),
            ["nullable-byte"] = (typeof(byte?), (byte)7),
            ["short-min"] = (typeof(short), short.MinValue),
            ["short-max"] = (typeof(short), short.MaxValue),
            ["nullable-short"] = (typeof(short?), (short)-7),
            ["ushort-max"] = (typeof(ushort), ushort.MaxValue),
            ["nullable-ushort"] = (typeof(ushort?), (ushort)7),
            ["int-min"] = (typeof(int), int.MinValue),
            ["int-max"] = (typeof(int), int.MaxValue),
            ["nullable-int"] = (typeof(int?), -7),
            ["uint-max"] = (typeof(uint), uint.MaxValue),
            ["nullable-uint"] = (typeof(uint?), 7u),
            ["long-min"] = (typeof(long), long.MinValue),
            ["long-max"] = (typeof(long), long.MaxValue),
            ["nullable-long"] = (typeof(long?), -7L),
            ["ulong-max"] = (typeof(ulong), ulong.MaxValue),
            ["nullable-ulong"] = (typeof(ulong?), 7UL),
            ["float-min"] = (typeof(float), float.MinValue),
            ["float-max"] = (typeof(float), float.MaxValue),
            ["float-epsilon"] = (typeof(float), float.Epsilon),
            ["float-smallest-normal"] = (typeof(float), -1.17549435E-38f),
            ["float-fraction"] = (typeof(float), 0.1f),
            ["nullable-float"] = (typeof(float?), 1.5f),
            ["double-min"] = (typeof(double), double.MinValue),
            ["double-max"] = (typeof(double), double.MaxValue),
            ["double-epsilon"] = (typeof(double), double.Epsilon),
            ["double-24-chars"] = (typeof(double), -2.2250738585072014E-308),
            ["double-fraction"] = (typeof(double), 0.1),
            ["nullable-double"] = (typeof(double?), -1.5),
            ["decimal-min"] = (typeof(decimal), decimal.MinValue),
            ["decimal-max"] = (typeof(decimal), decimal.MaxValue),
            ["decimal-31-chars"] = (typeof(decimal), -7.9228162514264337593543950335m),
            ["decimal-tiny"] = (typeof(decimal), 0.0000000000000000000000000001m),
            ["nullable-decimal"] = (typeof(decimal?), 1.25m),
            ["datetime-utc"] = (typeof(DateTime), new DateTime(2020, 1, 2, 3, 4, 5, 678, DateTimeKind.Utc)),
            ["datetime-unspecified"] = (typeof(DateTime), new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Unspecified)),
            ["nullable-datetime"] = (typeof(DateTime?), new DateTime(1999, 12, 31, 23, 59, 59, DateTimeKind.Utc)),
            ["datetimeoffset"] = (typeof(DateTimeOffset), new DateTimeOffset(2020, 1, 2, 3, 4, 5, TimeSpan.FromMinutes(330))),
            ["nullable-datetimeoffset"] = (typeof(DateTimeOffset?), new DateTimeOffset(2020, 1, 2, 3, 4, 5, TimeSpan.FromHours(-8))),
            ["string-escapes"] = (typeof(string), "a\"b\\c/\n\r\t\b\f\u0001\u001f\u007f\u00e9\u4e2d\U0001F600"),
        };

        internal static readonly Guid Guid = Guid.Parse("12141618-1a1c-1e10-1214-161812345678");

        internal static readonly Dictionary<string, (Type Type, object Value)> NonFinite = new Dictionary<string, (Type, object)>
        {
            ["double-nan"] = (typeof(double), double.NaN),
            ["double-positive-infinity"] = (typeof(double), double.PositiveInfinity),
            ["double-negative-infinity"] = (typeof(double), double.NegativeInfinity),
            ["float-nan"] = (typeof(float), float.NaN),
            ["float-positive-infinity"] = (typeof(float), float.PositiveInfinity),
        };
    }

    [ApiController]
    [Route("api/value-roots")]
    public class ValueRootsController : ControllerBase
    {
        static ObjectResult Json((Type Type, object Value) sample)
        {
            var result = new ObjectResult(sample.Value) { DeclaredType = sample.Type };
            result.ContentTypes.Add("application/json"); // Keeps StringOutputFormatter from claiming string roots.
            return result;
        }

        [HttpGet("sample/{name}")] public ObjectResult Sample(string name) => Json(ValueRootSamples.Writable[name]);
        [HttpGet("nonfinite/{name}")] public ObjectResult NonFinite(string name) => Json(ValueRootSamples.NonFinite[name]);

        [HttpGet("guid")] public Guid GetGuid() => ValueRootSamples.Guid;
        [HttpGet("nullable-guid")] public Guid? GetNullableGuid() => ValueRootSamples.Guid;
        [HttpPost("guid")] public ContentResult PostGuid([FromBody] Guid value) => Content(value.ToString("D"));
        [HttpPost("nullable-guid")] public ContentResult PostNullableGuid([FromBody] Guid? value) => Content(value?.ToString("D") ?? "null");
        [HttpPost("guid-item")] public GuidItem EchoGuidItem(GuidItem value) => value;

        [HttpPost("double")] public ContentResult PostDouble([FromBody] double value) => Content(value.ToString("R", CultureInfo.InvariantCulture));
        [HttpPost("nullable-double")] public ContentResult PostNullableDouble([FromBody] double? value) => Content(value?.ToString("R", CultureInfo.InvariantCulture) ?? "null");
        [HttpPost("float")] public ContentResult PostFloat([FromBody] float value) => Content(value.ToString("R", CultureInfo.InvariantCulture));
        [HttpPost("nullable-float")] public ContentResult PostNullableFloat([FromBody] float? value) => Content(value?.ToString("R", CultureInfo.InvariantCulture) ?? "null");
        [HttpPost("decimal")] public ContentResult PostDecimal([FromBody] decimal value) => Content(value.ToString(CultureInfo.InvariantCulture));
        [HttpPost("nullable-decimal")] public ContentResult PostNullableDecimal([FromBody] decimal? value) => Content(value?.ToString(CultureInfo.InvariantCulture) ?? "null");

        [HttpPost("char")] public ContentResult PostChar([FromBody] char value) => Content(((int)value).ToString(CultureInfo.InvariantCulture));

        [HttpPost("int-list")] public List<int> EchoIntList([FromBody] List<int> value) => value;
        [HttpPost("int-dict")] public Dictionary<string, int> EchoIntDict([FromBody] Dictionary<string, int> value) => value;
    }

    public class MvcValueRootTests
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

        JsonSrcGenOutputFormatter OutputFormatter =>
            _host.Services.GetRequiredService<IOptions<MvcOptions>>().Value.OutputFormatters.OfType<JsonSrcGenOutputFormatter>().Single();

        JsonSrcGenInputFormatter InputFormatter =>
            _host.Services.GetRequiredService<IOptions<MvcOptions>>().Value.InputFormatters.OfType<JsonSrcGenInputFormatter>().Single();

        bool CanWrite(Type type, object? value)
        {
            var context = new OutputFormatterWriteContext(new DefaultHttpContext(), (s, e) => new System.IO.StreamWriter(s, e), type, value)
            {
                ContentType = new StringSegment("application/json")
            };
            return OutputFormatter.CanWriteResult(context);
        }

        bool CanRead(Type type)
        {
            var http = new DefaultHttpContext();
            http.Request.ContentType = "application/json";
            var metadata = new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider().GetMetadataForType(type);
            return InputFormatter.CanRead(new InputFormatterContext(http, "m", new Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary(),
                metadata, (s, e) => new System.IO.StreamReader(s, e)));
        }

        async Task<(HttpStatusCode Status, string? MediaType, byte[] Body)> Get(string url)
        {
            using var response = await _client.GetAsync(url);
            return (response.StatusCode, response.Content.Headers.ContentType?.MediaType, await response.Content.ReadAsByteArrayAsync());
        }

        async Task<(HttpStatusCode Status, string Body)> Post(string url, string json)
        {
            using var content = new ByteArrayContent(Encoding.UTF8.GetBytes(json));
            content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
            using var response = await _client.PostAsync(url, content);
            return (response.StatusCode, await response.Content.ReadAsStringAsync());
        }

        // Throws JsonException unless the body is exactly one syntactically valid JSON value.
        static void ReadSingleValue(byte[] body)
        {
            var reader = new Utf8JsonReader(body);
            if (!reader.Read()) throw new JsonException("Empty body.");
            while (reader.Read()) { }
        }

        static IEnumerable<string> WritableSamples => ValueRootSamples.Writable.Keys;

        [Test]
        public void Samples_CoverEveryWritableJsonValueRoot()
        {
            var expected = new[]
            {
                typeof(bool), typeof(bool?), typeof(char), typeof(byte), typeof(byte?), typeof(short), typeof(short?),
                typeof(ushort), typeof(ushort?), typeof(int), typeof(int?), typeof(uint), typeof(uint?), typeof(long), typeof(long?),
                typeof(ulong), typeof(ulong?), typeof(float), typeof(float?), typeof(double), typeof(double?), typeof(decimal), typeof(decimal?),
                typeof(DateTime), typeof(DateTime?), typeof(DateTimeOffset), typeof(DateTimeOffset?), typeof(string),
            };
            Assert.That(ValueRootSamples.Writable.Values.Select(v => v.Type).Distinct(), Is.EquivalentTo(expected));
        }

        [TestCaseSource(nameof(WritableSamples))]
        public async Task JsonValueRoot_IsWrittenByJsonSrcGen_AsValidJson(string name)
        {
            var (type, value) = ValueRootSamples.Writable[name];
            Assert.That(CanWrite(type, value), Is.True, "JsonSrcGen should write this root");

            var (status, mediaType, body) = await Get("/api/value-roots/sample/" + name);
            Assert.That(status, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(mediaType, Is.EqualTo("application/json"));
            string text = Encoding.UTF8.GetString(body);
            Assert.DoesNotThrow(() => ReadSingleValue(body), text);
            Assert.That(JsonSerializer.Deserialize(body, type), Is.EqualTo(value), text);
        }

        [TestCase(typeof(Guid))]
        [TestCase(typeof(Guid?))]
        public void GuidRoots_AreReadButNotWritten(Type type)
        {
            Assert.That(CanRead(type), Is.True);
            Assert.That(CanWrite(type, ValueRootSamples.Guid), Is.False);
            Assert.That(CanWrite(typeof(object), ValueRootSamples.Guid), Is.False, "a boxed Guid must not be claimed by its runtime type");
        }

        [Test]
        public void GuidRoot_ConverterOmitsClosingQuote_PreExistingBug()
        {
            // Why Guid roots are excluded from output dispatch. If this starts failing, the generator was fixed and the exclusion can go.
            var converter = new JsonConverter();
            Assert.That(Encoding.UTF8.GetString(converter.ToJsonUtf8(ValueRootSamples.Guid)), Is.EqualTo("\"12141618-1a1c-1e10-1214-161812345678"));
            Assert.That(converter.ToJson(ValueRootSamples.Guid).ToString(), Is.EqualTo("\"12141618-1a1c-1e10-1214-161812345678"));
            // A JsonValue(typeof(Guid?)) root's own writer is correct, but without that declaration a Guid? action maps to the
            // Guid root, so both are excluded from output dispatch.
            Assert.That(Encoding.UTF8.GetString(converter.ToJsonUtf8((Guid?)ValueRootSamples.Guid)), Is.EqualTo("\"12141618-1a1c-1e10-1214-161812345678\""));
        }

        [TestCase("/api/value-roots/guid")]
        [TestCase("/api/value-roots/nullable-guid")]
        public async Task GuidRoot_Output_FallsThroughToSystemTextJson(string url)
        {
            var (status, mediaType, body) = await Get(url);
            Assert.That(status, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(mediaType, Is.EqualTo("application/json"));
            Assert.DoesNotThrow(() => ReadSingleValue(body));
            Assert.That(Encoding.UTF8.GetString(body), Is.EqualTo("\"12141618-1a1c-1e10-1214-161812345678\""));
        }

        [TestCase("/api/value-roots/guid", "\"12141618-1a1c-1e10-1214-161812345678\"", "12141618-1a1c-1e10-1214-161812345678")]
        [TestCase("/api/value-roots/guid", " \"00000000-0000-0000-0000-000000000000\" ", "00000000-0000-0000-0000-000000000000")]
        [TestCase("/api/value-roots/nullable-guid", "\"ffffffff-ffff-ffff-ffff-ffffffffffff\"", "ffffffff-ffff-ffff-ffff-ffffffffffff")]
        [TestCase("/api/value-roots/nullable-guid", "null", "null")]
        public async Task GuidRoot_Input_IsReadByJsonSrcGen(string url, string json, string expected)
        {
            var (status, body) = await Post(url, json);
            Assert.That(status, Is.EqualTo(HttpStatusCode.OK), body);
            Assert.That(body, Is.EqualTo(expected));
        }

        [TestCase("/api/value-roots/guid", "\"not-a-guid\"")]
        [TestCase("/api/value-roots/guid", "12")]
        [TestCase("/api/value-roots/guid", "\"12141618-1a1c-1e10-1214-161812345678\" 1")]
        public async Task GuidRoot_InvalidInput_Returns400(string url, string json)
        {
            var (status, body) = await Post(url, json);
            Assert.That(status, Is.EqualTo(HttpStatusCode.BadRequest), body);
        }

        [Test]
        public async Task GuidProperty_WithBytes12To18_RoundTripsThroughMvc()
        {
            const string json = "{\"Id\":\"12141618-1a1c-1e10-1214-161812345678\",\"Maybe\":\"18161412-1018-1614-1210-181614121018\"}";
            Assert.That(CanWrite(typeof(GuidItem), null), Is.True);
            var (status, body) = await Post("/api/value-roots/guid-item", json);
            Assert.That(status, Is.EqualTo(HttpStatusCode.OK), body);
            Assert.That(body, Is.EqualTo(json));
        }

        [TestCase("/api/value-roots/double", "1e999")]
        [TestCase("/api/value-roots/double", "-1e999")]
        [TestCase("/api/value-roots/nullable-double", "1e999")]
        [TestCase("/api/value-roots/float", "1e999")]
        [TestCase("/api/value-roots/float", "1e39")]
        [TestCase("/api/value-roots/float", "-3.5e38")]
        [TestCase("/api/value-roots/nullable-float", "1e39")]
        [TestCase("/api/value-roots/decimal", "1e999")]
        [TestCase("/api/value-roots/decimal", "1e29")]
        [TestCase("/api/value-roots/nullable-decimal", "1e999")]
        public async Task NonFiniteNumberRoot_Returns400(string url, string json)
        {
            var (status, body) = await Post(url, json);
            Assert.That(status, Is.EqualTo(HttpStatusCode.BadRequest), body);
        }

        [TestCase("/api/value-roots/double", "1.7976931348623157e308", "1.7976931348623157E+308")]
        [TestCase("/api/value-roots/double", "-0.5", "-0.5")]
        [TestCase("/api/value-roots/nullable-double", "null", "null")]
        [TestCase("/api/value-roots/float", "3.4e38", "3.4E+38")]
        [TestCase("/api/value-roots/float", "1.5", "1.5")]
        [TestCase("/api/value-roots/decimal", "79228162514264337593543950335", "79228162514264337593543950335")]
        [TestCase("/api/value-roots/decimal", "1.25", "1.25")]
        public async Task FiniteNumberRoot_IsAccepted(string url, string json, string expected)
        {
            var (status, body) = await Post(url, json);
            Assert.That(status, Is.EqualTo(HttpStatusCode.OK), body);
            Assert.That(body, Is.EqualTo(expected));
        }

        [Test]
        public async Task CharRoot_InvalidUtf8_Returns400WithGenericError()
        {
            using var content = new ByteArrayContent(new byte[] { 0x22, 0xFF, 0x22 });
            content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
            using var response = await _client.PostAsync("/api/value-roots/char", content);
            var body = await response.Content.ReadAsStringAsync();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), body);
            Assert.That(body, Does.Contain("The JSON request body is invalid."));

            var (status, ok) = await Post("/api/value-roots/char", "\"A\"");
            Assert.That(status, Is.EqualTo(HttpStatusCode.OK), ok);
            Assert.That(ok, Is.EqualTo("65"));
        }

        // The converter writes non-finite numbers as bare tokens, which are not valid JSON. Non-finite double and float roots
        // are therefore left to the next formatter: System.Text.Json's default settings refuse to write them.
        [TestCase("double-nan", "NaN")]
        [TestCase("double-positive-infinity", "Infinity")]
        [TestCase("double-negative-infinity", "-Infinity")]
        [TestCase("float-nan", "NaN")]
        [TestCase("float-positive-infinity", "Infinity")]
        public async Task NonFiniteNumberRoot_Output_FallsThroughToSystemTextJson(string name, string converterText)
        {
            var (type, value) = ValueRootSamples.NonFinite[name];
            Assert.That(CanWrite(type, value), Is.False, "JsonSrcGen must not write a non-finite root");
            var nullable = typeof(Nullable<>).MakeGenericType(type);
            Assert.That(CanWrite(nullable, value), Is.False, "nor through its Nullable<T> root");
            Assert.That(CanWrite(typeof(object), value), Is.False, "nor through its runtime type");

            // Why: the converter's own output for the value.
            var converter = new JsonConverter();
            var bytes = type == typeof(double) ? converter.ToJsonUtf8((double)value).ToArray() : converter.ToJsonUtf8((float)value).ToArray();
            Assert.That(Encoding.UTF8.GetString(bytes), Is.EqualTo(converterText));

            // System.Text.Json throws while writing, so the request fails instead of returning invalid JSON with HTTP 200.
            HttpStatusCode? status = null;
            byte[] body = Array.Empty<byte>();
            Exception? error = null;
            try { (status, _, body) = await Get("/api/value-roots/nonfinite/" + name); }
            catch (Exception e) { error = e; }
            if (error == null) Assert.That(status, Is.EqualTo(HttpStatusCode.InternalServerError), Encoding.UTF8.GetString(body));
            else Assert.That(error.ToString(), Does.Contain("cannot be written as valid JSON").Or.Contain("JsonSerializerOptions.NumberHandling"), error.ToString());
        }

        [TestCase(typeof(double), 1.5)]
        [TestCase(typeof(double?), -0.0)]
        [TestCase(typeof(float), 1.5f)]
        public void FiniteNumberRoot_IsStillWrittenByJsonSrcGen(Type type, object value)
        {
            Assert.That(CanWrite(type, value), Is.True);
        }
    }
}
