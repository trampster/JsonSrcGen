using System.Buffers;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipelines;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;

namespace Benchmarks.AspNetCore
{
    [MemoryDiagnoser]
    public class ResponseWrite
    {
        [Params(PayloadSize.Small_1Item, PayloadSize.Large_1000Items)]
        public PayloadSize Payload;

        readonly JsonSrcGen.JsonConverter _converter = new JsonSrcGen.JsonConverter();
        object _value;
        Item _item;
        List<Item> _list;
        bool _large;
        MemoryStream _ms;
        PipeWriter _writer;
        static readonly JsonSerializerOptions StjOptions = new JsonSerializerOptions();

        [GlobalSetup]
        public void Setup()
        {
            _large = Payload == PayloadSize.Large_1000Items;
            _item = Payloads.MakeItem(7);
            _list = Payloads.MakeList(1000);
            _value = _large ? _list : _item;
            _ms = new MemoryStream(capacity: 1 << 20);
            _writer = PipeWriter.Create(_ms, new StreamPipeWriterOptions(leaveOpen: true));
        }

        ReadOnlySpan<byte> ToUtf8() => _large ? _converter.ToJsonUtf8(_list) : _converter.ToJsonUtf8(_item);
        ReadOnlySpan<char> ToChars() => _large ? _converter.ToJson(_list) : _converter.ToJson(_item);

        // Planned. The span is consumed synchronously before the await.
        [Benchmark(Baseline = true)]
        public ValueTask<FlushResult> ToJsonUtf8_PipeWriterWrite_Flush()
        {
            _ms.SetLength(0);
            _writer.Write(ToUtf8());
            return _writer.FlushAsync();
        }

        [Benchmark]
        public async Task ToJsonUtf8_ToArray_StreamWriteAsync()
        {
            _ms.SetLength(0);
            byte[] bytes = ToUtf8().ToArray();
            await _ms.WriteAsync(bytes);
        }

        [Benchmark]
        public async Task ToJson_String_StreamWriter()
        {
            _ms.SetLength(0);
            string s = ToChars().ToString();
            using var sw = new StreamWriter(_ms, new UTF8Encoding(false), 1024, leaveOpen: true);
            await sw.WriteAsync(s);
            await sw.FlushAsync();
        }

        [Benchmark]
        public async Task STJ_Reflection_SerializeAsync()
        {
            _ms.SetLength(0);
            if (_large) await JsonSerializer.SerializeAsync(_ms, _list, StjOptions);
            else await JsonSerializer.SerializeAsync(_ms, _item, StjOptions);
        }

        [Benchmark]
        public async Task STJ_SourceGen_SerializeAsync()
        {
            _ms.SetLength(0);
            if (_large) await JsonSerializer.SerializeAsync(_ms, _list, StjContext.Default.ListItem);
            else await JsonSerializer.SerializeAsync(_ms, _item, StjContext.Default.Item);
        }
    }
}
