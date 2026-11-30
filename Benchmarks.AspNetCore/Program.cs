using BenchmarkDotNet.Running;

[assembly: JsonSrcGen.JsonList(typeof(Benchmarks.AspNetCore.Item))]

namespace Benchmarks.AspNetCore
{
    public static class Program
    {
        // Examples (suites: TypeDispatch*, MvcInput/OutputFormatterSelection, ShippedFormatterRead/Write, Kestrel):
        //   dotnet run -c Release -- --filter "*TypeDispatch*"
        //   dotnet run -c Release -- --filter "*MvcInput*" "*MvcOutput*"
        //   dotnet run -c Release -- --filter "*ShippedFormatterRead*" "*ShippedFormatterWrite*"
        //   dotnet run -c Release -- --filter "*Kestrel*"
        public static void Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--verify-zero-copy")
            {
                new ShippedFormatterReadCompleted { Payload = PayloadSize.Small_1Item }.Setup();
                new ShippedFormatterReadCompleted { Payload = PayloadSize.Large_1000Items }.Setup();
                return;
            }
            if (args.Length > 0 && args[0] == "--serve") { LoadHarness.Serve(args[1], args[2]).GetAwaiter().GetResult(); return; }
            if (args.Length > 0 && args[0] == "--load") { LoadHarness.Run(args).GetAwaiter().GetResult(); return; }
            if (args.Length > 0 && args[0] == "--paired-kestrel") { PairedKestrel.Run(args).GetAwaiter().GetResult(); return; }
            if (args.Length > 0 && args[0] == "--paired-report") { PairedKestrel.Report(args[1]); return; }
            if (args.Length > 0 && args[0] == "--probe") { Probe(args).GetAwaiter().GetResult(); return; }
            BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
        }

        // Diagnostic only: times sequential Kestrel round trips per host with a plain stopwatch (percentiles), no BenchmarkDotNet.
        // Usage: --probe [small|large] [chunked] [count]  (default large, fixed-length request, 2000 samples)
        static async System.Threading.Tasks.Task Probe(string[] args)
        {
            bool large = !System.Array.Exists(args, a => a == "small");
            bool chunked = System.Array.Exists(args, a => a == "chunked");
            int count = 2000;
            foreach (var a in args) if (int.TryParse(a, out var c)) count = c;
            System.Console.WriteLine($"probe: {(large ? "Large" : "Small")} payload, {(chunked ? "chunked" : "Content-Length")} request, {count} sequential requests; {System.Environment.OSVersion}");
            var k = new Kestrel { Payload = large ? PayloadSize.Large_1000Items : PayloadSize.Small_1Item, Chunked = chunked };
            await k.Setup();
            foreach (var name in new[] { "STJ_Reflection", "STJ_SourceGen", "JsonSrcGen_Shipped", "Shipped_Read_PipeWrite_WithContentLength", "Shipped_Read_PipeWrite_NoContentLength", "Shipped_Read_ToArrayWrite_NoContentLength", "Hand_Read_Hand_Write", "STJ_Reflection", "JsonSrcGen_Shipped", "Shipped_Read_PipeWrite_WithContentLength" })
            {
                var m = typeof(Kestrel).GetMethod(name);
                var f = (System.Func<System.Threading.Tasks.Task<byte[]>>)System.Delegate.CreateDelegate(typeof(System.Func<System.Threading.Tasks.Task<byte[]>>), k, m);
                for (int i = 0; i < 300; i++) await f();
                var t = new double[count];
                for (int i = 0; i < t.Length; i++) { long s0 = System.Diagnostics.Stopwatch.GetTimestamp(); await f(); t[i] = System.Diagnostics.Stopwatch.GetElapsedTime(s0).TotalMilliseconds; }
                System.Array.Sort(t);
                System.Console.WriteLine($"{name,-42} p10 {t[count / 10]:F2} p50 {t[count / 2]:F2} p90 {t[count * 9 / 10]:F2} p99 {t[count * 99 / 100]:F2} max {t[count - 1]:F2} ms");
            }
            await k.Cleanup();
        }
    }
}
