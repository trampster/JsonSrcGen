using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipelines;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Primitives;

namespace Benchmarks.AspNetCore
{
    public enum PayloadSize { Small_1Item, Large_1000Items }

    public static class Bodies
    {
        public static bool IsLarge(PayloadSize p) => p == PayloadSize.Large_1000Items;
        public static byte[] RequestBytes(PayloadSize p) => IsLarge(p)
            ? JsonSerializer.SerializeToUtf8Bytes(Payloads.MakeList(1000))
            : JsonSerializer.SerializeToUtf8Bytes(Payloads.MakeItem(7));
        public static Type ModelType(PayloadSize p) => IsLarge(p) ? typeof(List<Item>) : typeof(Item);
        public static object Value(PayloadSize p) => IsLarge(p) ? Payloads.MakeList(1000) : Payloads.MakeItem(7);

        public static bool Same(Item a, Item b) =>
            a.Id == b.Id && a.Name == b.Name && a.Price == b.Price && a.Active == b.Active && a.Created == b.Created;

        public static void AssertSame(PayloadSize p, object actual, string who)
        {
            bool ok;
            if (IsLarge(p))
            {
                var e = Payloads.MakeList(1000);
                var a = actual as List<Item>;
                ok = a != null && a.Count == e.Count;
                for (int i = 0; ok && i < e.Count; i++) ok = Same(e[i], a[i]);
            }
            else ok = actual is Item item && Same(Payloads.MakeItem(7), item);
            if (!ok) throw new InvalidOperationException(who + " returned a value that differs from the expected payload.");
        }

        // Output from every serializer must parse (case-insensitively) back into the original value and keep the renamed property.
        public static void AssertOutput(PayloadSize p, byte[] json, string who)
        {
            var text = Encoding.UTF8.GetString(json);
            if (!text.Contains("\"item_name\"")) throw new InvalidOperationException(who + " output lacks the renamed property item_name.");
            object v = IsLarge(p)
                ? JsonSerializer.Deserialize<List<Item>>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))
                : JsonSerializer.Deserialize<Item>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            AssertSame(p, v, who);
        }
    }

    // Request body feature whose Reader and Stream are the same pipe, like Kestrel's body (Stream = adapter over the reader).
    public sealed class TestRequestBodyFeature : IRequestBodyPipeFeature
    {
        public PipeReader Reader { get; set; }
    }

    public sealed class TestResponseBodyFeature : IHttpResponseBodyFeature
    {
        public Stream Stream { get; set; }
        public PipeWriter Writer { get; set; }
        public void DisableBuffering() { }
        public Task StartAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task SendFileAsync(string path, long offset, long? count, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task CompleteAsync() => Task.CompletedTask;
    }

    // A response whose BodyWriter is a real Pipe drained by a reader task (what the server transport does).
    public sealed class PipeResponse : IAsyncDisposable
    {
        readonly Pipe _pipe = new Pipe(new PipeOptions(pauseWriterThreshold: 64 * 1024, resumeWriterThreshold: 32 * 1024, useSynchronizationContext: false));
        readonly Task _drain;
        readonly MemoryStream _capture;
        public long Drained;
        public DefaultHttpContext Http { get; } = new DefaultHttpContext();

        public PipeResponse(MemoryStream capture = null)
        {
            _capture = capture;
            var feature = new TestResponseBodyFeature { Writer = _pipe.Writer, Stream = _pipe.Writer.AsStream(leaveOpen: true) };
            Http.Features.Set<IHttpResponseBodyFeature>(feature);
            _drain = Task.Run(Drain);
        }

        async Task Drain()
        {
            var reader = _pipe.Reader;
            while (true)
            {
                var r = await reader.ReadAsync();
                var buffer = r.Buffer;
                Drained += buffer.Length;
                if (_capture != null) foreach (var seg in buffer) _capture.Write(seg.Span);
                reader.AdvanceTo(buffer.End);
                if (r.IsCompleted) break;
            }
            await reader.CompleteAsync();
        }

        public async Task CompleteAsync()
        {
            await _pipe.Writer.CompleteAsync();
            await _drain;
        }

        public async ValueTask DisposeAsync() { await CompleteAsync(); }
    }

    public static class ContextFactory
    {
        public static InputFormatterContext Input(HttpContext http, Type type) =>
            new InputFormatterContext(http, "model", new ModelStateDictionary(),
                new EmptyModelMetadataProvider().GetMetadataForType(type), (s, e) => new StreamReader(s, e), treatEmptyInputAsDefaultValue: false);

        public static OutputFormatterWriteContext Output(HttpContext http, Type type, object value) =>
            new OutputFormatterWriteContext(http, (s, e) => new StreamWriter(s, e), type, value)
            {
                ContentType = new StringSegment("application/json"),
            };
    }

    // ---- Hand-written candidate formatters (same dispatch/registration as the shipped ones) ----

    static class Shared
    {
        internal static readonly JsonSrcGen.JsonConverter Converter = new JsonSrcGen.JsonConverter();
        internal static bool Supports(Type t) => t == typeof(Item) || t == typeof(List<Item>);
    }

    /// <summary>Candidate: reads Request.Body (a Stream) into ONE pooled buffer sized from Content-Length (growing when chunked), then parses.</summary>
    public sealed class HandStreamInputFormatter : TextInputFormatter
    {
        public static long Calls;
        public HandStreamInputFormatter()
        {
            FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings);
        }
        protected override bool CanReadType(Type type) => Shared.Supports(type);

        public override async Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context, Encoding encoding)
        {
            Interlocked.Increment(ref Calls);
            var request = context.HttpContext.Request;
            var body = request.Body;
            var ct = context.HttpContext.RequestAborted;
            long? declared = request.ContentLength;
            byte[] rented;
            int total = 0;
            if (declared.HasValue && declared.Value > 0 && declared.Value <= int.MaxValue)
            {
                int cl = (int)declared.Value;
                rented = ArrayPool<byte>.Shared.Rent(cl);
                try
                {
                    while (total < cl)
                    {
                        int n = await body.ReadAsync(rented.AsMemory(total, cl - total), ct);
                        if (n == 0) break;
                        total += n;
                    }
                    return Parse(context, rented.AsSpan(0, total), encoding);
                }
                finally { ArrayPool<byte>.Shared.Return(rented); }
            }
            rented = ArrayPool<byte>.Shared.Rent(16 * 1024);
            try
            {
                while (true)
                {
                    if (total == rented.Length)
                    {
                        var next = ArrayPool<byte>.Shared.Rent(rented.Length * 2);
                        rented.AsSpan(0, total).CopyTo(next);
                        ArrayPool<byte>.Shared.Return(rented);
                        rented = next;
                    }
                    int n = await body.ReadAsync(rented.AsMemory(total), ct);
                    if (n == 0) break;
                    total += n;
                }
                return Parse(context, rented.AsSpan(0, total), encoding);
            }
            finally { ArrayPool<byte>.Shared.Return(rented); }
        }

        static InputFormatterResult Parse(InputFormatterContext context, ReadOnlySpan<byte> bytes, Encoding encoding)
        {
            if (bytes.IsEmpty) return InputFormatterResult.NoValue();
            if (encoding.CodePage != Encoding.UTF8.CodePage) bytes = Encoding.UTF8.GetBytes(encoding.GetString(bytes));
            try
            {
                if (context.ModelType == typeof(Item))
                {
                    var item = new Item();
                    Shared.Converter.FromJson(item, bytes);
                    return InputFormatterResult.Success(item);
                }
                var list = new List<Item>();
                Shared.Converter.FromJson(list, bytes);
                return InputFormatterResult.Success(list);
            }
            catch (Exception e)
            {
                context.ModelState.TryAddModelError(context.ModelName, "Invalid JSON: " + e.Message);
                return InputFormatterResult.Failure();
            }
        }
    }

    /// <summary>Candidate: ToJsonUtf8().ToArray() then Response.Body.WriteAsync (sets Content-Length).</summary>
    public sealed class HandToArrayOutputFormatter : TextOutputFormatter
    {
        public static long Calls;
        readonly bool _setContentLength;
        public HandToArrayOutputFormatter(bool setContentLength = true)
        {
            _setContentLength = setContentLength;
            FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings);
        }
        protected override bool CanWriteType(Type type) => type != null && Shared.Supports(type);

        public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
        {
            Interlocked.Increment(ref Calls);
            var response = context.HttpContext.Response;
            byte[] bytes;
            if (context.Object is Item item) bytes = Shared.Converter.ToJsonUtf8(item).ToArray();
            else bytes = Shared.Converter.ToJsonUtf8((List<Item>)context.Object).ToArray();
            if (selectedEncoding.CodePage != Encoding.UTF8.CodePage) bytes = selectedEncoding.GetBytes(Encoding.UTF8.GetString(bytes));
            if (_setContentLength && !response.HasStarted && response.ContentLength == null) response.ContentLength = bytes.Length;
            await response.Body.WriteAsync(bytes, context.HttpContext.RequestAborted);
        }
    }

    /// <summary>Candidate: same as the shipped writer (ToJsonUtf8 span -> BodyWriter.Write -> Flush) with Content-Length optional.</summary>
    public sealed class HandPipeOutputFormatter : TextOutputFormatter
    {
        readonly bool _setContentLength;
        public HandPipeOutputFormatter(bool setContentLength)
        {
            _setContentLength = setContentLength;
            FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings);
        }
        protected override bool CanWriteType(Type type) => type != null && Shared.Supports(type);

        public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
        {
            var response = context.HttpContext.Response;
            ReadOnlySpan<byte> json = context.Object is Item item ? Shared.Converter.ToJsonUtf8(item) : Shared.Converter.ToJsonUtf8((List<Item>)context.Object);
            if (_setContentLength && !response.HasStarted && response.ContentLength == null) response.ContentLength = json.Length;
            response.BodyWriter.Write(json);
            await response.BodyWriter.FlushAsync(context.HttpContext.RequestAborted);
        }
    }
}
