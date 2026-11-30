using System;
using JsonSrcGen;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace Benchmarks.AspNetCore
{
    /// <summary>
    /// Calls the REAL generated JsonSrcGenOutputFormatter through OutputFormatter.WriteAsync(OutputFormatterWriteContext).
    /// Response.BodyWriter is a real Pipe drained by a reader task; Response.Body is a stream adapter over the same writer.
    /// </summary>
    [MemoryDiagnoser]
    [MediumRunJob]
    public class ShippedFormatterWrite
    {
        [Params(PayloadSize.Small_1Item, PayloadSize.Large_1000Items)]
        public PayloadSize Payload { get; set; }

        PipeResponse _response;
        OutputFormatterWriteContext _ctx;
        JsonSrcGenOutputFormatter _shipped;
        HandToArrayOutputFormatter _hand;
        HandPipeOutputFormatter _handPipeNoCL;
        SystemTextJsonOutputFormatter _stjReflection;
        SystemTextJsonOutputFormatter _stjSourceGen;

        [GlobalSetup]
        public async Task Setup()
        {
            _shipped = new JsonSrcGenOutputFormatter();
            _hand = new HandToArrayOutputFormatter();
            _handPipeNoCL = new HandPipeOutputFormatter(false);
            _stjReflection = new SystemTextJsonOutputFormatter(new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web) { TypeInfoResolver = new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver() });
            var web = new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web) { TypeInfoResolver = MvcStjContext.Default };
            _stjSourceGen = new SystemTextJsonOutputFormatter(web);

            var type = Bodies.ModelType(Payload);
            foreach (var (name, f) in new (string, IOutputFormatter)[] { ("Shipped", _shipped), ("Hand", _hand), ("HandPipeNoCL", _handPipeNoCL), ("StjReflection", _stjReflection), ("StjSourceGen", _stjSourceGen) })
            {
                var capture = new MemoryStream();
                var pr = new PipeResponse(capture);
                var ctx = ContextFactory.Output(pr.Http, type, Bodies.Value(Payload));
                if (!f.CanWriteResult(ctx)) throw new InvalidOperationException(name + " cannot write " + type);
                await f.WriteAsync(ctx);
                await pr.CompleteAsync();
                Bodies.AssertOutput(Payload, capture.ToArray(), name);
                Console.WriteLine($"[{Payload}] {name}: {capture.Length} bytes, Content-Length header {pr.Http.Response.ContentLength?.ToString() ?? "none"}");
            }

            _response = new PipeResponse();
            _ctx = ContextFactory.Output(_response.Http, type, Bodies.Value(Payload));
        }

        Task Run(IOutputFormatter formatter)
        {
            _response.Http.Response.ContentLength = null;
            return formatter.WriteAsync(_ctx);
        }

        [Benchmark(Baseline = true)]
        public Task Shipped_JsonSrcGenOutputFormatter() => Run(_shipped);

        [Benchmark]
        public Task Hand_ToArray_BodyWriteAsync() => Run(_hand);

        [Benchmark]
        public Task Hand_PipeWrite_NoContentLength() => Run(_handPipeNoCL);

        [Benchmark]
        public Task STJ_OutputFormatter_Reflection() => Run(_stjReflection);

        [Benchmark]
        public Task STJ_OutputFormatter_SourceGen() => Run(_stjSourceGen);

        [GlobalCleanup]
        public async Task Cleanup() => await _response.CompleteAsync();
    }
}
