using System;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using JsonSrcGen;
using NUnit.Framework;

namespace UnitTests
{
    public class Utf8LongStringTests
    {
        static void RoundTrip(string value)
        {
            var convert = new JsonConverter();
            var source = new JsonClass { EscapingNeeded = value, FirstName = "a", LastName = "b" };
            var bytes = convert.ToJsonUtf8(source).ToArray();
            var result = new JsonClass();
            convert.FromJson(result, bytes);
            Assert.That(result.EscapingNeeded, Is.EqualTo(value));
            Assert.That(Encoding.UTF8.GetString(bytes), Does.Contain(value));
        }

        [Test]
        public void LongStringRoundTrips([Values('\u0436', '\u4e2d')] char c,
            [Values(60, 1000, 5000)] int count,
            [Values(false, true)] bool freshThread)
        {
            var value = new string(c, count);
            if (!freshThread)
            {
                RoundTrip(value);
                return;
            }

            Exception error = null;
            var thread = new Thread(() =>
            {
                try { RoundTrip(value); } catch (Exception e) { error = e; }
            });
            thread.Start();
            thread.Join();
            if (error != null) ExceptionDispatchInfo.Capture(error).Throw();
        }
    }
}
