using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace JsonSrcGen.GeneratorTests
{
    internal sealed record GeneratorRun(IReadOnlyDictionary<string, string> Sources, ImmutableArray<Diagnostic> GeneratorDiagnostics, ImmutableArray<Diagnostic> OutputErrors)
    {
        internal string Converter => Sources[GeneratorHarness.ConverterHint];
        internal bool HasFormatter => Sources.ContainsKey(GeneratorHarness.FormatterHint);
    }

    internal static class GeneratorHarness
    {
        internal const string ConverterHint = "JsonConverter.cs";
        internal const string FormatterHint = "JsonSrcGenAspNetCore.cs";

        internal static readonly string RuntimeDirectory = Directory(typeof(object).Assembly.Location);
        internal static readonly string AspNetCoreDirectory = Directory(typeof(TextInputFormatter).Assembly.Location);

        static readonly string[] TrustedPlatformAssemblies =
            ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);

        /// <summary>Microsoft.NETCore.App assemblies from the TPA list: no ASP.NET Core, test, or Roslyn assemblies.</summary>
        internal static readonly ImmutableArray<string> RuntimePaths = FromDirectory(RuntimeDirectory);
        /// <summary>The ASP.NET Core shared framework assemblies from the TPA list.</summary>
        internal static readonly ImmutableArray<string> AspNetCorePaths = FromDirectory(AspNetCoreDirectory);

        static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.Latest);

        internal static readonly string BranchGeneratorPath = typeof(JsonGenerator).Assembly.Location;

        /// <summary>
        /// Runs the JsonGenerator in <paramref name="generatorPath"/>, loaded into a fresh load context so its static state
        /// (e.g. unique-name counters) starts as in a new compiler process. Roslyn, including ISourceGenerator, resolves
        /// from the default context.
        /// </summary>
        internal static GeneratorRun Run(string generatorPath, bool withAspNetCore, string? aspNetCoreSetting = null, string? extraSource = null)
        {
            var context = new GeneratorLoadContext();
            try
            {
                var assembly = context.LoadFromAssemblyPath(Path.GetFullPath(generatorPath));
                var generator = (ISourceGenerator)Activator.CreateInstance(assembly.GetType("JsonSrcGen.JsonGenerator", throwOnError: true)!)!;
                return Run(generator, withAspNetCore, aspNetCoreSetting, extraSource);
            }
            finally
            {
                context.Unload();
            }
        }

        internal static GeneratorRun Run(ISourceGenerator generator, bool withAspNetCore, string? aspNetCoreSetting = null, string? extraSource = null)
        {
            var paths = withAspNetCore ? RuntimePaths.AddRange(AspNetCorePaths) : RuntimePaths;
            var trees = new List<SyntaxTree> { CSharpSyntaxTree.ParseText(SampleSource.Code, ParseOptions, path: "Sample.cs") };
            if (extraSource != null) trees.Add(CSharpSyntaxTree.ParseText(extraSource, ParseOptions, path: "Stubs.cs"));
            var compilation = CSharpCompilation.Create("Sample",
                trees,
                paths.Select(p => MetadataReference.CreateFromFile(p)),
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

            var options = new Dictionary<string, string>();
            if (aspNetCoreSetting != null) options["build_property.JsonSrcGenAspNetCore"] = aspNetCoreSetting;

            var driver = CSharpGeneratorDriver.Create(new[] { generator }, parseOptions: ParseOptions, optionsProvider: new OptionsProvider(options))
                .RunGeneratorsAndUpdateCompilation(compilation, out var output, out _);

            var result = driver.GetRunResult().Results.Single();
            if (result.Exception != null) throw new InvalidOperationException("The generator threw.", result.Exception);
            return new GeneratorRun(
                result.GeneratedSources.ToDictionary(s => s.HintName, s => s.SourceText.ToString()),
                result.Diagnostics,
                output.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToImmutableArray());
        }

        static ImmutableArray<string> FromDirectory(string directory) =>
            TrustedPlatformAssemblies.Where(p => string.Equals(Directory(p), directory, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToImmutableArray();

        static string Directory(string assemblyPath) =>
            Path.GetFullPath(Path.GetDirectoryName(assemblyPath)!).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        sealed class GeneratorLoadContext() : AssemblyLoadContext("JsonSrcGen generator", isCollectible: true)
        {
            protected override Assembly? Load(AssemblyName assemblyName) => null;
        }

        sealed class OptionsProvider(IReadOnlyDictionary<string, string> global) : AnalyzerConfigOptionsProvider
        {
            static readonly Options Empty = new(new Dictionary<string, string>());
            public override AnalyzerConfigOptions GlobalOptions { get; } = new Options(global);
            public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => Empty;
            public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => Empty;
        }

        sealed class Options(IReadOnlyDictionary<string, string> values) : AnalyzerConfigOptions
        {
            public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value) => values.TryGetValue(key, out value);
        }
    }
}
