using System;
using System.Collections.Generic;

[assembly: JsonSrcGen.JsonList(typeof(PairedLib.Rec))]
[assembly: JsonSrcGen.JsonList(typeof(PairedLib.Mixed))]

namespace PairedLib
{
    // Compiled three times (LibA, LibB, LibC) with the generator selected by each project (round 9: numeric builder reserve).
    [JsonSrcGen.Json]
    public class Rec
    {
        public int Id { get; set; }
        public double Price { get; set; }
        public double Weight { get; set; }
        public double Ratio { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public float Score { get; set; }
        public float Delta { get; set; }
    }

    [JsonSrcGen.Json]
    public class Inner
    {
        public string Label { get; set; }
        public int Count { get; set; }
        public Guid Key { get; set; }
    }

    // Round 10: a mixed model that exercises all three serializer-core changes together (string resize incl. multibyte, Guid table, numeric reserve).
    [JsonSrcGen.Json]
    public class Mixed
    {
        public int Id { get; set; }
        public string Name { get; set; }          // ASCII
        public string Title { get; set; }         // multibyte (Cyrillic, CJK, accent)
        public string Notes { get; set; }         // longer text with an escape and a multibyte tail
        public Guid Uid { get; set; }
        public Guid Other { get; set; }
        public double Price { get; set; }
        public decimal Amount { get; set; }
        public float Score { get; set; }
        public long Big { get; set; }
        public bool Active { get; set; }
        public Inner Child { get; set; }
        public List<int> Numbers { get; set; }
        public List<string> Labels { get; set; }
    }

    public static class Serializer
    {
        static readonly JsonSrcGen.JsonConverter Converter = new JsonSrcGen.JsonConverter();

        public static Rec Make(int i) => new Rec
        {
            Id = i,
            Price = i * 1.37 + 0.123456789012,
            Weight = 1.0 / (i + 3),
            Ratio = -(i + 0.5) * 1e-5,
            Amount = i * 12.3456789m + 0.0000001m,
            Tax = -i * 0.0825m,
            Score = i * 0.1f + 0.3f,
            Delta = -1f / (i + 7),
        };

        public static Rec One = Make(7);
        public static List<Rec> Many = MakeMany();
        static List<Rec> MakeMany() { var l = new List<Rec>(); for (int i = 0; i < 1000; i++) l.Add(Make(i)); return l; }

        public static Mixed MakeMixed(int i) => new Mixed
        {
            Id = i,
            Name = "item-" + i,
            Title = "\u0416\u0443\u0440\u043d\u0430\u043b \u4e2d\u6587\u6807\u9898 caf\u00e9 #" + i,
            Notes = "Line one \"quoted\" and back\\slash, then \u043f\u0440\u0438\u0432\u0435\u0442 \u4e16\u754c " + new string('x', i % 40) + " \u2603 end",
            Uid = new Guid(i, 0x1a2b, 0x3c4d, 0xde, 0xad, 0xbe, 0xef, 0x01, 0x23, 0x45, 0x67),
            Other = new Guid("12141618-1a1c-1e10-1214-161812345678"),
            Price = i * 1.37 + 0.123456789012,
            Amount = i * 12.3456789m + 0.0000001m,
            Score = i * 0.1f + 0.3f,
            Big = 9000000000000L + i,
            Active = (i & 1) == 0,
            Child = new Inner { Label = "child-\u0434\u0435\u0442\u0438-" + i, Count = i * 3, Key = new Guid(i + 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11) },
            Numbers = new List<int> { i, i + 1, i + 2, -i, 100000 + i },
            Labels = new List<string> { "a", "b\u00e9", "\u4e2d" + i },
        };

        public static Mixed MixedOne = MakeMixed(7);
        public static List<Mixed> MixedMany = MakeMixedMany();
        static List<Mixed> MakeMixedMany() { var l = new List<Mixed>(); for (int i = 0; i < 1000; i++) l.Add(MakeMixed(i)); return l; }

        public static int MixedUtf8One() => Converter.ToJsonUtf8(MixedOne).Length;
        public static int MixedUtf8List() => Converter.ToJsonUtf8(MixedMany).Length;
        public static int MixedStringOne() => Converter.ToJson(MixedOne).Length;
        public static int MixedStringList() => Converter.ToJson(MixedMany).Length;
        public static string MixedTextOne() => Converter.ToJson(MixedOne).ToString();
        public static string MixedTextList() => Converter.ToJson(MixedMany).ToString();
        public static string MixedUtf8TextOne() => System.Text.Encoding.UTF8.GetString(Converter.ToJsonUtf8(MixedOne));
        public static string MixedUtf8TextList() => System.Text.Encoding.UTF8.GetString(Converter.ToJsonUtf8(MixedMany));

        public static int Utf8One() => Converter.ToJsonUtf8(One).Length;
        public static int Utf8List() => Converter.ToJsonUtf8(Many).Length;
        public static int StringOne() => Converter.ToJson(One).Length;
        public static int StringList() => Converter.ToJson(Many).Length;
        public static string TextOne() => Converter.ToJson(One).ToString();
        public static string TextList() => Converter.ToJson(Many).ToString();
    }
}
