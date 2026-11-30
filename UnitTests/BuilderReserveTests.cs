using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using JsonSrcGen;
using NUnit.Framework;

namespace UnitTests
{
    // The builders reserve space before formatting a double, float or decimal and do not check whether formatting
    // succeeded. The reservation must cover the longest shortest-round-trip form (double 24, decimal 31 characters),
    // otherwise a value that lands near the end of the buffer is silently dropped. The thread-static builders start
    // at 5 bytes/characters, so each case runs on a fresh thread to exercise the early growth steps of a cold builder.
    public class BuilderReserveTests
    {
        const decimal LongestDecimal = -7.9228162514264337593543950335m; // 31 characters
        const double LongestDouble = -2.2250738585072014E-308;           // 24 characters
        const float LongestFloat = -1.17549435E-38f;                     // 15 characters

        static void OnFreshThread(Action action)
        {
            Exception error = null;
            var thread = new Thread(() =>
            {
                try { action(); } catch (Exception e) { error = e; }
            });
            thread.Start();
            thread.Join();
            if (error != null) ExceptionDispatchInfo.Capture(error).Throw();
        }

        // Fails unless the output is exactly one syntactically valid JSON value.
        static void AssertValidJson(byte[] utf8)
        {
            try
            {
                var reader = new Utf8JsonReader(utf8);
                if (!reader.Read()) throw new JsonException("Empty output.");
                while (reader.Read()) { }
            }
            catch (JsonException e)
            {
                Assert.Fail("Invalid JSON (" + e.Message + "): " + Encoding.UTF8.GetString(utf8));
            }
        }

        static List<double> RandomNegativeDoubles(Random random, int count)
        {
            var list = new List<double>();
            while (list.Count < count)
            {
                double value = -Math.Abs(BitConverter.Int64BitsToDouble(random.NextInt64(long.MinValue, long.MaxValue)));
                if (double.IsFinite(value)) list.Add(value);
            }
            return list;
        }

        static List<float> RandomNegativeFloats(Random random, int count)
        {
            var list = new List<float>();
            while (list.Count < count)
            {
                float value = -Math.Abs(BitConverter.Int32BitsToSingle(random.Next(int.MinValue, int.MaxValue)));
                if (float.IsFinite(value)) list.Add(value);
            }
            return list;
        }

        static void AssertListRoundTrips<T>(List<T> list, Func<JsonConverter, List<T>, byte[]> toJsonUtf8, Func<JsonConverter, List<T>, string> toJson)
        {
            var converter = new JsonConverter();
            var utf8 = toJsonUtf8(converter, list);
            AssertValidJson(utf8);
            Assert.That(JsonSerializer.Deserialize<List<T>>(utf8), Is.EqualTo(list), Encoding.UTF8.GetString(utf8));

            var text = toJson(converter, list);
            AssertValidJson(Encoding.UTF8.GetBytes(text));
            Assert.That(JsonSerializer.Deserialize<List<T>>(text), Is.EqualTo(list), text);
        }

        [Test]
        public void DoubleList_ColdBuilder_EverySizeIsValidJson_AndRoundTrips()
        {
            var random = new Random(24);
            for (int size = 1; size <= 600; size++)
            {
                var list = RandomNegativeDoubles(random, size);
                list[random.Next(size)] = LongestDouble;
                OnFreshThread(() => AssertListRoundTrips(list, (c, l) => c.ToJsonUtf8(l).ToArray(), (c, l) => c.ToJson(l).ToString()));
            }
        }

        [Test]
        public void DoubleList_ColdBuilder_LongestValues_AreValidJson([Range(1, 64)] int size)
        {
            var list = Enumerable.Repeat(LongestDouble, size).ToList();
            OnFreshThread(() => AssertListRoundTrips(list, (c, l) => c.ToJsonUtf8(l).ToArray(), (c, l) => c.ToJson(l).ToString()));
        }

        [Test]
        public void FloatList_ColdBuilder_EverySizeIsValidJson_AndRoundTrips()
        {
            var random = new Random(15);
            for (int size = 1; size <= 600; size++)
            {
                var list = RandomNegativeFloats(random, size);
                list[random.Next(size)] = LongestFloat;
                OnFreshThread(() => AssertListRoundTrips(list, (c, l) => c.ToJsonUtf8(l).ToArray(), (c, l) => c.ToJson(l).ToString()));
            }
        }

        // Negative decimals of every length from 2 to 31 characters.
        static readonly decimal[] DecimalsOfEveryLength = new[] { "-7" }
            .Concat(Enumerable.Range(1, 28).Select(k => "-7." + "9228162514264337593543950335".Substring(0, k)))
            .Select(s => decimal.Parse(s, CultureInfo.InvariantCulture))
            .ToArray();

        [Test]
        public void Decimals_ColdBuilder_AreValidJson_AndRoundTrip()
        {
            Assert.That(DecimalsOfEveryLength[^1], Is.EqualTo(LongestDecimal));
            // No decimal list root is declared in this project (adding one would change the generated converter), so vary
            // the length of the values written before and between the longest decimals to move them across the cold
            // builder's growth boundaries.
            var nullables = DecimalsOfEveryLength.Select(d => (decimal?)d).Prepend(null).ToArray();
            foreach (var first in nullables)
                foreach (var value in DecimalsOfEveryLength)
                {
                    var source = new JsonDecimal { DecNull = first, Min = LongestDecimal, Value = value, Value2 = LongestDecimal };
                    OnFreshThread(() =>
                    {
                        var converter = new JsonConverter();
                        var utf8 = converter.ToJsonUtf8(source).ToArray();
                        AssertValidJson(utf8);
                        AssertDecimals(converter, source, utf8);

                        var text = converter.ToJson(source).ToString();
                        AssertValidJson(Encoding.UTF8.GetBytes(text));
                        AssertDecimals(converter, source, Encoding.UTF8.GetBytes(text));
                    });
                }
        }

        static void AssertDecimals(JsonConverter converter, JsonDecimal expected, byte[] utf8)
        {
            var text = Encoding.UTF8.GetString(utf8);
            using var document = JsonDocument.Parse(utf8);
            var root = document.RootElement;
            Assert.That(root.GetProperty("DecNull").ValueKind == JsonValueKind.Null ? (decimal?)null : root.GetProperty("DecNull").GetDecimal(), Is.EqualTo(expected.DecNull), text);
            Assert.That(root.GetProperty("Min").GetDecimal(), Is.EqualTo(expected.Min), text);
            Assert.That(root.GetProperty("Value").GetDecimal(), Is.EqualTo(expected.Value), text);
            Assert.That(root.GetProperty("Value2").GetDecimal(), Is.EqualTo(expected.Value2), text);

            var actual = new JsonDecimal();
            converter.FromJson(actual, utf8);
            Assert.That(actual.DecNull, Is.EqualTo(expected.DecNull), text);
            Assert.That(actual.Min, Is.EqualTo(expected.Min), text);
            Assert.That(actual.Value, Is.EqualTo(expected.Value), text);
            Assert.That(actual.Value2, Is.EqualTo(expected.Value2), text);
        }
    }
}
