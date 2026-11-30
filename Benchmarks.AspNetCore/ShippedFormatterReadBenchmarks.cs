using System;
using JsonSrcGen;
using System.IO;
using System.IO.Pipelines;
using System.Text.Json;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.Logging.Abstractions;

namespace Benchmarks.AspNetCore
{
    /// <summary>
    /// Calls the REAL generated JsonSrcGenInputFormatter through InputFormatter.ReadAsync(InputFormatterContext).
    /// The body is a StreamPipeReader (4 KB segments, like Kestrel's memory pool blocks) exposed both as Request.BodyReader and, via AsStream, as Request.Body.
    /// The reader is created per invocation (all variants pay the same cost).
    /// </summary>
    [MemoryDiagnoser]
    [MediumRunJob]
    public class ShippedFormatterRead
    {
        [Params(PayloadSize.Small_1Item, PayloadSize.Large_1000Items)]
        public PayloadSize Payload { get; set; }

        [Params(true, false)]
        public bool ContentLength { get; set; }

        const int Segment = 4096;

        byte[] _body;
        DefaultHttpContext _http;
        TestRequestBodyFeature _feature;
        InputFormatterContext _ctx;
        JsonSrcGenInputFormatter _shipped;
        JsonSrcGenInputFormatter _shippedValidate;
        JsonSrcGenInputFormatter _shippedNoValidate;
        HandStreamInputFormatter _hand;
        SystemTextJsonInputFormatter _stjReflection;
        SystemTextJsonInputFormatter _stjSourceGen;

        [GlobalSetup]
        public async Task Setup()
        {
            _body = Bodies.RequestBytes(Payload);
            _http = new DefaultHttpContext();
            _feature = new TestRequestBodyFeature();
            _http.Features.Set<IRequestBodyPipeFeature>(_feature);
            _http.Request.ContentType = "application/json";
            if (ContentLength) _http.Request.ContentLength = _body.Length;
            _ctx = ContextFactory.Input(_http, Bodies.ModelType(Payload));

            _shipped = new JsonSrcGenInputFormatter();
            _shippedValidate = new JsonSrcGenInputFormatter(new JsonSrcGenFormatterOptions { ValidateJson = true });
            _shippedNoValidate = new JsonSrcGenInputFormatter(new JsonSrcGenFormatterOptions { ValidateJson = false });
            _hand = new HandStreamInputFormatter();
            _stjReflection = new SystemTextJsonInputFormatter(new JsonOptions(), NullLogger<SystemTextJsonInputFormatter>.Instance);
            var sg = new JsonOptions();
            sg.JsonSerializerOptions.TypeInfoResolver = MvcStjContext.Default;
            _stjSourceGen = new SystemTextJsonInputFormatter(sg, NullLogger<SystemTextJsonInputFormatter>.Instance);

            foreach (var (name, f) in new (string, IInputFormatter)[] { ("Shipped", _shipped), ("Shipped_ValidateJson", _shippedValidate), ("Shipped_NoValidateJson", _shippedNoValidate), ("HandStream", _hand), ("StjReflection", _stjReflection), ("StjSourceGen", _stjSourceGen) })
            {
                if (!f.CanRead(_ctx)) throw new InvalidOperationException(name + " cannot read " + Bodies.ModelType(Payload));
                Bodies.AssertSame(Payload, await Run(f), name);
            }
            Console.WriteLine($"[{Payload}, ContentLength={ContentLength}] body bytes: {_body.Length}; all six formatters validated");
        }

        async Task<object> Run(IInputFormatter formatter)
        {
            var reader = PipeReader.Create(new MemoryStream(_body), new StreamPipeReaderOptions(bufferSize: Segment, minimumReadSize: Segment / 4, leaveOpen: false));
            _feature.Reader = reader;
            _http.Request.Body = reader.AsStream(leaveOpen: true);
            var result = await formatter.ReadAsync(_ctx);
            await reader.CompleteAsync();
            if (result.HasError) throw new InvalidOperationException("formatter reported an error");
            return result.Model;
        }

        [Benchmark(Baseline = true)]
        public Task<object> Shipped_JsonSrcGenInputFormatter() => Run(_shipped);

        /// <summary>ValidateJson cost: the same shipped formatter with the option explicitly on / off (the unsuffixed Shipped benchmark uses the default options).</summary>
        [Benchmark]
        public Task<object> Shipped_ValidateJson_True() => Run(_shippedValidate);

        [Benchmark]
        public Task<object> Shipped_ValidateJson_False() => Run(_shippedNoValidate);

        [Benchmark]
        public Task<object> Hand_StreamToContentLengthPooledBuffer() => Run(_hand);

        [Benchmark]
        public Task<object> STJ_InputFormatter_Reflection() => Run(_stjReflection);

        [Benchmark]
        public Task<object> STJ_InputFormatter_SourceGen() => Run(_stjSourceGen);
    }
}
