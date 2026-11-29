using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using JsonSrcGen;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NUnit.Framework;

namespace AspNetCoreTests.Integration
{
    // In-memory TestServer hosts with different MVC formatter configurations.
    [TestFixture]
    public class NegotiationTests
    {
        sealed class TestApp : IAsyncDisposable
        {
            public IHost Host = null!;
            public HttpClient Client = null!;
            public async ValueTask DisposeAsync()
            {
                Client.Dispose();
                await Host.StopAsync();
                Host.Dispose();
            }
        }

        static async Task<TestApp> Start(Func<IServiceCollection, IMvcBuilder> mvc)
        {
            var host = await new HostBuilder()
                .ConfigureWebHost(web => web
                    .UseTestServer()
                    .ConfigureServices(s => mvc(s).AddApplicationPart(typeof(EchoController).Assembly))
                    .Configure(app =>
                    {
                        app.UseRouting();
                        app.UseEndpoints(e => e.MapControllers());
                    }))
                .StartAsync();
            return new TestApp { Host = host, Client = host.GetTestClient() };
        }

        static async Task<HttpResponseMessage> Get(HttpClient c, string path, string? accept)
        {
            var req = new HttpRequestMessage(HttpMethod.Get, path);
            if (accept != null) req.Headers.TryAddWithoutValidation("Accept", accept);
            return await c.SendAsync(req);
        }

        // Wire names of Payload: "pay_id" only exists in the JsonSrcGen model, System.Text.Json would write "Id".
        [TestCase("application/json", "application/json")]
        [TestCase("text/json", "text/json")]
        // MVC answers application/*+json requests with application/json (stock System.Text.Json does the same).
        [TestCase("application/problem+json", "application/json")]
        [TestCase("application/vnd.example.v1+json", "application/json")]
        [TestCase("application/hal+json, application/xml;q=0.1", "application/json")]
        [TestCase("*/*", "application/json")]
        public async Task AcceptJsonVariants_AreServedByJsonSrcGen(string accept, string expectedMediaType)
        {
            await using var app = await Start(s => s.AddControllers().AddJsonSrcGen());
            // The response media type must be exactly what MVC's stock System.Text.Json formatter would choose.
            await using var baseline = await Start(s => s.AddControllers());
            using var stj = await Get(baseline.Client, "/api/big?items=1&blob=3", accept);
            Assert.That(stj.Content.Headers.ContentType?.MediaType, Is.EqualTo(expectedMediaType), "baseline (System.Text.Json) media type");
            Assert.That(await stj.Content.ReadAsStringAsync(), Does.Not.Contain("pay_id"));

            using var resp = await Get(app.Client, "/api/big?items=1&blob=3", accept);
            var body = await resp.Content.ReadAsStringAsync();
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);
            Assert.That(resp.Content.Headers.ContentType?.MediaType, Is.EqualTo(expectedMediaType));
            Assert.That(body, Does.Contain("\"pay_id\":42"));
            Assert.That(body, Does.Contain("\"full_name\""));
        }

        [Test]
        public async Task ReturnHttpNotAcceptable_UnknownAcceptWithoutXmlFormatter_Is406()
        {
            await using var app = await Start(s => s.AddControllers(o => o.ReturnHttpNotAcceptable = true).AddJsonSrcGen());
            using var resp = await Get(app.Client, "/api/big?items=1&blob=3", "application/xml");
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.NotAcceptable));
            using var ok = await Get(app.Client, "/api/big?items=1&blob=3", "application/json");
            Assert.That(ok.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task WithXmlFormatters_AcceptXmlGetsXml_AcceptJsonGetsJsonSrcGen(bool xmlFirst)
        {
            await using var app = await Start(s =>
            {
                var b = s.AddControllers(o => o.ReturnHttpNotAcceptable = true);
                if (xmlFirst) b.AddXmlSerializerFormatters().AddJsonSrcGen();
                else b.AddJsonSrcGen().AddXmlSerializerFormatters();
                return b;
            });
            using var xml = await Get(app.Client, "/api/big?items=1&blob=3", "application/xml");
            var xmlBody = await xml.Content.ReadAsStringAsync();
            Assert.That(xml.StatusCode, Is.EqualTo(HttpStatusCode.OK), xmlBody);
            Assert.That(xml.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/xml"));
            Assert.That(xmlBody, Does.StartWith("<"));
            Assert.That(xmlBody, Does.Not.Contain("pay_id"));

            using var json = await Get(app.Client, "/api/big?items=1&blob=3", "application/json");
            var jsonBody = await json.Content.ReadAsStringAsync();
            Assert.That(json.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
            Assert.That(jsonBody, Does.Contain("\"pay_id\":42"));

            // No Accept header: the first (JSON) formatter wins, so JsonSrcGen must have been inserted before the XML ones.
            using var none = await Get(app.Client, "/api/big?items=1&blob=3", null);
            Assert.That(await none.Content.ReadAsStringAsync(), Does.Contain("\"pay_id\":42"));
        }

        [TestCase("iso-8859-5")]
        [TestCase("utf-32be")]
        [TestCase("windows-1251")]
        public async Task UnsupportedRequestCharset_Is415(string charset)
        {
            await using var app = await Start(s => s.AddControllers().AddJsonSrcGen());
            using var content = new ByteArrayContent(Encoding.UTF8.GetBytes("{\"pay_id\":1}"));
            content.Headers.TryAddWithoutValidation("Content-Type", "application/json; charset=" + charset);
            using var resp = await app.Client.PostAsync("/api/payload", content);
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.UnsupportedMediaType));
        }

        [TestCase("utf-8")]
        [TestCase("utf-16")]
        public async Task SupportedRequestCharset_IsAccepted(string charset)
        {
            await using var app = await Start(s => s.AddControllers().AddJsonSrcGen());
            var enc = Encoding.GetEncoding(charset);
            using var content = new ByteArrayContent(enc.GetBytes("{\"pay_id\":5}"));
            content.Headers.TryAddWithoutValidation("Content-Type", "application/json; charset=" + charset);
            using var resp = await app.Client.PostAsync("/api/payload", content);
            Assert.That(resp.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(await resp.Content.ReadAsStringAsync(), Does.Contain("\"pay_id\":5"));
        }

        // AddNewtonsoftJson() first, then AddJsonSrcGen(): JsonSrcGen must be inserted ahead of Newtonsoft for the types it
        // knows, and Newtonsoft must keep handling everything else.
        [Test]
        public async Task NewtonsoftJson_JsonSrcGenHandlesKnownTypes_NewtonsoftHandlesUnknown()
        {
            await using var app = await Start(s => s.AddControllers().AddNewtonsoftJson().AddJsonSrcGen());

            // Known type, output: JsonSrcGen (JsonName) - Newtonsoft would write "Id".
            using var known = await Get(app.Client, "/api/big?items=1&blob=3", "application/json");
            Assert.That(await known.Content.ReadAsStringAsync(), Does.Contain("\"pay_id\":42"));

            // Known type, input: the renamed property is only understood by JsonSrcGen.
            using var body = new StringContent("{\"pay_id\":77,\"text_blob\":\"b\"}", Encoding.UTF8, "application/json");
            using var echo = await app.Client.PostAsync("/api/payload", body);
            var echoed = await echo.Content.ReadAsStringAsync();
            Assert.That(echo.StatusCode, Is.EqualTo(HttpStatusCode.OK), echoed);
            Assert.That(echoed, Does.Contain("\"pay_id\":77"));
            Assert.That(echoed, Does.Contain("\"text_blob\":\"b\""));

            // Unknown type, output and input: Newtonsoft ([JsonProperty] honoured; System.Text.Json would write "Title").
            using var unknown = await Get(app.Client, "/api/ns", "application/json");
            Assert.That(await unknown.Content.ReadAsStringAsync(), Is.EqualTo("{\"ns_title\":\"hi\"}"));
            using var nsBody = new StringContent("{\"ns_title\":\"yo\"}", Encoding.UTF8, "application/json");
            using var nsEcho = await app.Client.PostAsync("/api/ns", nsBody);
            Assert.That(await nsEcho.Content.ReadAsStringAsync(), Is.EqualTo("{\"ns_title\":\"yo\"}"));
        }

        [Test]
        public async Task NewtonsoftJson_RegisteredAfterJsonSrcGen_SameSplit()
        {
            await using var app = await Start(s => s.AddControllers().AddJsonSrcGen().AddNewtonsoftJson());
            using var unknown = await Get(app.Client, "/api/ns", "application/json");
            Assert.That(await unknown.Content.ReadAsStringAsync(), Is.EqualTo("{\"ns_title\":\"hi\"}"));
            using var known = await Get(app.Client, "/api/big?items=1&blob=3", "application/json");
            var knownBody = await known.Content.ReadAsStringAsync();
            Assert.That(known.StatusCode, Is.EqualTo(HttpStatusCode.OK), knownBody);
            Assert.That(knownBody, Does.Contain("\"pay_id\":42"));
        }
    }
}
