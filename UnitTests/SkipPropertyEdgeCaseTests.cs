using NUnit.Framework;
using JsonSrcGen;
using System;
using System.Collections.Generic;
using System.Text;

namespace UnitTests
{
    // Edge cases for SkipProperty (a scalar loop per value, with nested loops for strings and containers).
    // Every pattern is tried at every offset from 0 to 130 so that escapes and terminators land at every position
    // relative to the start of the value, including any block size a future vectorized scan might use.
    // SkipProperty must return the slice starting at the ',' or '}' that ends the value at depth 0.
    public class SkipPropertyEdgeCaseTests
    {
        const string Tail = ",\"Aaa\":42}";
        const int MaxOffset = 130;

        // A string value with 'offset' padding characters before the interesting escape sequence.
        // Each entry: (description, prefix inside the string, suffix inside the string). The string is
        // "\"" + pad + prefix + suffix + "\"", so the escape starts at value offset 1 + offset.
        static readonly (string Name, string Inside)[] StringPatterns =
        {
            ("escaped quote then structural bytes", "\\\"{[,]}\\\""),
            ("backslash is the last byte before the closing quote", "\\\\"),
            ("two escaped backslashes then an escaped quote", "\\\\\\\\\\\"x"),
            ("four escaped backslashes before the closing quote", "\\\\\\\\\\\\\\\\"),
            ("escaped backslash then comma and brace", "\\\\,}\\\\\\\""),
            ("unicode escape and solidus", "\\u0022\\/\\b\\n"),
            ("structural bytes only", "},]{[\"".Replace("\"", "\\\"")),
        };

        static readonly string[] Paddings = { "a", "Т", "ќ", "Ż", "Ĭ", "ś", "Ŝ", "Ž", "😀", "|" };

        static IEnumerable<string> PaddedStrings()
        {
            foreach (var (_, inside) in StringPatterns)
            foreach (var padChar in Paddings)
            for (int offset = 0; offset <= MaxOffset; offset++)
            {
                var pad = new StringBuilder();
                while (pad.Length < offset) pad.Append(padChar);
                yield return "\"" + pad.ToString(0, offset) + inside + "\"";
            }
        }

        static ReadOnlySpan<char> Skip(string json) => JsonSpanExtensions.SkipProperty(json.AsSpan());
        static ReadOnlySpan<byte> Skip(byte[] json) => JsonUtf8SpanExtensions.SkipProperty((ReadOnlySpan<byte>)json);

        static void AssertSkipsTo(string value, string tail)
        {
            string json = value + tail;
            Assert.That(Skip(json).ToString(), Is.EqualTo(tail), "string: " + json);
            Assert.That(Encoding.UTF8.GetString(Skip(Encoding.UTF8.GetBytes(json))), Is.EqualTo(tail), "utf8: " + json);
        }

        static void AssertThrows(string json)
        {
            var bytes = Encoding.UTF8.GetBytes(json);
            Assert.Throws<InvalidJsonException>(() => Skip(json), "string: " + json);
            Assert.Throws<InvalidJsonException>(() => Skip(bytes), "utf8: " + json);
        }

        [Test]
        public void StringValue_EscapesAtEveryOffset_SkipsToTerminator()
        {
            foreach (var value in PaddedStrings())
            {
                AssertSkipsTo(value, Tail);
                AssertSkipsTo(value, "}");
            }
        }

        [Test]
        public void StringValueInsideContainers_EscapesAtEveryOffset_SkipsToTerminator()
        {
            foreach (var value in PaddedStrings())
            {
                AssertSkipsTo("[" + value + "," + value + "]", Tail);
                AssertSkipsTo("{\"k\":" + value + ",\"m\":[" + value + "]}", Tail);
            }
        }

        [Test]
        public void ScalarValues_AtEveryLength_SkipToTerminator()
        {
            for (int length = 1; length <= MaxOffset; length++)
            {
                AssertSkipsTo(new string('7', length), Tail);
                AssertSkipsTo(new string('7', length), "}");
                AssertSkipsTo(" " + new string('1', length) + ".5e3 ", Tail);
            }
            AssertSkipsTo("true", Tail);
            AssertSkipsTo("null", "}");
        }

        [Test]
        public void DeeplyNestedArraysAndObjects_SkipToTerminator()
        {
            foreach (int depth in new[] { 1, 2, 15, 16, 17, 31, 32, 33, 64, 200, 1000 })
            {
                AssertSkipsTo(new string('[', depth) + "1,\"],}\"," + new string(']', depth), Tail);
                var obj = new StringBuilder();
                for (int i = 0; i < depth; i++) obj.Append("{\"a,}\":[1,{\"b\":\"\\\"}\"},");
                obj.Append("0");
                for (int i = 0; i < depth; i++) obj.Append("]}");
                AssertSkipsTo(obj.ToString(), Tail);
                AssertSkipsTo(obj.ToString(), "}");
            }
        }

        [Test]
        public void ArraysOfObjects_AtEveryOffset_SkipToTerminator()
        {
            for (int offset = 0; offset <= MaxOffset; offset++)
            {
                string pad = new string(' ', offset);
                AssertSkipsTo(pad + "[{\"a\":1,\"b\":\"x\"},{\"a\":2,\"b\":\"y\"}]", Tail);
                AssertSkipsTo("[" + pad + "{\"a\":{\"b\":[1,2]},\"c\":\"d\"}" + pad + "]", Tail);
            }
        }

        [Test]
        public void UnterminatedValues_Throw()
        {
            AssertThrows("");
            AssertThrows("12345");
            for (int offset = 0; offset <= MaxOffset; offset++)
            {
                string pad = new string('a', offset);
                AssertThrows("\"" + pad);                        // string never closed
                AssertThrows("\"" + pad + "\\");                 // ends on a backslash
                AssertThrows("\"" + pad + "\\\"");               // only quote is escaped
                AssertThrows("\"" + pad + "\\\\\\\"");           // \\ then escaped quote
                AssertThrows("\"" + pad + ",}]\\\",}");          // terminators only inside the string
                AssertThrows("[" + pad + ",1");                  // comma inside unclosed array
                AssertThrows("{\"a\":[1,{\"b\":\"" + pad + "\"}"); // unclosed object
            }
            AssertThrows(new string('[', 1000));
            AssertThrows(new string('{', 1000) + new string('}', 999));
        }

        // Kinds of nested containers, outermost first: true for '[', false for '{'. The patterns mix both kinds irregularly.
        static bool[] MixedKinds(int depth, int seed)
        {
            var random = new Random(seed);
            var kinds = new bool[depth];
            for (int i = 0; i < depth; i++) kinds[i] = random.Next(3) != 0;
            return kinds;
        }

        static string Open(bool isArray) => isArray ? "[1,\"],}\"," : "{\"k,]\":";
        static string Close(bool isArray) => isArray ? "]" : "}";
        static string WrongClose(bool isArray) => isArray ? "}" : "]";

        // Containers 1..kinds.Length opened, then closed innermost first; container number mismatchAt (1 = outermost, 0 = none)
        // is closed with the wrong bracket and the rest are closed correctly, so a skip that does not check kinds ends cleanly.
        static string Nested(bool[] kinds, int mismatchAt)
        {
            var sb = new StringBuilder();
            foreach (bool isArray in kinds) sb.Append(Open(isArray));
            sb.Append('0');
            for (int level = kinds.Length; level >= 1; level--)
            {
                bool isArray = kinds[level - 1];
                if (!isArray) sb.Append(",\"z\":\"}]\""); // one more member before the object closes
                sb.Append(level == mismatchAt ? WrongClose(isArray) : Close(isArray));
            }
            return sb.ToString();
        }

        static readonly int[] Depths = { 1, 2, 3, 62, 63, 64, 65, 66, 127, 128, 129, 130, 200, 257, 1000 };

        [Test]
        public void MixedNesting_AnyDepth_SkipsToTerminator()
        {
            foreach (int depth in Depths)
            for (int seed = 0; seed < 4; seed++)
            {
                string value = Nested(MixedKinds(depth, seed), 0);
                AssertSkipsTo(value, Tail);
                AssertSkipsTo(value, "}");
            }
            // alternating kinds and all of one kind, past the 64 levels kept in one word
            foreach (int depth in new[] { 64, 65, 129, 300 })
            {
                var alternating = new bool[depth];
                for (int i = 0; i < depth; i++) alternating[i] = (i & 1) == 0;
                AssertSkipsTo(Nested(alternating, 0), Tail);
                AssertSkipsTo(Nested(new bool[depth], 0), Tail);
                AssertSkipsTo(Nested(Array.ConvertAll(new bool[depth], _ => true), 0), Tail);
            }
        }

        [Test]
        public void MismatchedClose_AtDepth1_Throws()
        {
            AssertThrows("[1}" + Tail);
            AssertThrows("{\"a\":1]" + Tail);
            AssertThrows("[[1]}" + Tail);
            AssertThrows("{\"a\":[1]]" + Tail);
            AssertThrows("[\"]\"}" + Tail);     // the ']' in the string does not count
            // a ']' after a complete value at depth 0 closes nothing the value opened
            AssertThrows("1]" + Tail);
            AssertThrows("\"s\"]" + Tail);
            AssertThrows("[1]]" + Tail);
            AssertThrows("]" + Tail);
        }

        [Test]
        public void MismatchedClose_AtEveryDepthAndLevel_Throws()
        {
            foreach (int depth in Depths)
            for (int seed = 0; seed < 4; seed++)
            {
                var kinds = MixedKinds(depth, seed);
                // levels at and around the 64-level word, in the spilled part (> 64) and after it is restored (< 64)
                foreach (int level in new[] { 1, 2, 32, 63, 64, 65, 66, 100, 128, 129, 130, 200, 256, 257, depth - 1, depth })
                {
                    if (level < 1 || level > depth) continue;
                    AssertThrows(Nested(kinds, level) + Tail);
                }
            }
        }

        // Byte-by-byte reference with the required semantics. Returns the index of the terminating ',' or '}', or -1 if it
        // would throw (end of input, or a ']' or '}' that does not close the innermost open container; at depth 0 the value is
        // inside an object, so '}' ends it and ']' is a mismatch).
        static int Reference(IReadOnlyList<int> units)
        {
            var open = new Stack<int>();
            bool inString = false;
            for (int index = 0; index < units.Count; index++)
            {
                int c = units[index];
                if (inString)
                {
                    if (c == '\\') index++;
                    else if (c == '"') inString = false;
                    continue;
                }
                switch (c)
                {
                    case '"': inString = true; break;
                    case '{':
                    case '[': open.Push(c); break;
                    case ']':
                        if (open.Count == 0 || open.Pop() != '[') return -1;
                        break;
                    case '}':
                        if (open.Count == 0) return index;
                        if (open.Pop() != '{') return -1;
                        break;
                    case ',':
                        if (open.Count == 0) return index;
                        break;
                }
            }
            return -1;
        }

        static int Actual(string json)
        {
            try { return json.Length - Skip(json).Length; }
            catch (InvalidJsonException) { return -1; }
        }

        static int Actual(byte[] json)
        {
            try { return json.Length - Skip(json).Length; }
            catch (InvalidJsonException) { return -1; }
        }

        [Test]
        public void RandomInputs_MatchByteByByteReference()
        {
            // Mostly structural and escape characters, plus non-ASCII characters whose low byte equals a structural
            // character (U+0422 -> 0x22, U+045C -> 0x5C, U+017B -> 0x7B, U+012C -> 0x2C, U+015D -> 0x5D, U+017D -> 0x7D):
            // the char variant must compare whole chars, never a truncated byte.
            string[] alphabet = { "\"", "\\", "{", "}", "[", "]", ",", ":", "a", "1", " ", "|", "Т", "ќ", "Ż", "Ĭ", "ŝ", "Ž", "😀", "\"\"", "\\\\", "aaaaaaaaaaaaaaaa" };
            var random = new Random(20261129);
            for (int n = 0; n < 20000; n++)
            {
                var sb = new StringBuilder();
                int tokens = random.Next(0, 80);
                for (int t = 0; t < tokens; t++) sb.Append(alphabet[random.Next(alphabet.Length)]);
                string json = sb.ToString();
                byte[] bytes = Encoding.UTF8.GetBytes(json);

                var chars = new List<int>(json.Length); foreach (char ch in json) chars.Add(ch);
                var units = new List<int>(bytes.Length); foreach (byte b in bytes) units.Add(b);

                Assert.That(Actual(json), Is.EqualTo(Reference(chars)), "string: " + json);
                Assert.That(Actual(bytes), Is.EqualTo(Reference(units)), "utf8: " + json);
            }
        }
    }

    // The same edge cases through the generated converter: an unknown property is skipped and the following known property is read.
    public class SkipPropertyEdgeCaseConverterTests
    {
        static IEnumerable<string> UnknownValues()
        {
            for (int offset = 0; offset <= 70; offset++)
            {
                string pad = new string('x', offset);
                yield return "\"" + pad + "\\\"Aaa\\\":1,\\\\\"";
                yield return "\"" + pad + "\\\\\\\\\\\"}\"";
                yield return "[" + pad.Replace("x", "1,") + "{\"Aaa\":2},\"" + pad + "\\\\\"]";
                yield return "{\"o\":{\"Aaa\":3,\"p\":[\"" + pad + "\\\"]\"]}}";
            }
        }

        [Test]
        public void UnknownPropertyWithEscapesAtEveryOffset_FollowingKnownPropertyIsRead()
        {
            var converter = new JsonConverter();
            foreach (var value in UnknownValues())
            {
                string json = "{\"Unknown\":" + value + ",\"Aaaa\":42}";

                var fromString = new JsonExtraPropertyClass();
                converter.FromJson(fromString, json);
                Assert.That((fromString.Aaa, fromString.Aaaa, fromString.Aaaaa), Is.EqualTo((0, 42, 0)), "string: " + json);

                var fromUtf8 = new JsonExtraPropertyClass();
                converter.FromJson(fromUtf8, Encoding.UTF8.GetBytes(json));
                Assert.That((fromUtf8.Aaa, fromUtf8.Aaaa, fromUtf8.Aaaaa), Is.EqualTo((0, 42, 0)), "utf8: " + json);
            }
        }
    }
}
