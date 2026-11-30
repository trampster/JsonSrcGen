using System.Collections.Generic;
using System.Text.Json;
using JsonSrcGen;
using Microsoft.AspNetCore.Mvc;

[assembly: JsonList(typeof(AspNetCoreTests.Integration.Item))]

namespace AspNetCoreTests.Integration
{
    [Json]
    public class Item
    {
        public int Id { get; set; }

        [JsonName("full_name")]
        public string Name { get; set; } = "";
    }

    [Json]
    public class Payload
    {
        // Renamed so that System.Text.Json would NOT bind these: proves JsonSrcGen handled the body.
        [JsonName("pay_id")]
        public int Id { get; set; }

        [JsonName("text_blob")]
        public string Blob { get; set; } = "";

        public List<Item> Items { get; set; } = new List<Item>();
    }

    // Not [Json]: must fall back to System.Text.Json (camelCase).
    public class Unknown
    {
        public string Title { get; set; } = "";
    }

    // Not [Json]: only Newtonsoft.Json honours the attribute, System.Text.Json would write "Title".
    public class NewtonsoftOnly
    {
        [Newtonsoft.Json.JsonProperty("ns_title")]
        public string Title { get; set; } = "";
    }

    [ApiController]
    [Route("api")]
    public class EchoController : ControllerBase
    {
        [HttpPost("payload")] public Payload Echo(Payload value) => value;

        [HttpGet("health")] public string Health() => "ok";

        [HttpGet("string")] public string Str() => "plain text";

        [HttpGet("null")]
        public ObjectResult Null() => new ObjectResult(null) { DeclaredType = typeof(Payload) };

        [HttpGet("unknown")] public Unknown GetUnknown() => new Unknown { Title = "hi" };

        [HttpPost("unknown")] public Unknown EchoUnknown(Unknown value) => value;

        [HttpGet("ns")] public NewtonsoftOnly GetNs() => new NewtonsoftOnly { Title = "hi" };

        [HttpPost("ns")] public NewtonsoftOnly EchoNs(NewtonsoftOnly value) => value;

        [HttpGet("big")] public Payload Big(int items, int blob) => TestData.Build(items, blob);

        // A small response describing a (possibly large) request, so allocation measurements see mostly the request side.
        [HttpPost("payload-summary")]
        public Item Summary(Payload value) => new Item
        {
            Id = value.Blob.Length,
            Name = value.Id + ":" + value.Items.Count + ":" + (value.Items.Count > 0 ? value.Items[value.Items.Count - 1].Name : "") + ":" + value.Blob.Trim('x').Length,
        };
    }

    public static class TestData
    {
        public static Payload Build(int items, int blob)
        {
            var p = new Payload { Id = 42, Blob = new string('x', blob) };
            for (int i = 0; i < items; i++) p.Items.Add(new Item { Id = i, Name = "name\u00e9" + i });
            return p;
        }

        // Written with the wire names so the expectation is independent of JsonSrcGen.
        public static byte[] ToWire(Payload p)
        {
            var ms = new System.IO.MemoryStream();
            using (var w = new Utf8JsonWriter(ms))
            {
                w.WriteStartObject();
                w.WriteNumber("pay_id", p.Id);
                w.WriteString("text_blob", p.Blob);
                w.WriteStartArray("Items");
                foreach (var i in p.Items)
                {
                    w.WriteStartObject();
                    w.WriteNumber("Id", i.Id);
                    w.WriteString("full_name", i.Name);
                    w.WriteEndObject();
                }
                w.WriteEndArray();
                w.WriteEndObject();
            }
            return ms.ToArray();
        }
    }
}
