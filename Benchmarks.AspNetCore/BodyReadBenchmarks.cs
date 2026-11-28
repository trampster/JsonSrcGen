using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipelines;
using System.Text.Json;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;

namespace Benchmarks.AspNetCore
{
    public enum PayloadSize { Small_1Item, Large_1000Items }

    [MemoryDiagnoser]
    public class BodyRead
    {
        [Params(PayloadSize.Small_1Item, PayloadSize.Large_1000Items)]
        public PayloadSize Payload;

        readonly JsonSrcGen.JsonConverter _converter = new JsonSrcGen.JsonConverter();
        byte[] _body;
        bool _large;
        static readonly JsonSerializerOptions StjOptions = new JsonSerializerOptions();
        const int KestrelLikeSegment = 4096;

        [GlobalSetup]
        public void Setup()
        {
            _large = Payload == PayloadSize.Large_1000Items;
            _body = _large
                ? System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(Payloads.MakeList(1000)))
                : System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(Payloads.MakeItem(7)));
            Console.WriteLine($"[{Payload}] body bytes: {_body.Length}");
        }

        object Parse(ReadOnlySpan<byte> json)
        {
            if (_large)
            {
                var list = new List<Item>();
                _converter.FromJson(list, json);
                return list;
            }
            var item = new Item();
            _converter.FromJson(item, json);
            return item;
        }

        object ParseChars(ReadOnlySpan<char> json)
        {
            if (_large)
            {
                var list = new List<Item>();
                _converter.FromJson(list, json);
                return list;
            }
            var item = new Item();
            _converter.FromJson(item, json);
            return item;
        }

        // Planned: buffer the PipeReader until complete; parse zero-copy if one segment, else pooled copy.
        // NOTE: the PipeReader is created per invocation here (Kestrel already owns one), so this is pessimistic for the pipe variants.
        [Benchmark(Baseline = true)]
        public async ValueTask<object> PipeReader_ZeroCopyOrPooled()
        {
            var reader = PipeReader.Create(new MemoryStream(_body), new StreamPipeReaderOptions(bufferSize: KestrelLikeSegment, minimumReadSize: 1024, leaveOpen: false));
            return await ReadPipe(reader);
        }

        [Benchmark]
        public async ValueTask<object> PipeReader_DefaultSegments()
        {
            var reader = PipeReader.Create(new MemoryStream(_body));
            return await ReadPipe(reader);
        }

        async ValueTask<object> ReadPipe(PipeReader reader)
        {
            ReadResult result;
            while (true)
            {
                result = await reader.ReadAsync();
                if (result.IsCompleted) break;
                reader.AdvanceTo(result.Buffer.Start, result.Buffer.End); // keep buffering
            }
            var buffer = result.Buffer;
            object value;
            if (buffer.IsSingleSegment)
            {
                value = Parse(buffer.FirstSpan);
            }
            else
            {
                int len = checked((int)buffer.Length);
                var rented = ArrayPool<byte>.Shared.Rent(len);
                try
                {
                    buffer.CopyTo(rented);
                    value = Parse(rented.AsSpan(0, len));
                }
                finally { ArrayPool<byte>.Shared.Return(rented); }
            }
            reader.AdvanceTo(buffer.End);
            await reader.CompleteAsync();
            return value;
        }

        // Content-Length sized pooled buffer filled from Request.Body.
        [Benchmark]
        public async ValueTask<object> ContentLength_PooledBuffer_BodyReadAsync()
        {
            Stream body = new MemoryStream(_body);
            long contentLength = _body.Length;
            var rented = ArrayPool<byte>.Shared.Rent((int)contentLength);
            try
            {
                int total = 0;
                while (total < contentLength)
                {
                    int n = await body.ReadAsync(rented.AsMemory(total, (int)contentLength - total));
                    if (n == 0) break;
                    total += n;
                }
                return Parse(rented.AsSpan(0, total));
            }
            finally { ArrayPool<byte>.Shared.Return(rented); }
        }

        // Naive: what TextInputFormatter gives you by default (a TextReader).
        [Benchmark]
        public async ValueTask<object> StreamReader_ToString_FromJsonChars()
        {
            using var reader = new StreamReader(new MemoryStream(_body), System.Text.Encoding.UTF8);
            string s = await reader.ReadToEndAsync();
            return ParseChars(s.AsSpan());
        }

        [Benchmark]
        public async ValueTask<object> STJ_Reflection_DeserializeAsync()
        {
            Stream s = new MemoryStream(_body);
            if (_large) return await JsonSerializer.DeserializeAsync<List<Item>>(s, StjOptions);
            return await JsonSerializer.DeserializeAsync<Item>(s, StjOptions);
        }

        [Benchmark]
        public async ValueTask<object> STJ_SourceGen_DeserializeAsync()
        {
            Stream s = new MemoryStream(_body);
            if (_large) return await JsonSerializer.DeserializeAsync(s, StjContext.Default.ListItem);
            return await JsonSerializer.DeserializeAsync(s, StjContext.Default.Item);
        }
    }
}
