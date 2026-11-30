using NUnit.Framework;
using JsonSrcGen;
using System;
using System.Text;

namespace UnitTests
{
    [Json]
    public class PropertyNameEscapeUser
    {
        public string Name {get;set;}
        public string Role {get;set;}
    }

    // Property names are read up to the first quote that is not escaped. A backslash-escaped quote inside a name must not
    // end the name; otherwise the rest of the name is parsed as JSON and can smuggle in a known property (mass assignment).
    public class PropertyNameEscapeTests : PropertyNameEscapeTestsBase
    {
        protected override void FromJson(PropertyNameEscapeUser value, string json)
        {
            _convert.FromJson(value, json);
        }
    }

    public class Utf8PropertyNameEscapeTests : PropertyNameEscapeTestsBase
    {
        protected override void FromJson(PropertyNameEscapeUser value, string json)
        {
            _convert.FromJson(value, Encoding.UTF8.GetBytes(json));
        }
    }

    public abstract class PropertyNameEscapeTestsBase
    {
        protected JsonSrcGen.JsonConverter _convert;

        [SetUp]
        public void Setup()
        {
            _convert = new JsonConverter();
        }

        protected abstract void FromJson(PropertyNameEscapeUser value, string json);

        PropertyNameEscapeUser Parse(string json)
        {
            var user = new PropertyNameEscapeUser();
            FromJson(user, json);
            return user;
        }

        [Test]
        public void EscapedQuoteInPropertyName_DoesNotSmuggleKnownProperty()
        {
            // System.Text.Json reads one unknown property named  x":1,"Role  here
            var user = Parse("{\"Name\":\"bob\",\"x\\\":1,\\\"Role\":\"admin\"}");

            Assert.That(user.Name, Is.EqualTo("bob"));
            Assert.That(user.Role, Is.Null);
        }

        [Test]
        public void EscapedBackslashThenEscapedQuoteInPropertyName_DoesNotSmuggleKnownProperty()
        {
            // name is  x\":1,"Role  (odd run of three backslashes before the first quote)
            var user = Parse("{\"x\\\\\\\":1,\\\"Role\":\"admin\",\"Name\":\"bob\"}");

            Assert.That(user.Name, Is.EqualTo("bob"));
            Assert.That(user.Role, Is.Null);
        }

        [Test]
        public void KnownPropertyHiddenInArrayOfUnknownProperty_IsNotApplied()
        {
            var user = Parse("{\"Name\":\"bob\",\"tags\":[0,\"Role\"],\"x\":\"admin\"}");

            Assert.That(user.Name, Is.EqualTo("bob"));
            Assert.That(user.Role, Is.Null);
        }

        // Invalid JSON: a close that does not match the container it closes. With one depth counter for [] and {} (an earlier
        // revision of this fix) the first two bodies ended the skip of "x" early and bound Role; the third, a stray ']' after
        // a scalar, binds Role on master. All three must throw and leave Role unset.
        [TestCase("{\"Name\":\"bob\",\"x\":[1},\"Role\":\"admin\"]}")]
        [TestCase("{\"x\":{\"a\":1],\"Role\":\"admin\"}}")]
        [TestCase("{\"Name\":\"bob\",\"x\":1],\"Role\":\"admin\"}")]
        public void MismatchedBracketInUnknownValue_Throws_DoesNotBindKnownProperty(string json)
        {
            var user = new PropertyNameEscapeUser();

            Assert.Throws<InvalidJsonException>(() => FromJson(user, json));
            Assert.That(user.Role, Is.Null);
        }

        [TestCase("{\"Role\\\\\":\"admin\",\"Name\":\"bob\"}")]           // name  Role\\  ends at the quote after an even run
        [TestCase("{\"\\\\\\\\\":\"admin\",\"Name\":\"bob\"}")]           // name is four backslashes
        [TestCase("{\"a\\\\\":1,\"Name\":\"bob\"}")]
        [TestCase("{\"\\\"Role\\\"\":\"admin\",\"Name\":\"bob\"}")]       // name  "Role"  with escaped quotes
        [TestCase("{\"R\\u006fle\":\"admin\",\"Name\":\"bob\"}")]         // escaped names are not unescaped, so they match nothing
        public void PropertyNameWithEscapes_IsUnknownAndSkipped(string json)
        {
            var user = Parse(json);

            Assert.That(user.Name, Is.EqualTo("bob"));
            Assert.That(user.Role, Is.Null);
        }

        [Test]
        public void EscapedQuoteAtEveryOffsetInPropertyName_DoesNotSmuggleKnownProperty()
        {
            for (int offset = 0; offset <= 40; offset++)
            {
                string pad = new string('p', offset);
                foreach (string escape in new[] { "\\\"", "\\\\\\\"", "\\\\\\\\\\\"" }) // odd runs: 1, 3, 5 backslashes
                {
                    string json = "{\"Name\":\"bob\",\"" + pad + escape + ":1,\\\"Role\":\"admin\"}";
                    var user = Parse(json);
                    Assert.That((user.Name, user.Role), Is.EqualTo(("bob", (string)null)), json);
                }
            }
        }

// An unknown value nested deeper than the 64-level bit stack continues in the out-of-line SkipDeepContainer; the
        // converter must still skip it and bind the known properties after it.
        [TestCase(65)]
        [TestCase(200)]
        [TestCase(1000)]
        public void UnknownValueNestedDeeperThan64Levels_IsSkipped(int depth)
        {
            string deep = new string('[', depth) + "1,\"Role\"" + new string(']', depth);
            var user = Parse("{\"Name\":\"bob\",\"x\":" + deep + ",\"Role\":\"user\"}");

            Assert.That(user.Name, Is.EqualTo("bob"));
            Assert.That(user.Role, Is.EqualTo("user"));
        }

        [TestCase("{\"Name\":\"bob\",\"Rol")]
        [TestCase("{\"Name")]
        [TestCase("{\"x\\\"")]
        public void UnterminatedPropertyName_Throws(string json)
        {
            var user = new PropertyNameEscapeUser();

            Assert.Throws<InvalidJsonException>(() => FromJson(user, json));
        }

        [Test]
        public void EvenBackslashRunBeforeQuoteAtEveryOffset_EndsPropertyName()
        {
            for (int offset = 0; offset <= 40; offset++)
            {
                string pad = new string('p', offset);
                foreach (string run in new[] { "\\\\", "\\\\\\\\" }) // even runs: 2, 4 backslashes
                {
                    string json = "{\"" + pad + run + "\":\"x\",\"Role\":\"user\",\"Name\":\"bob\"}";
                    var user = Parse(json);
                    Assert.That((user.Name, user.Role), Is.EqualTo(("bob", "user")), json);
                }
            }
        }
    }

    // ReadToQuote itself: returns the json up to the first quote that is not preceded by an odd run of backslashes.
    public class ReadToQuoteTests
    {
        static string ReadChars(string json) => JsonSpanExtensions.ReadToQuote(json.AsSpan()).ToString();
        static string ReadUtf8(string json) => Encoding.UTF8.GetString(JsonUtf8SpanExtensions.ReadToQuote((ReadOnlySpan<byte>)Encoding.UTF8.GetBytes(json)));

        [TestCase("Name\":1", "Name")]
        [TestCase("\":1", "")]
        [TestCase("a\\\"b\":1", "a\\\"b")]
        [TestCase("a\\\\\":1", "a\\\\")]
        [TestCase("a\\\\\\\"b\":1", "a\\\\\\\"b")]
        [TestCase("\\\"\":1", "\\\"")]
        [TestCase("\\\\\":1", "\\\\")]
        [TestCase("Ж\\\"Т\"", "Ж\\\"Т")]
        public void ReadToQuote_ReturnsNameUpToUnescapedQuote(string json, string expected)
        {
            Assert.That(ReadChars(json), Is.EqualTo(expected), "string");
            Assert.That(ReadUtf8(json), Is.EqualTo(expected), "utf8");
        }

        [Test]
        public void ReadToQuote_BackslashRunsAtEveryOffset()
        {
            for (int offset = 0; offset <= 40; offset++)
            for (int run = 0; run <= 6; run++)
            {
                string name = new string('n', offset) + new string('\\', run);
                string json = name + "\"tail\":1";
                // an odd run escapes the first quote, so the name continues to the quote after "tail"
                string expected = (run & 1) == 1 ? name + "\"tail" : name;
                Assert.That(ReadChars(json), Is.EqualTo(expected), "string: " + json);
                Assert.That(ReadUtf8(json), Is.EqualTo(expected), "utf8: " + json);
            }
        }

        [TestCase("abc")]
        [TestCase("abc\\\"")]
        [TestCase("\\\"")]
        public void ReadToQuote_NoUnescapedQuote_Throws(string json)
        {
            Assert.Throws<InvalidJsonException>(() => ReadChars(json), "string");
            Assert.Throws<InvalidJsonException>(() => ReadUtf8(json), "utf8");
        }
    }
}
