using System;
using System.Linq;
using JsonSrcGen;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace AspNetCoreTests.OptOut
{
    // Would fail to compile (or be mis-classified) if the MVC formatter were emitted: it has a 'required' member.
    [Json]
    public class RequiredModel
    {
        [JsonName("req_value")]
        public required int Value { get; set; }
    }

    // References MVC so that, without the opt-out, the generator would see ASP.NET Core and emit formatters.
    [ApiController]
    [Route("optout")]
    public class OptOutController : ControllerBase
    {
        [HttpGet("model")] public RequiredModel Get() => new RequiredModel { Value = 1 };
    }

    public class OptOutTests
    {
        [Test]
        public void InputFormatter_IsNotEmitted()
            => Assert.That(typeof(JsonSrcGen.JsonConverter).Assembly.GetType("JsonSrcGen.JsonSrcGenInputFormatter"), Is.Null);

        [Test]
        public void NoJsonSrcGenAspNetCoreTypes_AreEmitted()
        {
            var names = typeof(JsonSrcGen.JsonConverter).Assembly.GetTypes()
                .Where(t => t.FullName != null && t.FullName.StartsWith("JsonSrcGen.", StringComparison.Ordinal)
                            && (t.Name.Contains("Formatter") || t.Name.Contains("AspNetCore") || t.Name.Contains("MvcBuilder")))
                .Select(t => t.FullName)
                .ToList();
            Assert.That(names, Is.Empty, string.Join(", ", names));
        }

        [Test]
        public void JsonConverter_StillWorksForTheModel()
        {
            var converter = new JsonSrcGen.JsonConverter();
            var json = converter.ToJson(new RequiredModel { Value = 7 }).ToString();
            Assert.That(json, Is.EqualTo("{\"req_value\":7}"));

            var parsed = new RequiredModel { Value = 0 };
            converter.FromJson(parsed, "{\"req_value\":9}");
            Assert.That(parsed.Value, Is.EqualTo(9));
        }
    }
}
