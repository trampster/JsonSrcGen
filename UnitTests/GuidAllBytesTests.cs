using System;
using System.Collections.Generic;
using System.Text;
using JsonSrcGen;
using NUnit.Framework;

namespace UnitTests
{
    // Guid k has byte (k + i) mod 256 at position i, so across k = 0..255 every byte value occurs in every position.
    // Regression test for the upper-nibble lookup row 0x1_ that wrote 0x12/0x14/0x16/0x18 as 02/04/06/08.
    public class GuidAllBytesTests
    {
        JsonConverter _convert;

        [SetUp]
        public void Setup() => _convert = new JsonConverter();

        static IEnumerable<Guid> AllByteGuids()
        {
            for (int k = 0; k < 256; k++)
            {
                var bytes = new byte[16];
                for (int i = 0; i < 16; i++) bytes[i] = (byte)(k + i);
                yield return new Guid(bytes);
            }
        }

        [Test]
        public void AllByteGuids_CoverEveryByteValueInEveryPosition()
        {
            var seen = new bool[16, 256];
            foreach (var guid in AllByteGuids())
            {
                var bytes = guid.ToByteArray();
                for (int i = 0; i < 16; i++) seen[i, bytes[i]] = true;
            }
            foreach (var value in seen) Assert.That(value, Is.True);
        }

        [Test]
        public void Property_ToJsonUtf8_MatchesGuidToStringD_AndRoundTrips()
        {
            foreach (var guid in AllByteGuids())
            {
                string expected = "{\"GuidProperty\":\"" + guid.ToString("D") + "\"}";
                var json = Encoding.UTF8.GetString(_convert.ToJsonUtf8(new JsonGuidClass { GuidProperty = guid }));
                Assert.That(json, Is.EqualTo(expected), guid.ToString("D"));

                var fromUtf8 = new JsonGuidClass();
                _convert.FromJson(fromUtf8, Encoding.UTF8.GetBytes(json));
                Assert.That(fromUtf8.GuidProperty, Is.EqualTo(guid));

                var fromString = new JsonGuidClass();
                _convert.FromJson(fromString, json);
                Assert.That(fromString.GuidProperty, Is.EqualTo(guid));
            }
        }

        [Test]
        public void Property_ToJson_MatchesGuidToStringD()
        {
            foreach (var guid in AllByteGuids())
            {
                string expected = "{\"GuidProperty\":\"" + guid.ToString("D") + "\"}";
                Assert.That(_convert.ToJson(new JsonGuidClass { GuidProperty = guid }).ToString(), Is.EqualTo(expected));
            }
        }

        [Test]
        public void NullableProperty_ToJsonUtf8_MatchesGuidToStringD_AndRoundTrips()
        {
            foreach (var guid in AllByteGuids())
            {
                string expected = "{\"GuidProperty\":\"" + guid.ToString("D") + "\",\"Null\":null}";
                var json = Encoding.UTF8.GetString(_convert.ToJsonUtf8(new JsonNullableGuidClass { GuidProperty = guid }));
                Assert.That(json, Is.EqualTo(expected));

                var value = new JsonNullableGuidClass();
                _convert.FromJson(value, Encoding.UTF8.GetBytes(json));
                Assert.That(value.GuidProperty, Is.EqualTo(guid));
            }
        }

        [Test]
        public void List_ToJsonUtf8_MatchesGuidToStringD_AndRoundTrips()
        {
            var guids = new List<Guid>(AllByteGuids());
            var expected = new StringBuilder("[");
            for (int i = 0; i < guids.Count; i++)
            {
                if (i > 0) expected.Append(',');
                expected.Append('"').Append(guids[i].ToString("D")).Append('"');
            }
            expected.Append(']');

            var json = Encoding.UTF8.GetString(_convert.ToJsonUtf8(guids));
            Assert.That(json, Is.EqualTo(expected.ToString()));
            Assert.That(_convert.FromJson((List<Guid>)null, Encoding.UTF8.GetBytes(json)), Is.EqualTo(guids));
        }

        [TestCase("12141618-1a1c-1e10-1214-161812345678")]
        [TestCase("12121212-1212-1212-1212-121212121212")]
        [TestCase("18161412-1018-1614-1210-181614121018")]
        public void KnownBadRowBytes_SerializeCorrectly(string text)
        {
            var guid = Guid.Parse(text);
            var json = Encoding.UTF8.GetString(_convert.ToJsonUtf8(new JsonGuidClass { GuidProperty = guid }));
            Assert.That(json, Is.EqualTo("{\"GuidProperty\":\"" + text + "\"}"));
        }
    }
}
