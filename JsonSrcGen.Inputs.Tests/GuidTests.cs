using NUnit.Framework;
using System.Text;
using System;

namespace JsonSrcGen.Inputs.Tests
{
    public class GuidTests
    {
        JsonUtf8Builder _builder;

        [SetUp]
        public void Setup()
        {
            _builder = new JsonUtf8Builder();
        }


        [Test]
        public void AppendShort_CorrectResult()
        {
            // arrange
            _builder.Clear();
            var guid = Guid.Parse("01234567-89AB-CDEF-0123-456789ABCEF0");

            // act
            _builder.Append(guid);

            // assert
            var bytes = _builder.AsSpan();
            Assert.That(Encoding.UTF8.GetString(bytes), Is.EqualTo(guid.ToString()));
        }

        [Test]
        public void Append_EveryByteValueInEveryPosition_MatchesToStringD()
        {
            // Guid k has byte (k + i) mod 256 at position i, so every byte value appears in every position.
            for (int k = 0; k < 256; k++)
            {
                var raw = new byte[16];
                for (int i = 0; i < 16; i++) raw[i] = (byte)(k + i);
                var guid = new Guid(raw);

                _builder.Clear();
                _builder.Append(guid);

                Assert.That(Encoding.UTF8.GetString(_builder.AsSpan()), Is.EqualTo(guid.ToString("D")));
            }
        }
    }
}