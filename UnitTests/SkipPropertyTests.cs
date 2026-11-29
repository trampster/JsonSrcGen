using NUnit.Framework;
using JsonSrcGen;
using System.Text;
using System;

namespace UnitTests
{
    public class SkipPropertyTests : SkipPropertyTestsBase
    {
        protected override void FromJson(JsonExtraPropertyClass value, string json)
        {
            _convert.FromJson(value, json);
        }
    }

    public class Utf8SkipPropertyTests : SkipPropertyTestsBase
    {
        protected override void FromJson(JsonExtraPropertyClass value, string json)
        {
            _convert.FromJson(value, Encoding.UTF8.GetBytes(json));
        }
    }

    public abstract class SkipPropertyTestsBase
    {
        protected JsonSrcGen.JsonConverter _convert;

        [SetUp]
        public void Setup()
        {
            _convert = new JsonConverter();
        }

        protected abstract void FromJson(JsonExtraPropertyClass value, string json);

        [TestCase("{\"Unknown\":{\"a\":{\"b\":[1,2,{\"c\":[3,4]}]},\"d\":5},\"Aaa\":42}")]
        [TestCase("{\"Unknown\":[[1,2],[3,[4,5]],{\"x\":[6]}],\"Aaa\":42}")]
        [TestCase("{\"Unknown\":[1,2,3,4],\"Aaa\":42}")]
        [TestCase("{\"Unknown\":[\"a,b\",\"c\"],\"Aaa\":42}")]
        [TestCase("{\"Unknown\":\"say \\\"hi, there\\\" ok\",\"Aaa\":42}")]
        [TestCase("{\"Unknown\":\"back\\\\\",\"Aaa\":42}")]
        [TestCase("{\"Unknown\":\"a\\\\\\\"b,\",\"Aaa\":42}")]
        [TestCase("{\"Unknown\":\"{,}[,]\",\"Aaa\":42}")]
        [TestCase("{\"Unknown\":{\"k\":\"}\\\",\"},\"Aaa\":42}")]
        [TestCase("{\"Unknown\":\"\\\"Aaa\\\":1,\",\"Aaa\":42}")]
        public void FromJson_SkipsUnknownProperty_ReadsFollowingKnownProperty(string json)
        {
            var jsonClass = new JsonExtraPropertyClass();

            FromJson(jsonClass, json);

            Assert.That(jsonClass.Aaa, Is.EqualTo(42));
            Assert.That(jsonClass.Aaaa, Is.EqualTo(0));
            Assert.That(jsonClass.Aaaaa, Is.EqualTo(0));
        }

        [Test]
        public void FromJson_SkippedLastProperty_StopsAtClosingBrace()
        {
            var jsonClass = new JsonExtraPropertyClass();

            FromJson(jsonClass, "{\"Aaa\":7,\"Unknown\":[{\"a\":[1]},\"}\"]}");

            Assert.That(jsonClass.Aaa, Is.EqualTo(7));
        }

        [Test]
        public void FromJson_KnownPropertyNamesInsideSkippedValue_AreNotApplied()
        {
            var jsonClass = new JsonExtraPropertyClass();

            FromJson(jsonClass, "{\"Unknown\":{\"Aaa\":1,\"Aaaa\":2},\"Aaaaa\":3}");

            Assert.That(jsonClass.Aaa, Is.EqualTo(0));
            Assert.That(jsonClass.Aaaa, Is.EqualTo(0));
            Assert.That(jsonClass.Aaaaa, Is.EqualTo(3));
        }

        [Test]
        public void FromJson_ArrayContainingKnownKeyAsString_ThenUnknownProperty_IsolatesKnownProperties()
        {
            var jsonClass = new JsonExtraPropertyClass();

            FromJson(jsonClass, "{\"Unknown\":[\"Aaa\",\"\\\"Aaaa\\\":2\"],\"Other\":{\"Aaaaa\":9},\"Aaa\":42,\"Aaaaa\":176}");

            Assert.That(jsonClass.Aaa, Is.EqualTo(42));
            Assert.That(jsonClass.Aaaa, Is.EqualTo(0));
            Assert.That(jsonClass.Aaaaa, Is.EqualTo(176));
        }

        [Test]
        public void FromJson_ArrayOfMultipleObjectsWithKnownKeys_AreSkipped()
        {
            var jsonClass = new JsonExtraPropertyClass();

            FromJson(jsonClass, "{\"Unknown\":[{\"Aaa\":1,\"Aaaa\":2},{\"Aaaaa\":3,\"Aaa\":4},{\"Aaaa\":[5,6]}],\"Aaaa\":12}");

            Assert.That(jsonClass.Aaa, Is.EqualTo(0));
            Assert.That(jsonClass.Aaaa, Is.EqualTo(12));
            Assert.That(jsonClass.Aaaaa, Is.EqualTo(0));
        }

        [Test]
        public void FromJson_UnterminatedSkippedProperty_Throws()
        {
            var jsonClass = new JsonExtraPropertyClass();

            Assert.Throws<InvalidJsonException>(() => FromJson(jsonClass, "{\"Unknown\":[1,2"));
        }
    }
}
