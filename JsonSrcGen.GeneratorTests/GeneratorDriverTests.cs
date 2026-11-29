using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Formatters;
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
    }
}
