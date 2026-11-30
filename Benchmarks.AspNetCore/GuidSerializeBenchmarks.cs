using System;
using System.Collections.Generic;
using BenchmarkDotNet.Attributes;

[assembly: JsonSrcGen.JsonList(typeof(Benchmarks.AspNetCore.GuidModel))]

namespace Benchmarks.AspNetCore
{
    [JsonSrcGen.Json]
    public class GuidModel
    {
        public Guid A { get; set; }
        public Guid B { get; set; }
        public Guid C { get; set; }
        public Guid D { get; set; }
        public Guid E { get; set; }
        public Guid F { get; set; }
        public Guid G { get; set; }
        public Guid H { get; set; }
    }

    /// <summary>
    /// Round 8 (REGRESSION.md): ToJsonUtf8 of a model with eight Guid properties, which exercises JsonUtf8Builder.Append(Guid)
    /// and its hex lookup tables (the 0x1_ row fix). Builds against either generator, including master
    /// (-p:JsonSrcGenProjectPath=... -p:JsonSrcGenCoreOnly=true, or the same names as environment variables for BDN's rebuild).
    /// </summary>
    [MediumRunJob]
    [MemoryDiagnoser]
    public class GuidSerialize
    {
        public enum Size { Small_1, Large_1000 }

        [Params(Size.Small_1, Size.Large_1000)]
        public Size Payload { get; set; }

        readonly JsonSrcGen.JsonConverter _converter = new JsonSrcGen.JsonConverter();
        GuidModel _one;
        List<GuidModel> _many;

        [GlobalSetup]
        public void Setup()
        {
            // Fixed seed: identical constant data in both variants. Random bytes hit the 0x1_ row in ~22% of Guids.
            var random = new Random(8);
            Guid Next() { var b = new byte[16]; random.NextBytes(b); return new Guid(b); }
            GuidModel Make() => new GuidModel { A = Next(), B = Next(), C = Next(), D = Next(), E = Next(), F = Next(), G = Next(), H = Next() };
            _one = Make();
            _many = new List<GuidModel>(1000);
            for (int i = 0; i < 1000; i++) _many.Add(Make());

            // Reports which table this build contains (master writes byte 0x12 as "02").
            var probe = new GuidModel { A = Guid.Parse("12141618-1a1c-1e10-1214-161812345678") };
            string json = System.Text.Encoding.UTF8.GetString(_converter.ToJsonUtf8(probe));
            Console.WriteLine("// GuidSerialize variant: " + (json.Contains("12141618-1a1c-1e10-1214-161812345678") ? "fixed hex table (branch)" : "master hex table") + " " + json.Substring(0, 46));
        }

        [Benchmark]
        public int ToJsonUtf8() => Payload == Size.Small_1 ? _converter.ToJsonUtf8(_one).Length : _converter.ToJsonUtf8(_many).Length;
    }
}
