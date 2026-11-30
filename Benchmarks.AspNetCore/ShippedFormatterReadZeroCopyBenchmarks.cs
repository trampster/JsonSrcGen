using System;
using JsonSrcGen;
using System.Buffers;
using System.Diagnostics.Tracing;
using System.IO.Pipelines;
using System.Threading;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace Benchmarks.AspNetCore
{
    /// <summary>
    /// PipeReader over a byte[] that needs no pipe. ZeroCopy: every read returns the unread rest with IsCompleted=true (a pipe whose writer already completed).
    /// Split: data first with IsCompleted=false, then an empty completed read (what StreamPipeReader/Kestrel do, minus their cost).
    /// </summary>
    public sealed class FixedBodyReader : PipeReader
    {
        readonly byte[] _body;
        readonly bool _split;
        int _pos;
        ReadOnlySequence<byte> _last;
        public int ReadCalls;
        public bool AnyCompletedWithData;

        public FixedBodyReader(byte[] body, bool split) { _body = body; _split = split; }
        public void Reset() { _pos = 0; ReadCalls = 0; AnyCompletedWithData = false; }

        public override ValueTask<ReadResult> ReadAsync(CancellationToken cancellationToken = default)
        {
            ReadCalls++;
            _last = new ReadOnlySequence<byte>(_body, _pos, _body.Length - _pos);
            bool completed = _split ? _pos == _body.Length : true;
            if (completed && _last.Length > 0) AnyCompletedWithData = true;
            return new ValueTask<ReadResult>(new ReadResult(_last, false, completed));
        }

        public override bool TryRead(out ReadResult result) { result = default; return false; }
        public override void AdvanceTo(SequencePosition consumed) => _pos += (int)_last.Slice(0, consumed).Length;
        public override void AdvanceTo(SequencePosition consumed, SequencePosition examined) => AdvanceTo(consumed);
        public override void CancelPendingRead() { }
        public override void Complete(Exception exception = null) { }
    }

    /// <summary>Counts ArrayPool&lt;T&gt;.Shared rents made on one thread (ArrayPoolEventSource BufferRented). Used only by setup verification.</summary>
    public sealed class RentCounter : EventListener
    {
        public volatile int ThreadId;
        int _count;
        public int Count => Volatile.Read(ref _count);
        protected override void OnEventSourceCreated(EventSource source)
        {
            if (source.Name == "System.Buffers.ArrayPoolEventSource") EnableEvents(source, EventLevel.Verbose, EventKeywords.All);
        }
        protected override void OnEventWritten(EventWrittenEventArgs e)
        {
            if (e.EventName == "BufferRented" && Environment.CurrentManagedThreadId == ThreadId) Interlocked.Increment(ref _count);
        }
    }

    /// <summary>
    /// Review N3: the shipped input formatter's zero-copy branch (single segment AND IsCompleted on the first read) was never reached because
    /// StreamPipeReader never reports IsCompleted together with data. Here the body comes from readers that do: a Pipe whose writer completed before the read,
    /// and a FixedBodyReader. Setup proves which path ran: one ReadAsync call, IsCompleted with data, and zero ArrayPool rents made by the formatter
    /// (counted through ArrayPoolEventSource), versus the copy path, which rents at least once.
    /// </summary>
    [MemoryDiagnoser]
    [MediumRunJob]
    public class ShippedFormatterReadCompleted
    {
        [Params(PayloadSize.Small_1Item, PayloadSize.Large_1000Items)]
        public PayloadSize Payload { get; set; }


        byte[] _body;
        TestRequestBodyFeature _feature;
        InputFormatterContext _ctx;
        JsonSrcGenInputFormatter _shipped;
        FixedBodyReader _fixedZero, _fixedSplit;

        [GlobalSetup]
        public void Setup()
        {
            _body = Bodies.RequestBytes(Payload);
            var http = new DefaultHttpContext();
            _feature = new TestRequestBodyFeature();
            http.Features.Set<IRequestBodyPipeFeature>(_feature);
            http.Request.ContentType = "application/json";
            http.Request.ContentLength = _body.Length;
            _ctx = ContextFactory.Input(http, Bodies.ModelType(Payload));
            _shipped = new JsonSrcGenInputFormatter();
            _fixedZero = new FixedBodyReader(_body, split: false);
            _fixedSplit = new FixedBodyReader(_body, split: true);

            // ReadAsync must finish synchronously for this in-memory fixture, so the
            // per-thread event count covers the entire formatter invocation.
            using var rents = new RentCounter();
            Check(_fixedZero, true);
            Check(_fixedSplit, false);

            void Check(FixedBodyReader reader, bool zeroCopy)
            {
                reader.Reset();
                _feature.Reader = reader;
                rents.ThreadId = Environment.CurrentManagedThreadId;
                int before = rents.Count;
                var pending = _shipped.ReadAsync(_ctx);
                int rented = rents.Count - before;
                rents.ThreadId = 0;
                if (!pending.IsCompletedSuccessfully)
                    throw new InvalidOperationException("Expected a synchronous read from the in-memory fixture.");
                var result = pending.Result;
                if (result.HasError) throw new InvalidOperationException("Formatter reported an error.");
                Bodies.AssertSame(Payload, result.Model, zeroCopy ? "completed" : "split");
                if ((rented == 0) != zeroCopy || reader.AnyCompletedWithData != zeroCopy ||
                    reader.ReadCalls != (zeroCopy ? 1 : 2))
                    throw new InvalidOperationException("Unexpected reader completion pattern or pool rent count.");
                Console.WriteLine($"[{Payload}, {_body.Length} B] {(zeroCopy ? "completed" : "split")}: reads={reader.ReadCalls}, completed with data={reader.AnyCompletedWithData}, pool rents={rented}");
            }
        }

        Task<InputFormatterResult> Read(FixedBodyReader reader)
        {
            reader.Reset();
            _feature.Reader = reader;
            return _shipped.ReadAsync(_ctx);
        }

        [Benchmark(Baseline = true)]
        public Task<InputFormatterResult> Shipped_FixedReader_CopyPath() => Read(_fixedSplit);

        [Benchmark]
        public Task<InputFormatterResult> Shipped_FixedReader_ZeroCopy() => Read(_fixedZero);
    }
}
