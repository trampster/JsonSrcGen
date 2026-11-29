using System;
using System.Buffers;
using System.IO;
using System.IO.Pipelines;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using JsonSrcGen;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Formatters;
using NUnit.Framework;

namespace AspNetCoreTests
{
    public class FlushCancellationTests
    {
        sealed class FaultingWriter : PipeWriter
        {
            readonly ArrayBufferWriter<byte> _buffer = new();
            public bool Flushed { get; private set; }
            public override Memory<byte> GetMemory(int sizeHint = 0) => _buffer.GetMemory(sizeHint);
            public override Span<byte> GetSpan(int sizeHint = 0) => _buffer.GetSpan(sizeHint);
            public override void Advance(int bytes) => _buffer.Advance(bytes);
            public override void CancelPendingFlush() => throw new NotSupportedException();
            public override void Complete(Exception? exception = null) { }
            public override ValueTask<FlushResult> FlushAsync(CancellationToken cancellationToken = default)
            {
                Flushed = true;
                return ValueTask.FromException<FlushResult>(new OperationCanceledException(cancellationToken));
            }
        }

        sealed class ResponseBody(PipeWriter writer) : StreamResponseBodyFeature(Stream.Null), IHttpResponseBodyFeature
        {
            PipeWriter IHttpResponseBodyFeature.Writer => writer;
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task CanceledFlush_IsSwallowedOnlyForAbortedRequest(bool aborted)
        {
            var http = new DefaultHttpContext { RequestAborted = new CancellationToken(aborted) };
            var writer = new FaultingWriter();
            http.Features.Set<IHttpResponseBodyFeature>(new ResponseBody(writer));
            var context = new OutputFormatterWriteContext(http, (s, e) => new StreamWriter(s, e), typeof(Item), new Item());
            Task Write() => new JsonSrcGenOutputFormatter().WriteResponseBodyAsync(context, Encoding.UTF8);
            if (aborted) await Write();
            else Assert.ThrowsAsync<OperationCanceledException>(() => Write());
            Assert.That(writer.Flushed, Is.True);
        }
    }
}
