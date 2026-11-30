using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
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
    [ApiController]
    [Route("api/longstring")]
    public class LongStringController : ControllerBase
    {
        [HttpGet("{script}/{length}")]
        public Item Get(string script, int length) =>
            new Item { Id = length, Name = new string(MvcLongStringTests.CharFor(script), length) };
    }

    public class MvcLongStringTests
    {
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        public static char CharFor(string script) => script == "cyrillic" ? '\u0436' : '\u4e2d';

        [Test]
        public async Task GetAndPostLongStringsRoundTrip([Values("cyrillic", "cjk")] string script,
            [Values(1000, 5000)] int length)
        {
            // Fresh host so the formatter's buffers have not been grown by earlier requests.
            using var host = await new HostBuilder()
                .ConfigureWebHost(web => web
                    .UseTestServer()
                    .ConfigureServices(s => s.AddControllers()
                        .AddApplicationPart(typeof(LongStringController).Assembly)
                        .AddJsonSrcGen())
                    .Configure(app =>
                    {
                        app.UseRouting();
                        app.UseEndpoints(e => e.MapControllers());
                    }))
                .StartAsync();
            using var client = host.GetTestClient();
            var expected = new string(CharFor(script), length);

            using (var get = await client.GetAsync($"/api/longstring/{script}/{length}"))
            {
                var body = Utf8.GetString(await get.Content.ReadAsByteArrayAsync());
                Assert.That(get.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);
                using var doc = JsonDocument.Parse(body);
                Assert.That(doc.RootElement.GetProperty("full_name").GetString(), Is.EqualTo(expected));
                Assert.That(doc.RootElement.GetProperty("Id").GetInt32(), Is.EqualTo(length));
            }

            // The repeated character needs no JSON escaping, so the request body carries real non-ASCII UTF-8.
            var requestBytes = Utf8.GetBytes($"{{\"Id\":{length},\"full_name\":\"{expected}\"}}");
            Assert.That(requestBytes.Length, Is.GreaterThan(length * 2));
            using var content = new ByteArrayContent(requestBytes);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            using var post = await client.PostAsync("/api/item", content);
            var postBody = Utf8.GetString(await post.Content.ReadAsByteArrayAsync());
            Assert.That(post.StatusCode, Is.EqualTo(HttpStatusCode.OK), postBody);
            using var postDoc = JsonDocument.Parse(postBody);
            Assert.That(postDoc.RootElement.GetProperty("full_name").GetString(), Is.EqualTo(expected));
            Assert.That(postDoc.RootElement.GetProperty("Id").GetInt32(), Is.EqualTo(length));
        }
    }
}
