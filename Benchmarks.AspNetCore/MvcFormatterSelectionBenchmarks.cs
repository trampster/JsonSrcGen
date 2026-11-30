using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Benchmarks.AspNetCore
{
    // Same registration as the shipped JsonSrcGen formatters: 3 media types, 2 encodings.
    public static class FormatterSetup
    {
        public static void Configure(MediaTypeCollection media, IList<Encoding> encodings)
        {
            media.Add("application/json");
            media.Add("text/json");
            media.Add("application/*+json");
            encodings.Add(Encoding.UTF8);
            encodings.Add(Encoding.Unicode);
        }
    }

    public sealed class GenericInput<T> : TextInputFormatter
    {
        public GenericInput()
        {
            FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings);
        }
        protected override bool CanReadType(Type type) => type == typeof(T);
        public override Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context, Encoding encoding) => throw new NotSupportedException();
    }

    public sealed class GenericOutput<T> : TextOutputFormatter
    {
        public GenericOutput()
        {
            FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings);
        }
        protected override bool CanWriteType(Type type) => type == typeof(T);
        public override Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding) => throw new NotSupportedException();
    }

    public sealed class DictInput : TextInputFormatter
    {
        readonly FrozenDictionary<Type, int> _map;
        public DictInput(Type[] types)
        {
            _map = types.Select((t, i) => (t, i)).ToFrozenDictionary(x => x.t, x => x.i);
            FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings);
        }
        protected override bool CanReadType(Type type) => _map.ContainsKey(type);
        public override Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context, Encoding encoding) => throw new NotSupportedException();
    }

    public sealed class DictOutput : TextOutputFormatter
    {
        readonly FrozenDictionary<Type, int> _map;
        public DictOutput(Type[] types)
        {
            _map = types.Select((t, i) => (t, i)).ToFrozenDictionary(x => x.t, x => x.i);
            FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings);
        }
        protected override bool CanWriteType(Type type) => type != null && _map.ContainsKey(type);
        public override Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding) => throw new NotSupportedException();
    }

    public sealed class IfInput1 : TextInputFormatter
    {
        public IfInput1() { FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings); }
        protected override bool CanReadType(Type t)
        {
            if (t == typeof(D0)) return true;
            return false;
        }
        public override Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context, Encoding encoding) => throw new NotSupportedException();
    }
    public sealed class IfOutput1 : TextOutputFormatter
    {
        public IfOutput1() { FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings); }
        protected override bool CanWriteType(Type t)
        {
            if (t == typeof(D0)) return true;
            return false;
        }
        public override Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding) => throw new NotSupportedException();
    }

    public sealed class IfInput8 : TextInputFormatter
    {
        public IfInput8() { FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings); }
        protected override bool CanReadType(Type t)
        {
            if (t == typeof(D0)) return true;
            if (t == typeof(D1)) return true;
            if (t == typeof(D2)) return true;
            if (t == typeof(D3)) return true;
            if (t == typeof(D4)) return true;
            if (t == typeof(D5)) return true;
            if (t == typeof(D6)) return true;
            if (t == typeof(D7)) return true;
            return false;
        }
        public override Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context, Encoding encoding) => throw new NotSupportedException();
    }
    public sealed class IfOutput8 : TextOutputFormatter
    {
        public IfOutput8() { FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings); }
        protected override bool CanWriteType(Type t)
        {
            if (t == typeof(D0)) return true;
            if (t == typeof(D1)) return true;
            if (t == typeof(D2)) return true;
            if (t == typeof(D3)) return true;
            if (t == typeof(D4)) return true;
            if (t == typeof(D5)) return true;
            if (t == typeof(D6)) return true;
            if (t == typeof(D7)) return true;
            return false;
        }
        public override Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding) => throw new NotSupportedException();
    }

    public sealed class IfInput32 : TextInputFormatter
    {
        public IfInput32() { FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings); }
        protected override bool CanReadType(Type t)
        {
            if (t == typeof(D0)) return true;
            if (t == typeof(D1)) return true;
            if (t == typeof(D2)) return true;
            if (t == typeof(D3)) return true;
            if (t == typeof(D4)) return true;
            if (t == typeof(D5)) return true;
            if (t == typeof(D6)) return true;
            if (t == typeof(D7)) return true;
            if (t == typeof(D8)) return true;
            if (t == typeof(D9)) return true;
            if (t == typeof(D10)) return true;
            if (t == typeof(D11)) return true;
            if (t == typeof(D12)) return true;
            if (t == typeof(D13)) return true;
            if (t == typeof(D14)) return true;
            if (t == typeof(D15)) return true;
            if (t == typeof(D16)) return true;
            if (t == typeof(D17)) return true;
            if (t == typeof(D18)) return true;
            if (t == typeof(D19)) return true;
            if (t == typeof(D20)) return true;
            if (t == typeof(D21)) return true;
            if (t == typeof(D22)) return true;
            if (t == typeof(D23)) return true;
            if (t == typeof(D24)) return true;
            if (t == typeof(D25)) return true;
            if (t == typeof(D26)) return true;
            if (t == typeof(D27)) return true;
            if (t == typeof(D28)) return true;
            if (t == typeof(D29)) return true;
            if (t == typeof(D30)) return true;
            if (t == typeof(D31)) return true;
            return false;
        }
        public override Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context, Encoding encoding) => throw new NotSupportedException();
    }
    public sealed class IfOutput32 : TextOutputFormatter
    {
        public IfOutput32() { FormatterSetup.Configure(SupportedMediaTypes, SupportedEncodings); }
        protected override bool CanWriteType(Type t)
        {
            if (t == typeof(D0)) return true;
            if (t == typeof(D1)) return true;
            if (t == typeof(D2)) return true;
            if (t == typeof(D3)) return true;
            if (t == typeof(D4)) return true;
            if (t == typeof(D5)) return true;
            if (t == typeof(D6)) return true;
            if (t == typeof(D7)) return true;
            if (t == typeof(D8)) return true;
            if (t == typeof(D9)) return true;
            if (t == typeof(D10)) return true;
            if (t == typeof(D11)) return true;
            if (t == typeof(D12)) return true;
            if (t == typeof(D13)) return true;
            if (t == typeof(D14)) return true;
            if (t == typeof(D15)) return true;
            if (t == typeof(D16)) return true;
            if (t == typeof(D17)) return true;
            if (t == typeof(D18)) return true;
            if (t == typeof(D19)) return true;
            if (t == typeof(D20)) return true;
            if (t == typeof(D21)) return true;
            if (t == typeof(D22)) return true;
            if (t == typeof(D23)) return true;
            if (t == typeof(D24)) return true;
            if (t == typeof(D25)) return true;
            if (t == typeof(D26)) return true;
            if (t == typeof(D27)) return true;
            if (t == typeof(D28)) return true;
            if (t == typeof(D29)) return true;
            if (t == typeof(D30)) return true;
            if (t == typeof(D31)) return true;
            return false;
        }
        public override Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding) => throw new NotSupportedException();
    }

    public static class FormatterFactory
    {
        public static TextInputFormatter IfInput(int n) => n switch { 1 => new IfInput1(), 8 => new IfInput8(), 32 => new IfInput32(), _ => throw new ArgumentOutOfRangeException() };
        public static TextOutputFormatter IfOutput(int n) => n switch { 1 => new IfOutput1(), 8 => new IfOutput8(), 32 => new IfOutput32(), _ => throw new ArgumentOutOfRangeException() };
    }

    // Mimics MVC's BodyModelBinder: iterate InputFormatters and take the first that CanRead(context).
    [BenchmarkDotNet.Attributes.MediumRunJob]
    public class MvcInputFormatterSelection
    {
        [Params(1, 8, 32)] public int N;
        [Params(Position.First, Position.Last)] public Position Pos;

        InputFormatterContext _ctx;
        IList<IInputFormatter> _single, _singleDict, _many;

        [GlobalSetup]
        public void Setup()
        {
            var types = DummyTypes.All.Take(N).ToArray();
            var target = Pos == Position.First ? types[0] : types[N - 1];
            var http = new DefaultHttpContext();
            http.Request.ContentType = "application/json";
            var metadata = new EmptyModelMetadataProvider().GetMetadataForType(target);
            _ctx = new InputFormatterContext(http, "model", new ModelStateDictionary(), metadata,
                (s, e) => new StreamReader(s, e), treatEmptyInputAsDefaultValue: false);
            _single = new List<IInputFormatter> { FormatterFactory.IfInput(N) };
            _singleDict = new List<IInputFormatter> { new DictInput(types) };
            _many = types.Select(t => (IInputFormatter)Activator.CreateInstance(typeof(GenericInput<>).MakeGenericType(t))).ToList();
        }

        static IInputFormatter Select(IList<IInputFormatter> formatters, InputFormatterContext ctx)
        {
            for (int i = 0; i < formatters.Count; i++)
                if (formatters[i].CanRead(ctx)) return formatters[i];
            return null;
        }

        [Benchmark(Baseline = true)] public IInputFormatter SingleFormatter_IfChain() => Select(_single, _ctx);
        [Benchmark] public IInputFormatter SingleFormatter_FrozenDictionary() => Select(_singleDict, _ctx);
        [Benchmark] public IInputFormatter N_GenericFormatters() => Select(_many, _ctx);
    }

    // Uses MVC's real DefaultOutputFormatterSelector (what ObjectResult executor uses).
    [BenchmarkDotNet.Attributes.MediumRunJob]
    public class MvcOutputFormatterSelection
    {
        [Params(1, 8, 32)] public int N;
        [Params(Position.First, Position.Last)] public Position Pos;

        DefaultOutputFormatterSelector _selector;
        DefaultHttpContext _http;
        OutputFormatterWriteContext _ctx;
        IList<IOutputFormatter> _single, _singleDict, _many;
        readonly MediaTypeCollection _empty = new MediaTypeCollection();

        [GlobalSetup]
        public void Setup()
        {
            var types = DummyTypes.All.Take(N).ToArray();
            var target = Pos == Position.First ? types[0] : types[N - 1];
            _selector = new DefaultOutputFormatterSelector(Options.Create(new MvcOptions()), NullLoggerFactory.Instance);
            _http = new DefaultHttpContext();
            _http.Request.Headers["Accept"] = "application/json";
            _ctx = new OutputFormatterWriteContext(_http, (s, e) => new StreamWriter(s, e), target, Activator.CreateInstance(target));
            _single = new List<IOutputFormatter> { FormatterFactory.IfOutput(N) };
            _singleDict = new List<IOutputFormatter> { new DictOutput(types) };
            _many = types.Select(t => (IOutputFormatter)Activator.CreateInstance(typeof(GenericOutput<>).MakeGenericType(t))).ToList();
        }

        IOutputFormatter Run(IList<IOutputFormatter> f)
        {
            _ctx.ContentType = default;
            _ctx.ContentTypeIsServerDefined = false;
            return _selector.SelectFormatter(_ctx, f, _empty);
        }

        [Benchmark(Baseline = true)] public IOutputFormatter SingleFormatter_IfChain() => Run(_single);
        [Benchmark] public IOutputFormatter SingleFormatter_FrozenDictionary() => Run(_singleDict);
        [Benchmark] public IOutputFormatter N_GenericFormatters() => Run(_many);
    }
}
