#if JSONSRCGEN_CORE_ONLY
using BenchmarkDotNet.Running;

namespace Benchmarks.AspNetCore
{
    // Entry point for core-only builds (JsonSrcGenCoreOnly=true), which compile only the converter suites so the
    // project also builds against a generator without the MVC formatters, such as master.
    public static class Program
    {
        public static void Main(string[] args) => BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
    }
}
#endif
