using System;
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

namespace AspNetCoreTests
{
    public class MvcFormatterTests
    {
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
        const string Multibyte = "\u00e9\u4e2d\U0001F600";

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

        // ---- helpers ----

        sealed class Reply
        {
            public HttpResponseMessage Response = null!;
            public byte[] Bytes = null!;
            public long? DeclaredLength; // read from the headers before the body was buffered
            public string Text(Encoding? e = null) => (e ?? Utf8).GetString(Bytes);
            public JsonElement Json(Encoding? e = null) => JsonDocument.Parse(Text(e)).RootElement;
        }

        async Task<Reply> Send(HttpMethod method, string url, HttpContent? content = null, Action<HttpRequestMessage>? configure = null)
        {
            var request = new HttpRequestMessage(method, url) { Content = content };
            configure?.Invoke(request);
            var response = await _client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
            var declared = response.Content.Headers.ContentLength;
            return new Reply { Response = response, DeclaredLength = declared, Bytes = await response.Content.ReadAsByteArrayAsync() };
        }

        Task<Reply> Post(string url, string json) => Send(HttpMethod.Post, url, new ByteArrayContent(Utf8.GetBytes(json)).Json());

        static void AssertOk(Reply r) => Assert.That(r.Response.StatusCode, Is.EqualTo(HttpStatusCode.OK), r.Text());

        static void AssertJsonResponseWithoutContentLength(Reply r, string charset = "utf-8")
        {
            Assert.That(r.Response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
            Assert.That(r.Response.Content.Headers.ContentType?.CharSet, Is.EqualTo(charset).IgnoreCase);
            Assert.That(r.DeclaredLength, Is.Null, "The formatter must not set Content-Length");
        }

        sealed class FragmentedContent : HttpContent
        {
            readonly byte[] _data;
            readonly int _chunk;

            public FragmentedContent(byte[] data, int chunk, string contentType)
            {
                _data = data;
                _chunk = chunk;
                Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
            }

            protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context)
            {
                for (int offset = 0; offset < _data.Length; offset += _chunk)
                {
                    await stream.WriteAsync(_data, offset, Math.Min(_chunk, _data.Length - offset));
                    await stream.FlushAsync();
                    await Task.Yield();
                }
            }

            protected override bool TryComputeLength(out long length)
            {
                length = -1; // unknown length
                return false;
            }
        }

        static string ListJson(int count) =>
            "[" + string.Join(",", Enumerable.Range(0, count).Select(i => "{\"Id\":" + i + ",\"full_name\":\"item-" + i + "\"}")) + "]";

        // ---- round trips; renamed properties prove the generated formatters ran ----

        [TestCase("/api/required", "value")]
        [TestCase("/api/obsolete-ctor", "value")]
        [TestCase("/api/initialized-required", "wire_value")]
        public async Task ConstructorEligibility_SelectsInputFormatter_AndKeepsGeneratedOutput(string path, string inputName)
        {
            var r = await Post(path, "{\"" + inputName + "\":37}");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("wire_value").GetInt32(), Is.EqualTo(37));
        }

        [Test]
        public async Task Class_RoundTrips_WithJsonName()
        {
            var r = await Post("/api/item", "{\"Id\":7,\"full_name\":\"bob\"}");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("Id").GetInt32(), Is.EqualTo(7));
            Assert.That(r.Json().GetProperty("full_name").GetString(), Is.EqualTo("bob"));
            Assert.That(r.Json().TryGetProperty("Name", out _), Is.False, "System.Text.Json naming leaked");
        }

        [Test]
        public async Task Class_CodeName_IsNotReadOnInput()
        {
            var r = await Post("/api/item", "{\"Id\":7,\"Name\":\"bob\"}"); // System.Text.Json would bind this
            AssertOk(r);
            Assert.That(r.Json().GetProperty("full_name").GetString(), Is.EqualTo(""));
        }

        [Test]
        public async Task Struct_RoundTrips()
        {
            var r = await Post("/api/struct", "{\"X\":3,\"why\":4}");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("X").GetInt32(), Is.EqualTo(3));
            Assert.That(r.Json().GetProperty("why").GetInt32(), Is.EqualTo(4));
        }

        [Test]
        public async Task ReadonlyStruct_IsWritten()
        {
            var r = await Send(HttpMethod.Get, "/api/readonly-struct");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("X").GetInt32(), Is.EqualTo(1));
            Assert.That(r.Json().GetProperty("why").GetInt32(), Is.EqualTo(2));
        }

        [TestCase("list")]
        [TestCase("array")]
        public async Task Collections_RoundTrip(string route)
        {
            var r = await Post("/api/" + route, "[{\"Id\":1,\"full_name\":\"a\"},{\"Id\":2,\"full_name\":\"b\"}]");
            AssertOk(r);
            Assert.That(r.Json().GetArrayLength(), Is.EqualTo(2));
            Assert.That(r.Json()[1].GetProperty("full_name").GetString(), Is.EqualTo("b"));
        }

        [Test]
        public async Task Dictionary_RoundTrips()
        {
            var r = await Post("/api/dict", "{\"k1\":{\"Id\":1,\"full_name\":\"a\"},\"k2\":{\"Id\":2,\"full_name\":\"b\"}}");
            AssertOk(r);
            // Read by JsonSrcGen ("full_name"); written by System.Text.Json ("name"), because dictionary roots are input-only.
            Assert.That(r.Json().GetProperty("k2").GetProperty("name").GetString(), Is.EqualTo("b"));
        }

        [Test]
        public async Task JsonValue_RoundTrips()
        {
            var r = await Post("/api/value", "12345");
            AssertOk(r);
            Assert.That(r.Text(), Is.EqualTo("12345"));
        }

        [Test]
        public async Task NestedDto_RoundTrips()
        {
            var r = await Post("/api/outer", "{\"the_inner\":{\"Id\":1,\"full_name\":\"in\"},\"Items\":[{\"Id\":2,\"full_name\":\"x\"}]}");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("the_inner").GetProperty("full_name").GetString(), Is.EqualTo("in"));
            Assert.That(r.Json().GetProperty("Items")[0].GetProperty("Id").GetInt32(), Is.EqualTo(2));
        }

        [Test]
        public async Task ManyRoots_AreAllResolved()
        {
            var r = await Post("/api/root", "{\"V\":99}");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("V").GetInt32(), Is.EqualTo(99));
        }

        [Test]
        public async Task FrozenDictionaryRoot_RoundTrips_WithJsonName()
        {
            var r = await Post("/api/root09", "{\"root_value\":99}");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("root_value").GetInt32(), Is.EqualTo(99));
        }

        [TestCase("node", false)]
        [TestCase("node-list", true)]
        public async Task RecursiveRoots_UseSystemTextJson_AndRecoverAfterBadInput(string route, bool list)
        {
            const string valid = "{\"label\":\"root\",\"child\":{\"label\":\"leaf\"}}";
            const string invalid = "{\"label\":42}";
            var url = "/api/" + route;
            var bad = await Post(url, list ? "[" + invalid + "]" : invalid);
            Assert.That(bad.Response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), bad.Text());

            // Use the same client and host after the bounded type mismatch.
            var good = await Post(url, list ? "[" + valid + "]" : valid);
            AssertOk(good);
            var root = good.Json();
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
        public async Task RecursionThroughListMember_UsesSystemTextJson_AndRecoversAfterBadInput()
        {
            var bad = await Post("/api/tree", "{\"label\":42}");
            Assert.That(bad.Response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), bad.Text());

            var r = await Post("/api/tree", "{\"label\":\"root\",\"children\":[{\"label\":\"leaf\"}]}");
            AssertOk(r);
            var tree = r.Json();
            Assert.That(tree.GetProperty("label").GetString(), Is.EqualTo("root"));
            Assert.That(tree.GetProperty("children")[0].GetProperty("label").GetString(), Is.EqualTo("leaf"));
            Assert.That(tree.TryGetProperty("tree_label", out _), Is.False);
        }

        // ---- headers ----

        [Test]
        public async Task Response_HasJsonContentTypeWithoutContentLength()
        {
            var r = await Post("/api/item", "{\"Id\":1,\"full_name\":\"" + Multibyte + "\"}");
            AssertOk(r);
            AssertJsonResponseWithoutContentLength(r);
            var json = r.Json();
            Assert.That(json.GetProperty("Id").GetInt32(), Is.EqualTo(1));
            Assert.That(json.GetProperty("full_name").GetString(), Is.EqualTo(Multibyte));
        }

        [Test]
        public async Task LargeResponse_IsCompleteWithoutContentLength()
        {
            var r = await Send(HttpMethod.Get, "/api/big?count=20000");
            AssertOk(r);
            Assert.That(r.Bytes.Length, Is.GreaterThan(64 * 1024));
            AssertJsonResponseWithoutContentLength(r);
            using var actual = JsonDocument.Parse(r.Bytes);
            Assert.That(actual.RootElement.GetArrayLength(), Is.EqualTo(20000));
            int index = 0;
            foreach (var item in actual.RootElement.EnumerateArray())
            {
                Assert.That(item.GetProperty("Id").GetInt32(), Is.EqualTo(index));
                Assert.That(item.GetProperty("full_name").GetString(), Is.EqualTo("name" + index));
                index++;
            }
        }

        // ---- large, segmented bodies ----

        [TestCase(false, TestName = "LargeSegmentedBody_WithContentLength_RoundTrips")]
        [TestCase(true, TestName = "LargeSegmentedBody_Chunked_RoundTrips")]
        public async Task LargeSegmentedBody_IsEchoedIntact(bool chunked)
        {
            var bytes = Utf8.GetBytes(ListJson(32768));
            Assert.That(bytes.Length, Is.GreaterThan(1024 * 1024));
            using var content = new FragmentedContent(bytes, 4093, "application/json");
            if (!chunked) content.Headers.ContentLength = bytes.Length;
            var r = await Send(HttpMethod.Post, "/api/list", content, req => req.Headers.TransferEncodingChunked = chunked);
            AssertOk(r);
            AssertJsonResponseWithoutContentLength(r);
            using var expected = JsonDocument.Parse(bytes);
            using var actual = JsonDocument.Parse(r.Bytes);
            Assert.That(JsonElement.DeepEquals(expected.RootElement, actual.RootElement), Is.True);
        }

        [Test]
        public async Task LargeMultibyteBody_SplitInsideCharacters_IsEchoedIntact()
        {
            var name = string.Concat(Enumerable.Repeat(Multibyte, 8000)); // real UTF-8 payload, > 64 KB
            var bytes = Utf8.GetBytes("{\"Id\":5,\"full_name\":\"" + name + "\"}");
            Assert.That(bytes.Length, Is.GreaterThan(64 * 1024));
            // Echo through a negotiated UTF-16 response, which is transcoded from the converter's UTF-8 output in chunks.
            var r = await Send(HttpMethod.Post, "/api/item", new FragmentedContent(bytes, 331, "application/json"),
                req => req.Headers.AcceptCharset.Add(new StringWithQualityHeaderValue("utf-16")));
            AssertOk(r);
            Assert.That(r.Json(Encoding.Unicode).GetProperty("full_name").GetString(), Is.EqualTo(name));
        }

        // ---- UTF-16 ----

        [Test]
        public async Task Utf16Request_IsDecoded()
        {
            var content = new ByteArrayContent(Encoding.Unicode.GetBytes("{\"Id\":9,\"full_name\":\"" + Multibyte + "\"}"));
            content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json; charset=utf-16");
            var r = await Send(HttpMethod.Post, "/api/item", content);
            AssertOk(r);
            Assert.That(r.Json().GetProperty("full_name").GetString(), Is.EqualTo(Multibyte));
        }

        [Test]
        public async Task Utf16Response_WhenAcceptCharsetRequestsIt()
        {
            var r = await Send(HttpMethod.Post, "/api/item", new ByteArrayContent(Utf8.GetBytes("{\"Id\":9,\"full_name\":\"" + Multibyte + "\"}")).Json(),
                req => req.Headers.AcceptCharset.Add(new StringWithQualityHeaderValue("utf-16")));
            AssertOk(r);
            AssertJsonResponseWithoutContentLength(r, "utf-16");
            Assert.That(r.Json(Encoding.Unicode).GetProperty("full_name").GetString(), Is.EqualTo(Multibyte));
        }

        [Test]
        public async Task LargeUtf16Body_Fragmented_RoundTrips()
        {
            var name = string.Concat(Enumerable.Repeat(Multibyte, 8000));
            var bytes = Encoding.Unicode.GetBytes("{\"Id\":1,\"full_name\":\"" + name + "\"}");
            var r = await Send(HttpMethod.Post, "/api/item", new FragmentedContent(bytes, 1001, "application/json; charset=utf-16"), // odd size splits code units
                req => req.Headers.AcceptCharset.Add(new StringWithQualityHeaderValue("utf-16")));
            AssertOk(r);
            AssertJsonResponseWithoutContentLength(r, "utf-16");
            Assert.That(r.Json(Encoding.Unicode).GetProperty("full_name").GetString(), Is.EqualTo(name));
        }

        // ---- errors and null ----

        [Test]
        public async Task InvalidInput_ReturnsGenericModelError_WithoutBodyText()
        {
            const string bodyMarker = "private-request-body-marker";
            var r = await Post("/api/item", bodyMarker);
            Assert.That(r.Response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(r.Json().GetProperty("errors").EnumerateObject().SelectMany(e => e.Value.EnumerateArray()).Select(v => v.GetString()),
                Does.Contain("The JSON request body is invalid."));
            Assert.That(r.Text(), Does.Not.Contain(bodyMarker));
        }

        [TestCase(0, 1, 24000L, 24000)]
        [TestCase(0, 1, long.MaxValue, 65536)] // The header alone cannot cause a large first rent.
        [TestCase(0, 70000, 1000000L, 70000)] // First read already exceeds the initial size.
        [TestCase(0, 1, null, 16384)]
        [TestCase(0, 20000, null, 40000)]
        [TestCase(65536, 65537, 100000L, 100000)] // Don't double past a known end.
        [TestCase(65536, 65537, 1000000L, 131072)]
        [TestCase(65536, 65537, null, 131072)]
        // Once more than the declared length has arrived (request decompression keeps the compressed Content-Length; middleware
        // can replace Request.Body), the declared length is ignored and growth stays geometric instead of exact (quadratic).
        [TestCase(65536, 90000, 80000L, 131072)]
        [TestCase(100000, 100001, 100000L, 200000)]
        [TestCase(131072, 135168, 100L, 262144)]
        [TestCase(0, 4096, 100L, 16384)] // First read already exceeds the declared length: sized as for an unknown length.
        [TestCase(0, 70000, 1000L, 140000)]
        [TestCase(65536, 300000, 1000000L, 300000)] // A large read is taken whole; the next growth doubles it.
        public void BodyBuffer_GrowsWithReceivedData(int current, int received, long? declared, int expected)
        {
            Assert.That(JsonSrcGenInputFormatter.NextCapacity(current, received, declared), Is.EqualTo(expected));
        }

        [TestCase(100L)] // declared length far below the bytes received
        [TestCase(null)]
        [TestCase(8L * 1024 * 1024)] // declared length correct
        public void BodyBuffer_GrowthIsGeometric_WhateverTheDeclaredLength(long? declared)
        {
            // 8 MiB arriving 4 KiB at a time, as from a decompression stream: the sum of all buffer sizes stays linear.
            const int body = 8 * 1024 * 1024, chunk = 4096;
            long allocated = 0;
            int capacity = 0, grows = 0;
            for (int received = chunk; received <= body; received += chunk)
            {
                if (capacity >= received) continue;
                capacity = JsonSrcGenInputFormatter.NextCapacity(capacity, received, declared);
                Assert.That(capacity, Is.GreaterThanOrEqualTo(received));
                allocated += capacity;
                grows++;
            }
            Assert.That(allocated, Is.LessThan(4L * body), $"{grows} buffers");
            Assert.That(grows, Is.LessThan(20));
        }

        [Test]
        public void BodyLength_OverArrayLimit_Throws413()
        {
            Assert.That(JsonSrcGenInputFormatter.CheckedBodyLength(1, Array.MaxLength - 1), Is.EqualTo(Array.MaxLength));
            foreach (long next in new[] { (long)Array.MaxLength, long.MaxValue })
            {
                var ex = Assert.Throws<BadHttpRequestException>(() => JsonSrcGenInputFormatter.CheckedBodyLength(1, next));
                Assert.That(ex!.StatusCode, Is.EqualTo(413));
                Assert.That(ex.Message, Is.EqualTo("Request body too large."));
            }
        }

        [TestCase("{\"Id\":1,\"full_name\":")]
        [TestCase("{\"Id\":1,\"full_name\":\"abc")]
        [TestCase("{\"Id\":")]
        [TestCase("this is not json")]
        [TestCase("[1,2,3]")]
        public async Task InvalidOrTruncatedJson_Returns400WithModelError(string json)
        {
            var r = await Post("/api/item", json);
            Assert.That(r.Response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), r.Text());
            Assert.That(r.Json().GetProperty("errors").EnumerateObject().Count(), Is.GreaterThan(0), r.Text());
        }

        [Test]
        public async Task TruncatedLargeBody_Returns400()
        {
            var json = ListJson(12000);
            var r = await Send(HttpMethod.Post, "/api/list", new FragmentedContent(Utf8.GetBytes(json.Substring(0, json.Length - 1)), 4096, "application/json"));
            Assert.That(r.Response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), r.Text());
            Assert.That(r.Json().GetProperty("errors").EnumerateObject().Count(), Is.GreaterThan(0));
        }

        [Test]
        public async Task NullResponse_WithDeclaredType_Returns204()
        {
            var r = await Send(HttpMethod.Get, "/api/null-item");
            Assert.That(r.Response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(r.Bytes, Is.Empty);
        }

        [TestCase("oblivious-item", "null")]
        [TestCase("empty-disallow", "null")]
        public async Task RequiredBody_Null_ReturnsMissingBodyError(string route, string json)
        {
            var r = await Post("/api/" + route, json);
            Assert.That(r.Response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), r.Text());
            Assert.That(r.Json().GetProperty("errors").EnumerateObject().SelectMany(e => e.Value.EnumerateArray()).Select(v => v.GetString()),
                Does.Contain("A non-empty request body is required."));
        }

        [Test]
        public async Task UnexpectedModelSetterException_IsReportedAsGenericModelError()
        {
            var modelState = new ModelStateDictionary();
            var result = await ReadInput(typeof(ThrowingItem), Utf8.GetBytes("{\"Value\":1}"), Utf8, false, false, modelState);
            Assert.That(result.HasError, Is.True);
            Assert.That(result.IsModelSet, Is.False);
            var error = modelState["m"]!.Errors.Single();
            Assert.That(error.ErrorMessage, Is.EqualTo("The JSON request body is invalid."));
            Assert.That(error.Exception, Is.Null);
        }

        static async Task<InputFormatterResult> ReadInput(Type type, byte[] body, Encoding encoding, bool allowEmpty, bool validateJson,
            ModelStateDictionary? modelState = null)
        {
            var http = new DefaultHttpContext();
            using var stream = new MemoryStream(body);
            http.Request.Body = stream;
            http.Request.ContentLength = body.Length;
            var metadata = new EmptyModelMetadataProvider().GetMetadataForType(type);
            var context = new InputFormatterContext(http, "m", modelState ?? new ModelStateDictionary(), metadata, (s, e) => new StreamReader(s, e), allowEmpty);
            return await new JsonSrcGenInputFormatter(new JsonSrcGenFormatterOptions { ValidateJson = validateJson })
                .ReadRequestBodyAsync(context, encoding);
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public async Task Whitespace_ReturnsParseFailure_ForValueTypes(bool utf16, bool allowEmpty)
        {
            var encoding = utf16 ? Encoding.Unicode : Encoding.UTF8;
            var body = encoding.GetPreamble().Concat(encoding.GetBytes(" \t\r\n")).ToArray();
            var result = await ReadInput(typeof(int), body, encoding, allowEmpty, true);
            Assert.That(result.HasError, Is.True);
            Assert.That(result.IsModelSet, Is.False);
        }

        [TestCase("null", "null")]
        [TestCase("{\"Id\":1}", "set")]
        public async Task NullableBody(string json, string expected)
        {
            var r = await Post("/api/null-check", json);
            AssertOk(r);
            Assert.That(r.Text(), Is.EqualTo(expected));
        }

        // ---- fallback to the default formatter ----

        [Test]
        public async Task UnknownType_UsesDefaultFormatter_BothDirections()
        {
            var r = await Post("/api/unknown", "{\"title\":\"t\",\"count\":3}");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("title").GetString(), Is.EqualTo("t")); // camelCase: System.Text.Json
            Assert.That(r.Json().GetProperty("count").GetInt32(), Is.EqualTo(3));
        }

        [Test]
        public async Task KnownRequest_UnknownResponse()
        {
            var r = await Post("/api/known-to-unknown", "{\"Id\":4,\"full_name\":\"zed\"}");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("title").GetString(), Is.EqualTo("zed"));
            Assert.That(r.Json().GetProperty("count").GetInt32(), Is.EqualTo(4));
        }

        [Test]
        public async Task UnknownRequest_KnownResponse()
        {
            var r = await Post("/api/unknown-to-known", "{\"title\":\"yo\",\"count\":8}");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("full_name").GetString(), Is.EqualTo("yo"));
            Assert.That(r.Json().GetProperty("Id").GetInt32(), Is.EqualTo(8));
        }

        [Test]
        public async Task TypeWithInaccessibleConstructor_StillServesResponse()
        {
            var r = await Send(HttpMethod.Get, "/api/private-ctor");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("val").GetString(), Is.EqualTo("abc"));
        }


        // ---- strict parsing ----

        [Test]
        public async Task DuplicateDictionaryKeys_Returns400()
        {
            var r = await Post("/api/dict", "{\"a\":{\"Id\":1,\"full_name\":\"x\"},\"a\":{\"Id\":2,\"full_name\":\"y\"}}");
            Assert.That(r.Response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), r.Text());
        }

        [TestCase("list", "[{\"Id\":1,\"full_name\":\"a\"}] x")]
        [TestCase("array", "[{\"Id\":1,\"full_name\":\"a\"}] x")]
        [TestCase("dict", "{\"k\":{\"Id\":1,\"full_name\":\"a\"}} x")]
        [TestCase("value", "5 x")]
        [TestCase("item", "{\"Id\":1,\"full_name\":\"a\"} x")]
        public async Task TrailingGarbage_Returns400(string route, string json)
        {
            var r = await Post("/api/" + route, json);
            Assert.That(r.Response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), r.Text());
            var alive = await Post("/api/item", "{\"Id\":1,\"full_name\":\"a\"}");
            AssertOk(alive);
        }

        [TestCase("null")]
        [TestCase("abc")]
        [TestCase("1.5")]
        [TestCase("99999999999")]
        public async Task IntRoot_RejectsInvalidValues(string json)
        {
            var r = await Post("/api/value", json);
            Assert.That(r.Response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), r.Text());
        }

        // ---- nullable struct ----

        [Test]
        public async Task NullableStruct_Input_Output_RoundTrip()
        {
            var r = await Post("/api/nullable-struct", "{\"X\":3,\"why\":4}");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("why").GetInt32(), Is.EqualTo(4));
            var check = await Post("/api/nullable-struct-check", "{\"X\":3,\"why\":4}");
            AssertOk(check);
            Assert.That(check.Text(), Is.EqualTo("x=3"));
        }

        [Test]
        public async Task NullableStruct_NullInput_BindsNull()
        {
            var check = await Post("/api/nullable-struct-check", "null");
            AssertOk(check);
            Assert.That(check.Text(), Is.EqualTo("null"));
        }

        [Test]
        public async Task NullableStruct_Output_ValueAndNull()
        {
            var set = await Send(HttpMethod.Get, "/api/nullable-struct-set");
            AssertOk(set);
            Assert.That(set.Json().GetProperty("why").GetInt32(), Is.EqualTo(6));
            var none = await Send(HttpMethod.Get, "/api/nullable-struct-null");
            Assert.That(none.Response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        }

        // ---- string results ----

        [Test]
        public async Task StringAction_IsTextPlain_EvenWithJsonValueString()
        {
            var r = await Send(HttpMethod.Get, "/api/text");
            AssertOk(r);
            Assert.That(r.Response.Content.Headers.ContentType!.MediaType, Is.EqualTo("text/plain"));
            Assert.That(r.Text(), Is.EqualTo("hello"));
        }

        // ---- abstract / ctor-less / derived types ----

        [Test]
        public async Task AbstractType_WithUnregisteredRuntimeType_FallsThroughToSystemTextJson()
        {
            // The runtime type (Square) is not a root, so it is not written as its declared abstract base.
            var r = await Send(HttpMethod.Get, "/api/abstract");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("sides").GetInt32(), Is.EqualTo(4));
            Assert.That(r.Json().TryGetProperty("shape_sides", out _), Is.False);
        }

        [Test]
        public async Task NoAccessibleParameterlessCtor_IsWritten_WithJsonName()
        {
            var r = await Send(HttpMethod.Get, "/api/param-ctor");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("pc_value").GetInt32(), Is.EqualTo(11));
        }

        [Test]
        public void AbstractAndCtorless_AreOutputOnly()
        {
            var input = Formatter<JsonSrcGenInputFormatter>(o => o.InputFormatters);
            var output = Formatter<JsonSrcGenOutputFormatter>(o => o.OutputFormatters);
            foreach (var type in new[] { typeof(AbstractShape), typeof(ParameterCtorItem) })
            {
                Assert.That(CanRead(input, type), Is.False, type.Name);
                Assert.That(CanWrite(output, type, null), Is.True, type.Name);
            }
            Assert.That(CanRead(input, typeof(PointStruct?)), Is.True);
            Assert.That(CanWrite(output, typeof(PointStruct?), null), Is.True);
        }

        [Test]
        public void ObjectDeclaredType_KnownRuntime_CanWrite()
        {
            var output = Formatter<JsonSrcGenOutputFormatter>(o => o.OutputFormatters);
            Assert.That(CanWrite(output, typeof(object), new Item()), Is.True);
            Assert.That(CanWrite(output, typeof(object), new Unknown()), Is.False);
        }

        [Test]
        public async Task ObjectAction_KnownRuntime_UsesGeneratedWriter()
        {
            var r = await Send(HttpMethod.Get, "/api/object-item");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("full_name").GetString(), Is.EqualTo("obj"));
        }

        [Test]
        public async Task DerivedJsonType_IsPreferred_ForKnownDeclaredBase()
        {
            var r = await Send(HttpMethod.Get, "/api/animal");
            AssertOk(r);
            Assert.That(r.Json().GetProperty("dog_breed").GetString(), Is.EqualTo("lab"));
        }

        [TestCase("/api/unregistered-derived")]
        [TestCase("/api/unregistered-derived-object-result")]
        public async Task UnregisteredDerivedType_FallsThroughToSystemTextJson(string url)
        {
            var r = await Send(HttpMethod.Get, url);
            AssertOk(r);
            Assert.That(r.Response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
            // System.Text.Json writes the runtime type's own property, camelCase and without [JsonName]; JsonSrcGen would
            // have written only the declared base as {"animal_name":"tom"}.
            Assert.That(r.Json().GetProperty("lives").GetInt32(), Is.EqualTo(9));
            Assert.That(r.Json().GetProperty("name").GetString(), Is.EqualTo("tom"));
            Assert.That(r.Json().TryGetProperty("animal_name", out _), Is.False);
        }

        [Test]
        public void OutputFormatter_RuntimeType_DecidesWhenItDiffersFromDeclaredType()
        {
            var formatter = Formatter<JsonSrcGenOutputFormatter>(o => o.OutputFormatters);
            Assert.That(CanWrite(formatter, typeof(Animal), new Animal()), Is.True);
            Assert.That(CanWrite(formatter, typeof(Animal), new Dog()), Is.True, "registered derived type");
            Assert.That(CanWrite(formatter, typeof(Animal), new Cat()), Is.False, "unregistered derived type");
            Assert.That(CanWrite(formatter, typeof(object), new Cat()), Is.False);
            Assert.That(CanWrite(formatter, typeof(object), new Dog()), Is.True);
            Assert.That(CanWrite(formatter, typeof(int?), 5), Is.True, "a boxed Nullable<T> has runtime type T");
            Assert.That(CanWrite(formatter, typeof(PointStruct?), new PointStruct()), Is.True);
        }

        // ---- CanRead / CanWrite on real types ----

        TFormatter Formatter<TFormatter>(Func<MvcOptions, System.Collections.IEnumerable> select) =>
            select(_host.Services.GetRequiredService<IOptions<MvcOptions>>().Value).OfType<TFormatter>().Single();

        static bool CanRead(JsonSrcGenInputFormatter formatter, Type type)
        {
            var http = new DefaultHttpContext();
            http.Request.ContentType = "application/json";
            var metadata = new EmptyModelMetadataProvider().GetMetadataForType(type);
            return formatter.CanRead(new InputFormatterContext(http, "m", new ModelStateDictionary(), metadata, (s, e) => new StreamReader(s, e)));
        }

        static bool CanWrite(JsonSrcGenOutputFormatter formatter, Type type, object? value)
        {
            var context = new OutputFormatterWriteContext(new DefaultHttpContext(), (s, e) => new StreamWriter(s, e), type, value)
            {
                ContentType = new StringSegment("application/json")
            };
            return formatter.CanWriteResult(context);
        }

        [TestCase(typeof(Item), true)]
        [TestCase(typeof(PointStruct), true)]
        [TestCase(typeof(Item[]), true)]
        [TestCase(typeof(System.Collections.Generic.List<Item>), true)]
        [TestCase(typeof(System.Collections.Generic.Dictionary<string, Item>), true)]
        [TestCase(typeof(int), true)]
        [TestCase(typeof(Root01), true)]
        [TestCase(typeof(Unknown), false)]
        [TestCase(typeof(PrivateCtorItem), false)]
        [TestCase(typeof(RefPoint), false)]
        [TestCase(typeof(string), true)] // JsonValue(typeof(string))
        [TestCase(typeof(System.Collections.Generic.List<Unknown>), false)]
        [TestCase(typeof(Outer), true)]
        [TestCase(typeof(Node), false)]
        [TestCase(typeof(System.Collections.Generic.List<Node>), false)]
        [TestCase(typeof(Tree), false)]
        [TestCase(typeof(MutualLeft), false)]
        [TestCase(typeof(MutualRight), false)]
        [TestCase(typeof(ReachesMutualCycle), false)]
        public void InputFormatter_CanRead(Type type, bool expected)
        {
            var formatter = Formatter<JsonSrcGenInputFormatter>(o => o.InputFormatters);
            Assert.That(CanRead(formatter, type), Is.EqualTo(expected));
        }

        [TestCase(typeof(Item), true)]
        [TestCase(typeof(ReadonlyPoint), true)]
        [TestCase(typeof(PointStruct), true)]
        [TestCase(typeof(Item[]), true)]
        [TestCase(typeof(System.Collections.Generic.List<Item>), true)]
        [TestCase(typeof(System.Collections.Generic.Dictionary<string, Item>), false)] // input-only: unescaped keys
        [TestCase(typeof(Root00), true)]
        [TestCase(typeof(Unknown), false)]
        [TestCase(typeof(RefPoint), false)]
        [TestCase(typeof(string), true)] // JsonValue(typeof(string)); StringOutputFormatter still wins for string actions
        [TestCase(typeof(Outer), true)]
        [TestCase(typeof(Node), false)]
        [TestCase(typeof(System.Collections.Generic.List<Node>), false)]
        [TestCase(typeof(Tree), false)]
        [TestCase(typeof(MutualLeft), false)]
        [TestCase(typeof(MutualRight), false)]
        [TestCase(typeof(ReachesMutualCycle), false)]
        public void OutputFormatter_CanWrite(Type type, bool expected)
        {
            var formatter = Formatter<JsonSrcGenOutputFormatter>(o => o.OutputFormatters);
            Assert.That(CanWrite(formatter, type, null), Is.EqualTo(expected));
        }
    }

    static class ContentExtensions
    {
        public static ByteArrayContent Json(this ByteArrayContent content)
        {
            content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
            return content;
        }
    }
}
