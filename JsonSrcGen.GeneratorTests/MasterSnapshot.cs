using System;
using System.IO;
using System.Runtime.CompilerServices;
using NUnit.Framework;

namespace JsonSrcGen.GeneratorTests
{
    /// <summary>
    /// Regenerates Snapshots/JsonConverter.master.txt from a JsonSrcGen.dll built from master (see README.md).
    /// Explicit, and ignored unless JSONSRCGEN_MASTER_GENERATOR points at that DLL.
    /// </summary>
    public class MasterSnapshot
    {
        internal const string RelativePath = "Snapshots/JsonConverter.master.txt";
        const string GeneratorVariable = "JSONSRCGEN_MASTER_GENERATOR";

        [Test, Explicit("Rewrites the snapshot from a master build; see README.md.")]
        public void RegenerateMasterSnapshot()
        {
            var generatorPath = Environment.GetEnvironmentVariable(GeneratorVariable);
            if (string.IsNullOrEmpty(generatorPath)) Assert.Ignore($"Set {GeneratorVariable} to the master JsonSrcGen.dll.");
            Assert.That(File.Exists(generatorPath), Is.True, generatorPath);

            var run = GeneratorHarness.Run(generatorPath, withAspNetCore: false);
            Assert.That(run.GeneratorDiagnostics, Is.Empty, string.Join(Environment.NewLine, run.GeneratorDiagnostics));
            Assert.That(run.OutputErrors, Is.Empty, string.Join(Environment.NewLine, run.OutputErrors));

            var target = Path.Combine(SourceDirectory(), RelativePath);
            File.WriteAllText(target, run.Converter);
            TestContext.Out.WriteLine($"Wrote {target} from {generatorPath}.");
        }

        static string SourceDirectory([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;
    }
}
