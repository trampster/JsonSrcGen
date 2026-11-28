using BenchmarkDotNet.Running;

[assembly: JsonSrcGen.JsonList(typeof(Benchmarks.AspNetCore.Item))]

namespace Benchmarks.AspNetCore
{
    public static class Program
    {
        // Examples:
        //   dotnet run -c Release -- --filter "*TypeDispatch*" --job short
        //   dotnet run -c Release -- --filter "*MvcInput*" "*MvcOutput*" --job short
        //   dotnet run -c Release -- --filter "*BodyRead*" "*ResponseWrite*"
        //   dotnet run -c Release -- --filter "*EndToEnd*"
        public static void Main(string[] args) => BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
    }
}
