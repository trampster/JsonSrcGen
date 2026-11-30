using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JsonSrcGen;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;

namespace AspNetCoreTests
{
    public class MvcInputLoggingTests
    {
        sealed class Entry
        {
            public LogLevel Level;
            public string Category = "";
            public string Message = "";
            public Exception? Exception;
        }

        sealed class CapturingProvider : ILoggerProvider
        {
            public readonly ConcurrentQueue<Entry> Entries = new ConcurrentQueue<Entry>();
            public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName);
            public void Dispose() { }

            sealed class Logger : ILogger
            {
                readonly CapturingProvider _provider;
                readonly string _category;
                public Logger(CapturingProvider provider, string category) { _provider = provider; _category = category; }
                public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
                public bool IsEnabled(LogLevel logLevel) => true;
                public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
                    _provider.Entries.Enqueue(new Entry { Level = logLevel, Category = _category, Message = formatter(state, exception), Exception = exception });
            }
        }

        static Task<(InputFormatterResult Result, Entry Entry)> Read(Type type, string json, bool validateJson = false) =>
            Read(type, Encoding.UTF8.GetBytes(json), validateJson);

        static async Task<(InputFormatterResult Result, Entry Entry)> Read(Type type, byte[] body, bool validateJson = false)
        {
            var provider = new CapturingProvider();
            using var services = new ServiceCollection()
                .AddLogging(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(provider))
                .BuildServiceProvider();
            var http = new DefaultHttpContext { RequestServices = services };
            using var stream = new MemoryStream(body);
            http.Request.Body = stream;
            http.Request.ContentLength = body.Length;
            var metadata = new EmptyModelMetadataProvider().GetMetadataForType(type);
            var context = new InputFormatterContext(http, "m", new ModelStateDictionary(), metadata, (s, e) => new StreamReader(s, e));
            var result = await new JsonSrcGenInputFormatter(new JsonSrcGenFormatterOptions { ValidateJson = validateJson })
                .ReadRequestBodyAsync(context, Encoding.UTF8);
            var entries = provider.Entries.Where(e => e.Category == typeof(JsonSrcGenInputFormatter).FullName).ToList();
            Assert.That(entries, Has.Count.EqualTo(1));
            return (result, entries[0]);
        }

        [Test]
        public async Task ModelSetterException_IsLoggedAtWarning_WithTypeNamesOnly()
        {
            var (result, entry) = await Read(typeof(ThrowingItem), "{\"Value\":1}");
            Assert.That(result.HasError, Is.True);
            Assert.That(entry.Level, Is.EqualTo(LogLevel.Warning));
            Assert.That(entry.Message, Does.Contain("System.InvalidOperationException"));
            Assert.That(entry.Message, Does.Contain(typeof(ThrowingItem).FullName));
            Assert.That(entry.Message, Does.Not.Contain("Application setter failed."));
            Assert.That(entry.Exception, Is.Null, "the exception (and its message) must not be passed to the logger");
        }

        [TestCase(typeof(Item), "{\"Id\":1,\"full_name\":\"SECRET-REQUEST-CONTENT", false)]
        [TestCase(typeof(Item), "{\"Id\":1,\"full_name\":\"SECRET-REQUEST-CONTENT\"} trailing", false)]
        [TestCase(typeof(Item), "{\"Id\":1,\"full_name\":\"SECRET-REQUEST-CONTENT\",}", true)]
        [TestCase(typeof(int), "\"SECRET-REQUEST-CONTENT\"", false)]
        [TestCase(typeof(System.Collections.Generic.List<Item>), "{\"SECRET-REQUEST-CONTENT\":1}", false)]
        public async Task ParseError_IsLoggedAtDebug_WithoutRequestContent(Type type, string json, bool validateJson)
        {
            var (result, entry) = await Read(type, json, validateJson);
            Assert.That(result.HasError, Is.True);
            Assert.That(entry.Level, Is.EqualTo(LogLevel.Debug));
            Assert.That(entry.Message, Does.Contain(type.FullName));
            Assert.That(entry.Message, Does.Not.Contain("SECRET"));
            Assert.That(entry.Exception, Is.Null);
        }

        // Utf8JsonReader.GetString throws InvalidOperationException for invalid UTF-8 in the char root's pre-check;
        // that must count as a parse error (Debug, generic 400), not as an application failure (Warning).
        [TestCase(new byte[] { 0x22, 0xFF, 0x22 })]
        [TestCase(new byte[] { 0x22, 0xC3, 0x22 })]
        [TestCase(new byte[] { 0x22, 0xED, 0xA0, 0x80, 0x22 })]
        public async Task InvalidUtf8_ToCharRoot_IsLoggedAtDebug(byte[] body)
        {
            var (result, entry) = await Read(typeof(char), body);
            Assert.That(result.HasError, Is.True);
            Assert.That(entry.Level, Is.EqualTo(LogLevel.Debug));
            Assert.That(entry.Message, Does.Contain("System.FormatException"));
            Assert.That(entry.Message, Does.Contain(typeof(char).FullName));
        }

        [Test]
        public void IsParseError_ClassifiesExceptionTypes()
        {
            Assert.That(JsonSrcGenInputFormatter.IsParseError(new InvalidJsonException("x")), Is.True);
            Assert.That(JsonSrcGenInputFormatter.IsParseError(new FormatException()), Is.True);
            Assert.That(JsonSrcGenInputFormatter.IsParseError(new IndexOutOfRangeException()), Is.True);
            Assert.That(JsonSrcGenInputFormatter.IsParseError(new ArgumentOutOfRangeException()), Is.True);
            Assert.That(JsonSrcGenInputFormatter.IsParseError(new OverflowException()), Is.True);
            Assert.That(JsonSrcGenInputFormatter.IsParseError(new System.Text.Json.JsonException()), Is.True);
            Assert.That(JsonSrcGenInputFormatter.IsParseError(new InvalidOperationException()), Is.False);
            Assert.That(JsonSrcGenInputFormatter.IsParseError(new NullReferenceException()), Is.False);
            Assert.That(JsonSrcGenInputFormatter.IsParseError(new ArgumentException()), Is.False);
        }
    }
}
