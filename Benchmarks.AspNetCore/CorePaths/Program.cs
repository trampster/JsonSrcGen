using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

[assembly: JsonSrcGen.JsonList(typeof(CorePaths.Rec))]
[assembly: JsonSrcGen.JsonList(typeof(CorePaths.TextRec))]

namespace CorePaths
{
    [JsonSrcGen.Json]
    public class Rec
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public bool Active { get; set; }
    }

    [JsonSrcGen.Json]
    public class TextRec
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }
    }

    public enum Size { Small_1, Large_1000 }
    public enum Text { Ascii, Cyrillic }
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

        public static string Str(Text t, int i, string field)
        {
            const string ascii = "The quick brown fox jumps over the lazy dog";
            const string cyr = "Быстрая коричневая лиса прыгает через собаку";
            return field + "-" + i + " " + (t == Text.Ascii ? ascii : cyr);
        }

        public static TextRec MakeText(Text t, int i) => new TextRec { Id = i, Title = Str(t, i, "t"), Description = Str(t, i, "d") + " " + Str(t, i, "d2"), Author = Str(t, i, "a") };
        public static List<TextRec> MakeTextList(Text t, int n) { var l = new List<TextRec>(n); for (int i = 0; i < n; i++) l.Add(MakeText(t, i)); return l; }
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

    // ToJsonUtf8 through the public converter: steady state (thread-static builder already grown) and a first call on a fresh thread
    // (thread-static builder created and grown from 5 bytes; thread start/join cost is included in that case, identically in both variants).
    [MemoryDiagnoser]
    [MediumRunJob]
    public class CoreSerialize
    {
        [Params(Size.Small_1, Size.Large_1000)] public Size Size;
        [Params(Text.Ascii, Text.Cyrillic)] public Text Text;

        readonly JsonSrcGen.JsonConverter _c = new JsonSrcGen.JsonConverter();
        TextRec _one; List<TextRec> _many; int _len;

        [GlobalSetup]
        public void Setup()
        {
            _one = Data.MakeText(Text, 7); _many = Data.MakeTextList(Text, 1000);
            // Prime the thread-static builder with ASCII first: on master a COLD builder (5-byte buffer) throws ArgumentException on the first long non-ASCII string
            // (the bug this PR fixes), which would make the steady-state case unmeasurable. The FirstCallOnFreshThread case measures the cold path.
            _c.ToJsonUtf8(Data.MakeTextList(Text.Ascii, 1000)); _c.ToJsonUtf8(_many);
        }

        [Benchmark]
        public int ToJsonUtf8_Steady() => Size == Size.Small_1 ? _c.ToJsonUtf8(_one).Length : _c.ToJsonUtf8(_many).Length;

        [Benchmark]
        public int ToJsonUtf8_FirstCallOnFreshThread()
        {
            var t = new Thread(() => _len = Size == Size.Small_1 ? _c.ToJsonUtf8(_one).Length : _c.ToJsonUtf8(_many).Length);
            t.Start(); t.Join(); return _len;
        }
    }

    // The changed method itself: JsonUtf8Builder.Append(string) / Append(ReadOnlySpan<char>). A fresh builder per operation is possible
    // here because the builder is a public injected type. Cold = new builder (5-byte buffer) grown by this call; Warm = reused builder, Clear() each op.
    [MemoryDiagnoser]
    [MediumRunJob]
    public class BuilderAppend
    {
        [Params(Size.Small_1, Size.Large_1000)] public Size Size;
        [Params(Text.Ascii, Text.Cyrillic)] public Text Text;

        string[] _strings; JsonSrcGen.JsonUtf8Builder _warm = new JsonSrcGen.JsonUtf8Builder();

        [GlobalSetup]
        public void Setup() { _strings = new string[Data.Count(Size)]; for (int i = 0; i < _strings.Length; i++) _strings[i] = Data.Str(Text, i, "value"); _warm.Append(new string('a', 4096)); Warm(); }

        [Benchmark]
        public int Cold_AppendString() { var b = new JsonSrcGen.JsonUtf8Builder(); foreach (var s in _strings) b.Append(s); return b.AsSpan().Length; }

        [Benchmark]
        public int Cold_AppendSpan() { var b = new JsonSrcGen.JsonUtf8Builder(); foreach (var s in _strings) b.Append(s.AsSpan()); return b.AsSpan().Length; }

        [Benchmark]
        public int Warm_AppendString() => Warm();

        int Warm() { _warm.Clear(); foreach (var s in _strings) _warm.Append(s); return _warm.AsSpan().Length; }
    }

    public static class Program
    {
        public static void Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--verify") { Verify(); return; }
            BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
        }

        // Correctness table (no timing): does each unknown-property shape deserialize to the right values, and do UTF-8 outputs round-trip?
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
            Console.WriteLine("== ToJsonUtf8 round-trip (UTF-8 bytes decode to the same strings) ==");
            foreach (Text t in Enum.GetValues(typeof(Text)))
            {
                var list = Data.MakeTextList(t, 1000);
                var back = new List<TextRec>(); c.FromJson(back, (ReadOnlySpan<byte>)c.ToJsonUtf8(list).ToArray());
                bool ok = back.Count == 1000; for (int i = 0; ok && i < 1000; i++) ok = back[i].Title == list[i].Title && back[i].Description == list[i].Description && back[i].Author == list[i].Author;
                Console.WriteLine($"{t}: {(ok ? "OK" : "WRONG")} ({c.ToJsonUtf8(list).Length} bytes)");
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
