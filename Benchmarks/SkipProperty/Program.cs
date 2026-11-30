using System;
using System.Collections.Generic;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

[assembly: JsonSrcGen.JsonList(typeof(SkipPropertyBench.Rec))]

namespace SkipPropertyBench
{
    [JsonSrcGen.Json]
    public class Rec
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public bool Active { get; set; }
    }

    public enum Size { Small_1, Large_1000 }
    public enum Extra { None_Control, Scalar, EscapedString, IntArray, ObjectArray, NestedObject }

    public static class Data
    {
        public static int Count(Size s) => s == Size.Small_1 ? 1 : 1000;

        public static string ExtraJson(Extra e) => e switch
        {
            Extra.None_Control => null,
            Extra.Scalar => "12345",
            Extra.EscapedString => "\"he said \\\"hi, there\\\" {x} [y]\"",
            Extra.IntArray => "[1,2,3,4,5]",
            Extra.ObjectArray => "[{\"a\":1,\"b\":\"x\"},{\"a\":2,\"b\":\"y\"}]",
            Extra.NestedObject => "{\"a\":{\"b\":[1,2]},\"c\":\"d\"}",
            _ => throw new ArgumentException(),
        };

        // {"Id":i,"Extra":X,"Name":"Item-i sample","Price":p,"Active":b}
        public static string MakeJson(Size size, Extra extra)
        {
            var sb = new StringBuilder();
            int n = Count(size);
            if (size == Size.Large_1000) sb.Append('[');
            for (int i = 0; i < n; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append("{\"Id\":").Append(i);
                var x = ExtraJson(extra);
                if (x != null) sb.Append(",\"Extra\":").Append(x);
                sb.Append(",\"Name\":\"Item-").Append(i).Append(" sample\",\"Price\":").Append(i + 0.5).Append(",\"Active\":").Append((i & 1) == 0 ? "true" : "false").Append('}');
            }
            if (size == Size.Large_1000) sb.Append(']');
            return sb.ToString();
        }
    }

    [MemoryDiagnoser]
    [MediumRunJob]
    public class CoreDeserialize
    {
        [Params(Size.Small_1, Size.Large_1000)] public Size Size;
        [Params(Extra.None_Control, Extra.Scalar, Extra.EscapedString, Extra.IntArray, Extra.ObjectArray, Extra.NestedObject)] public Extra Extra;

        readonly JsonSrcGen.JsonConverter _c = new JsonSrcGen.JsonConverter();
        byte[] _utf8; string _str; Rec _rec = new Rec();

        [GlobalSetup]
        public void Setup() { _str = Data.MakeJson(Size, Extra); _utf8 = Encoding.UTF8.GetBytes(_str); }

        [Benchmark]
        public object Utf8()
        {
            try
            {
                if (Size == Size.Small_1) { _c.FromJson(_rec, (ReadOnlySpan<byte>)_utf8); return _rec; }
                var l = new List<Rec>(); _c.FromJson(l, (ReadOnlySpan<byte>)_utf8); return l;
            }
            catch (Exception e) { return e; }
        }

        [Benchmark]
        public object String()
        {
            try
            {
                if (Size == Size.Small_1) { _c.FromJson(_rec, _str.AsSpan()); return _rec; }
                var l = new List<Rec>(); _c.FromJson(l, _str.AsSpan()); return l;
            }
            catch (Exception e) { return e; }
        }
    }

    public static class Program
    {
        public static void Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--verify") { Verify(); return; }
            BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
        }

        // Correctness table (no timing): does each unknown-property shape deserialize to the right values?
        static void Verify()
        {
            var c = new JsonSrcGen.JsonConverter();
            Console.WriteLine("== Deserialize correctness (known fields must equal expected after skipping the unknown property) ==");
            foreach (var size in new[] { Size.Small_1, Size.Large_1000 })
            foreach (Extra extra in Enum.GetValues(typeof(Extra)))
            {
                string json = Data.MakeJson(size, extra); var bytes = Encoding.UTF8.GetBytes(json);
                Console.WriteLine($"{size,-11} {extra,-14} utf8: {Check(c, size, bytes, null)}   string: {Check(c, size, null, json)}");
            }
        }

        static string Check(JsonSrcGen.JsonConverter c, Size size, byte[] bytes, string str)
        {
            try
            {
                var got = new List<Rec>(); var one = new Rec();
                if (size == Size.Small_1) { if (bytes != null) c.FromJson(one, (ReadOnlySpan<byte>)bytes); else c.FromJson(one, str.AsSpan()); got.Add(one); }
                else if (bytes != null) c.FromJson(got, (ReadOnlySpan<byte>)bytes); else c.FromJson(got, str.AsSpan());
                int n = Data.Count(size);
                if (got.Count != n) return $"WRONG (count {got.Count} != {n})";
                for (int i = 0; i < n; i++)
                {
                    var r = got[i];
                    if (r.Id != i || r.Name != "Item-" + i + " sample" || r.Price != i + 0.5 || r.Active != ((i & 1) == 0))
                        return $"WRONG (item {i}: Id={r.Id} Name={r.Name ?? "null"} Price={r.Price} Active={r.Active})";
                }
                return "OK";
            }
            catch (Exception e) { return "THROWS " + e.GetType().Name; }
        }
    }
}
