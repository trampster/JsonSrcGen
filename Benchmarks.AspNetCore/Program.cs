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
            if (args.Length > 0 && args[0] == "--probe") { Probe().GetAwaiter().GetResult(); return; }
            BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
        }

        // Diagnostic only: times sequential Kestrel round trips per host with a plain stopwatch (percentiles), no BenchmarkDotNet.
        static async System.Threading.Tasks.Task Probe()
        {
            var k = new Kestrel { Payload = PayloadSize.Large_1000Items, Chunked = false };
            await k.Setup();
            foreach (var name in new[] { "STJ_Reflection", "JsonSrcGen_Shipped", "Shipped_Read_PipeWrite_NoContentLength", "Shipped_Read_ToArrayWrite_NoContentLength", "Hand_Read_Hand_Write", "STJ_Reflection", "JsonSrcGen_Shipped", "Shipped_Read_PipeWrite_NoContentLength" })
            {
                var m = typeof(Kestrel).GetMethod(name);
                var f = (System.Func<System.Threading.Tasks.Task<byte[]>>)System.Delegate.CreateDelegate(typeof(System.Func<System.Threading.Tasks.Task<byte[]>>), k, m);
                for (int i = 0; i < 300; i++) await f();
                var t = new double[1000];
                for (int i = 0; i < t.Length; i++) { long s0 = System.Diagnostics.Stopwatch.GetTimestamp(); await f(); t[i] = System.Diagnostics.Stopwatch.GetElapsedTime(s0).TotalMilliseconds; }
                System.Array.Sort(t);
                System.Console.WriteLine($"{name,-24} p10 {t[100]:F2} p50 {t[500]:F2} p90 {t[900]:F2} p99 {t[990]:F2} ms");
            }
            await k.Cleanup();
        }
    }
}
