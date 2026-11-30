using System;
using System.IO;
using System.IO.Compression;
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
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NUnit.Framework;

namespace AspNetCoreTests
{
    // Common middleware that replaces or wraps the request or response body must not break the formatters, which use
    // Request.BodyReader and Response.BodyWriter.
    public class MvcMiddlewareTests
    {
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        public enum Pipeline { EnableBuffering, ResponseBodySwap, Gzip }

        static async Task<IHost> Start(Pipeline pipeline) =>
            await new HostBuilder()
                .ConfigureWebHost(web => web
                    .UseTestServer()
                    .ConfigureServices(services =>
                    {
                        services.AddControllers().AddApplicationPart(typeof(EchoController).Assembly).AddJsonSrcGen();
                        if (pipeline == Pipeline.Gzip)
                            services.AddResponseCompression(o => o.Providers.Add<GzipCompressionProvider>());
                    })
                    .Configure(app =>
                    {
                        switch (pipeline)
                        {
                            case Pipeline.EnableBuffering:
                                // The usual request-logging pattern: buffer, read the whole body, rewind for MVC.
                                app.Use(async (context, next) =>
                                {
                                    context.Request.EnableBuffering();
                                    using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, false, 1024, leaveOpen: true))
                                        context.Response.Headers["X-Request-Length"] = (await reader.ReadToEndAsync()).Length.ToString();
                                    context.Request.Body.Position = 0;
                                    await next();
                                });
                                break;
                            case Pipeline.ResponseBodySwap:
                                // The usual response-logging pattern: capture into a MemoryStream, then copy to the real body.
                                app.Use(async (context, next) =>
                                {
                                    var original = context.Response.Body;
                                    using var buffer = new MemoryStream();
                                    context.Response.Body = buffer;
                                    try
                                    {
                                        await next();
                                    }
                                    finally
                                    {
                                        context.Response.Body = original;
                                    }
                                    context.Response.Headers["X-Captured-Length"] = buffer.Length.ToString();
                                    buffer.Position = 0;
                                    await buffer.CopyToAsync(original);
                                });
                                break;
                            case Pipeline.Gzip:
                                app.UseResponseCompression();
                                break;
                        }
                        app.UseRouting();
                        app.UseEndpoints(e => e.MapControllers());
                    }))
                .StartAsync();

        static async Task<(HttpResponseMessage Response, string Body)> Send(HttpClient client, HttpRequestMessage request, Pipeline pipeline)
        {
            if (pipeline == Pipeline.Gzip) request.Headers.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
            var response = await client.SendAsync(request);
            var bytes = await response.Content.ReadAsByteArrayAsync();
            if (pipeline == Pipeline.Gzip)
            {
                Assert.That(response.Content.Headers.ContentEncoding, Is.EqualTo(new[] { "gzip" }), "the response must have been compressed");
                using var gzip = new GZipStream(new MemoryStream(bytes), CompressionMode.Decompress);
                using var plain = new MemoryStream();
                await gzip.CopyToAsync(plain);
                bytes = plain.ToArray();
            }
            if (pipeline == Pipeline.ResponseBodySwap)
                Assert.That(response.Headers.GetValues("X-Captured-Length").Single(), Is.EqualTo(bytes.Length.ToString()));
            return (response, Utf8.GetString(bytes));
        }

        static HttpRequestMessage Post(string url, string json) =>
            new HttpRequestMessage(HttpMethod.Post, url) { Content = new StringContent(json, Utf8, "application/json") };

        [Test]
        public async Task Item_RoundTrips([Values] Pipeline pipeline)
        {
            using var host = await Start(pipeline);
            using var client = host.GetTestClient();
            const string json = "{\"full_name\":\"bob\",\"Id\":7}"; // the writer orders properties by JSON name
            var (response, body) = await Send(client, Post("/api/item", json), pipeline);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
            // The renamed property proves both generated formatters ran.
            Assert.That(body, Is.EqualTo(json));
            if (pipeline == Pipeline.EnableBuffering)
                Assert.That(response.Headers.GetValues("X-Request-Length").Single(), Is.EqualTo(json.Length.ToString()));
        }

        [Test]
        public async Task LargeList_RoundTrips([Values] Pipeline pipeline)
        {
            using var host = await Start(pipeline);
            using var client = host.GetTestClient();
            var json = "[" + string.Join(",", Enumerable.Range(0, 20_000).Select(i => "{\"full_name\":\"item-" + i + "\",\"Id\":" + i + "}")) + "]";
            var (response, body) = await Send(client, Post("/api/list", json), pipeline);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body.Length > 500 ? body.Substring(0, 500) : body);
            Assert.That(body, Is.EqualTo(json));
        }

        [Test]
        public async Task LargeResponse_IsWritten([Values] Pipeline pipeline)
        {
            using var host = await Start(pipeline);
            using var client = host.GetTestClient();
            var (response, body) = await Send(client, new HttpRequestMessage(HttpMethod.Get, "/api/big?count=50000"), pipeline);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            using var document = JsonDocument.Parse(body);
            Assert.That(document.RootElement.GetArrayLength(), Is.EqualTo(50_000));
            Assert.That(document.RootElement[49_999].GetProperty("full_name").GetString(), Is.EqualTo("name49999"));
        }
    }
}
