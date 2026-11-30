using System;
using System.Collections.Generic;

[assembly: JsonSrcGen.JsonList(typeof(PairedLib.Rec))]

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

        public static int Utf8One() => Converter.ToJsonUtf8(One).Length;
        public static int Utf8List() => Converter.ToJsonUtf8(Many).Length;
        public static int StringOne() => Converter.ToJson(One).Length;
        public static int StringList() => Converter.ToJson(Many).Length;
        public static string TextOne() => Converter.ToJson(One).ToString();
        public static string TextList() => Converter.ToJson(Many).ToString();
    }
}
