using NUnit.Framework;
using JsonSrcGen;
using System.Text;

namespace UnitTests
{
    // Pins CURRENT behaviour that is a known, documented limitation (docs/skipproperty-fix.md, "Still open"). These tests
    // assert the wrong result on purpose so that a future fix makes them fail and forces the pin to be flipped.
    public class KnownLimitationTests : KnownLimitationTestsBase
    {
        protected override void FromJson(PropertyNameEscapeUser value, string json)
        {
            _convert.FromJson(value, json);
        }
    }

    public class Utf8KnownLimitationTests : KnownLimitationTestsBase
    {
        protected override void FromJson(PropertyNameEscapeUser value, string json)
        {
            _convert.FromJson(value, Encoding.UTF8.GetBytes(json));
        }
    }

    public abstract class KnownLimitationTestsBase
    {
        protected JsonSrcGen.JsonConverter _convert;

        [SetUp]
        public void Setup()
        {
            _convert = new JsonConverter();
        }

        protected abstract void FromJson(PropertyNameEscapeUser value, string json);

        // Valid JSON. Name is a known string property given a number or a boolean. The known string reader consumes the next
        // quoted token (the "x" of the following property) as the value, and the tolerant object loop then reads "Role" as a
        // property name. System.Text.Json would reject the body (or see unknown x and y). Same on master.
        // Suggested fix: Read(out string) must throw unless the token starts with '"' or is null. When that is done, this
        // test must be changed to assert that InvalidJsonException is thrown and Role stays null.
        [TestCase("{\"Name\":1,\"x\":\"Role\",\"y\":\"admin\"}")]
        [TestCase("{\"Name\":true,\"x\":\"Role\",\"y\":\"admin\"}")]
        public void KnownStringPropertyGivenNonString_CanSmuggleKnownProperty_KnownLimitation(string json)
        {
            var user = new PropertyNameEscapeUser();
            FromJson(user, json);

            Assert.That(user.Name, Is.EqualTo("x"));
            Assert.That(user.Role, Is.EqualTo("admin"));
        }
    }
}
