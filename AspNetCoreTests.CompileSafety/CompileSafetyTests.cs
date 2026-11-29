using System.Net.Http;
using System.Text.Json;
using SysEncoding = System.Text.Encoding;
using SysTask = System.Threading.Tasks.Task;
using CompileSafety.Library;
using JsonSrcGen;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NUnit.Framework;

namespace CompileSafety
{
    public class CompileSafetyTests
    {
        IHost _host = null!;
        HttpClient _client = null!;

        [OneTimeSetUp]
        public async SysTask SetUp()
        {
            _host = await new HostBuilder()
                .ConfigureWebHost(web => web
                    .UseTestServer()
                    .ConfigureServices(s => s.AddControllers()
                        .AddApplicationPart(typeof(AppController).Assembly)
                        .AddApplicationPart(typeof(LibController).Assembly)
                        .AddLibraryJsonSrcGen()   // library's internal formatters (public wrapper)
                        .AddJsonSrcGen())         // this assembly's internal formatters
                    .Configure(app =>
                    {
                        app.UseRouting();
                        app.UseEndpoints(e => e.MapControllers());
                    }))
                .StartAsync();
            _client = _host.GetTestClient();
        }

        [OneTimeTearDown]
        public async SysTask TearDown()
        {
            _client.Dispose();
            await _host.StopAsync();
            _host.Dispose();
        }

        async System.Threading.Tasks.Task<string> Post(string url, string json)
        {
            using var resp = await _client.PostAsync(url, new StringContent(json, SysEncoding.UTF8, "application/json"));
            Assert.That((int)resp.StatusCode, Is.EqualTo(200), url);
            return await resp.Content.ReadAsStringAsync();
        }

        // The renamed property only exists in the JsonSrcGen model: System.Text.Json would drop it and echo {"Value":0}.
        [Test] public async SysTask LibModel_GoesThroughJsonSrcGen() => Assert.That(await Post("/lib/echo", "{\"lib_value\":7}"), Is.EqualTo("{\"lib_value\":7}"));
        [Test] public async SysTask AppModel_GoesThroughJsonSrcGen() => Assert.That(await Post("/app/model", "{\"app_value\":9}"), Is.EqualTo("{\"app_value\":9}"));
        [Test] public async SysTask Struct_GoesThroughJsonSrcGen() => Assert.That(await Post("/app/struct", "{\"sx\":5}"), Is.EqualTo("{\"sx\":5}"));
        [Test] public async SysTask Nullables_GoThroughJsonSrcGen() => Assert.That(await Post("/app/nullables", "{\"n_int\":null,\"n_str\":\"a\"}"), Does.Contain("\"n_str\":\"a\""));

        // Output-only types: the response is written by JsonSrcGen (renamed property), but the request body is read by
        // System.Text.Json, which ignores [JsonName] and binds the C# property name. A JsonSrcGen reader would echo 0.
        [Test] public async SysTask RequiredMember_OutputOnly() => Assert.That(await Post("/app/required", "{\"Value\":5}"), Is.EqualTo("{\"req_value\":5}"));
        [Test] public async SysTask ObsoleteCtor_OutputOnly() => Assert.That(await Post("/app/obsolete", "{\"Value\":6}"), Is.EqualTo("{\"obs_value\":6}"));
        [Test] public async SysTask ObsoleteErrorCtor_OutputOnly() => Assert.That(await Post("/app/obsolete-error", "{\"Value\":7}"), Is.EqualTo("{\"err_value\":7}"));

        // Input-capable: JsonSrcGen reads the renamed property.
        [Test] public async SysTask SetsRequiredMembers_InputViaJsonSrcGen() => Assert.That(await Post("/app/sets-required", "{\"sr_value\":8}"), Is.EqualTo("{\"sr_value\":8}"));

        [Test]
        public async SysTask Recursive_FallsBackToSystemTextJson()
        {
            var body = await Post("/app/recursive", "{\"child\":{\"depth\":2},\"depth\":1}");
            using var json = JsonDocument.Parse(body);
            var root = json.RootElement;
            Assert.That(root.GetProperty("depth").GetInt32(), Is.EqualTo(1));
            Assert.That(root.GetProperty("child").GetProperty("depth").GetInt32(), Is.EqualTo(2));
            Assert.That(root.TryGetProperty("kid", out _), Is.False);
        }

        [Test]
        public async SysTask ReadonlyStruct_GoesThroughJsonSrcGen()
        {
            var r = await _client.GetStringAsync("/app/readonly-struct");
            Assert.That(r, Does.Contain("\"why\":2"));
        }
    }
}
