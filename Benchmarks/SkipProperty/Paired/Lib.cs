using System;
using System.Collections.Generic;

[assembly: JsonSrcGen.JsonList(typeof(PairedLib.Rec))]

namespace PairedLib
{
    // Compiled three times (LibA, LibB, LibC), each with the generator selected by its project, so that one process can
    // run the generated deserializers of two generator versions side by side.
    [JsonSrcGen.Json]
    public class Rec
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public bool Active { get; set; }
    }

    public static class Parser
    {
        static readonly JsonSrcGen.JsonConverter Converter = new JsonSrcGen.JsonConverter();
        static readonly Rec One = new Rec();

        // Same calls as Benchmarks/SkipProperty CoreDeserialize: Small_1 reuses one object, Large_1000 fills a new list.
        public static int Utf8One(byte[] json) { Converter.FromJson(One, (ReadOnlySpan<byte>)json); return One.Id; }
        public static int Utf8List(byte[] json) { var list = new List<Rec>(); Converter.FromJson(list, (ReadOnlySpan<byte>)json); return list.Count; }
        public static int StringOne(string json) { Converter.FromJson(One, json.AsSpan()); return One.Id; }
        public static int StringList(string json) { var list = new List<Rec>(); Converter.FromJson(list, json.AsSpan()); return list.Count; }
    }
}
