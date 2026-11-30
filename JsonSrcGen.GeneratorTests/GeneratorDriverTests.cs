using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.CodeAnalysis;
using NUnit.Framework;

namespace JsonSrcGen.GeneratorTests
{
    /// <summary>
    /// Drives JsonGenerator over a fixed sample once per variant (no MVC, MVC, MVC opted out) and checks that MVC
    /// support only adds the formatter source: the converter is identical in all three and matches master.
    /// </summary>
    public class GeneratorDriverTests
    {
        GeneratorRun _noMvc = null!, _mvc = null!, _optOut = null!;

        [OneTimeSetUp]
        public void RunGenerator()
        {
            var generator = GeneratorHarness.BranchGeneratorPath;
            _noMvc = GeneratorHarness.Run(generator, withAspNetCore: false);
            _mvc = GeneratorHarness.Run(generator, withAspNetCore: true);
            _optOut = GeneratorHarness.Run(generator, withAspNetCore: true, aspNetCoreSetting: "False");
        }

        [Test]
        public void ReferenceSets_SeparateRuntimeFromAspNetCore()
        {
            Assert.That(GeneratorHarness.RuntimePaths, Is.Not.Empty);
            Assert.That(GeneratorHarness.RuntimePaths.Select(Path.GetFileName), Has.None.StartsWith("Microsoft.AspNetCore."));
            Assert.That(GeneratorHarness.AspNetCorePaths, Has.Some.EqualTo(typeof(TextInputFormatter).Assembly.Location).IgnoreCase);
        }

        [TestCase("no MVC", false)]
        [TestCase("MVC", true)]
        [TestCase("MVC opted out", false)]
        public void Variant_CompilesCleanly_AndEmitsFormatterOnlyWithMvc(string variant, bool expectFormatter)
        {
            var run = variant switch { "no MVC" => _noMvc, "MVC" => _mvc, _ => _optOut };
            Assert.That(run.GeneratorDiagnostics, Is.Empty, string.Join(Environment.NewLine, run.GeneratorDiagnostics));
            Assert.That(run.OutputErrors, Is.Empty, string.Join(Environment.NewLine, run.OutputErrors));
            Assert.That(run.HasFormatter, Is.EqualTo(expectFormatter));
            if (expectFormatter) Assert.That(run.Sources[GeneratorHarness.FormatterHint], Does.Contain("typeof(global::Sample.Person)"));
        }

        [Test]
        public void Formatter_ReadsButDoesNotWriteGuidValueRoot()
        {
            var formatter = _mvc.Sources[GeneratorHarness.FormatterHint];
            Assert.That(formatter, Does.Not.Contain("(global::System.Guid)obj"), "Guid must have no write case");
            Assert.That(formatter, Does.Contain("Converter.FromJson(default(global::System.Guid), json)"), "Guid must keep its read case");
        }

        [Test]
        public void Formatter_ReadsButDoesNotWriteRootsContainingADictionary()
        {
            // Output-excluded roots sort first: Person (Dictionary property), List<Person> (through Person),
            // Dictionary<string, int> and the Guid JsonValue. Address[], Address and Point stay writable.
            var formatter = _mvc.Sources[GeneratorHarness.FormatterHint];
            Assert.That(formatter, Does.Contain("const int WritableStart = 4;"));
            foreach (var type in new[] { "global::Sample.Person", "global::System.Collections.Generic.List<global::Sample.Person>",
                "global::System.Collections.Generic.Dictionary<global::System.String, global::System.Int32>" })
            {
                Assert.That(formatter, Does.Not.Contain("var value = (" + type + ")obj;"), type + " must have no write case");
                Assert.That(formatter, Does.Contain("typeof(" + type + ")"), type + " must keep its read case");
            }
            foreach (var type in new[] { "global::Sample.Address[]", "global::Sample.Address", "global::Sample.Point" })
                Assert.That(formatter, Does.Contain("var value = (" + type + ")obj;"), type + " must keep its write case");
        }

        [Test]
        public void Converter_IsIdenticalAcrossVariants_AndMatchesMasterSnapshot()
        {
            Assert.That(_mvc.Sources.Keys.Except(new[] { GeneratorHarness.FormatterHint }), Is.EquivalentTo(_noMvc.Sources.Keys));
            foreach (var (hint, source) in _noMvc.Sources)
            {
                Assert.That(_mvc.Sources[hint], Is.EqualTo(source), "MVC changed " + hint);
                Assert.That(_optOut.Sources[hint], Is.EqualTo(source), "Opt-out changed " + hint);
            }

            // Newlines are normalized so a checkout with different line endings does not fail.
            var snapshot = File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, MasterSnapshot.RelativePath));
            Assert.That(_noMvc.Converter.Replace("\r\n", "\n"), Is.EqualTo(snapshot.Replace("\r\n", "\n")), "Converter differs from the master snapshot; see README.md.");
        }

        [Test]
        public void FormatterFailure_ReportsWarning_AndPreservesConverter()
        {
            const string failure = "Injected MVC formatter template failure.";
            var generator = new JsonGenerator(() => throw new InvalidOperationException(failure));
            var run = GeneratorHarness.Run(generator, withAspNetCore: true);

            var warning = run.GeneratorDiagnostics.Single();
            Assert.That(warning.Id, Is.EqualTo("JSG0001"));
            Assert.That(warning.Severity, Is.EqualTo(DiagnosticSeverity.Warning));
            Assert.That(warning.GetMessage(), Does.Contain(failure));
            Assert.That(run.HasFormatter, Is.False);
            Assert.That(run.OutputErrors, Is.Empty, string.Join(Environment.NewLine, run.OutputErrors));
            Assert.That(run.Sources.Keys, Is.EquivalentTo(_noMvc.Sources.Keys));
            Assert.That(run.Converter, Does.Contain("FromJson(Sample.Person value, ReadOnlySpan<byte> json)"));
        }

        [Test]
        public void Formatter_IsOmitted_WhenBadHttpRequestExceptionIsUnavailable()
        {
            // Stubs satisfy every other IsAvailable probe, so only the missing BadHttpRequestException can suppress the formatter.
            const string stubs = @"
namespace Microsoft.AspNetCore.Mvc.Formatters { public abstract class TextInputFormatter { } public abstract class TextOutputFormatter { } }
namespace Microsoft.AspNetCore.Http { public abstract class HttpRequest { public abstract object BodyReader { get; } } }";
            var run = GeneratorHarness.Run(GeneratorHarness.BranchGeneratorPath, withAspNetCore: false, extraSource: stubs);
            Assert.That(run.GeneratorDiagnostics, Is.Empty);
            Assert.That(run.OutputErrors, Is.Empty);
            Assert.That(run.Sources.ContainsKey(GeneratorHarness.ConverterHint), Is.True, "converter must still be emitted");
            Assert.That(run.HasFormatter, Is.False, "formatter must be omitted without BadHttpRequestException");
        }
    }
}
