# JsonSrcGen.GeneratorTests

Drives `JsonGenerator` with a Roslyn `CSharpGeneratorDriver` over the fixed sample in
[SampleSource.cs](SampleSource.cs) (classes, a struct, and `JsonList`, `JsonArray`, `JsonDictionary` and
`JsonValue` attributes) in three variants, each generated and compiled once:

| Variant | References | `build_property.JsonSrcGenAspNetCore` | Formatter |
| --- | --- | --- | --- |
| no MVC | Microsoft.NETCore.App assemblies from the test host's TPA list | unset | not emitted |
| MVC | the same plus the ASP.NET Core shared framework directory (located via `typeof(TextInputFormatter).Assembly.Location`) | unset | emitted |
| MVC opted out | as MVC | `False` (via `AnalyzerConfigOptionsProvider`) | not emitted |

Each variant must compile without errors. All non-formatter sources must be identical across the variants.
`JsonConverter.cs` must also match `Snapshots/JsonConverter.master.txt` after normalizing line endings.

Every run loads the generator into a fresh collectible `AssemblyLoadContext`, so process-wide static state starts
empty as in a new compiler process. This matters because `UniqueNumberGenerator` is a static counter: in a reused
process (compiler server, repeated driver runs) generated local names such as `foundNNN` drift between runs.

Known pre-existing limitation, out of scope here: a model with both an array property and a `List` property emits a
duplicate `listN` local (CS0128), so the sample keeps its array property in a model without lists.

## Regenerating the master snapshot

Regenerate after changing the sample or when master's converter output intentionally changes. The snapshot was
produced from a master worktree at commit `2a6a74c`.

```powershell
$dotnet = "$env:USERPROFILE/.dotnet/dotnet.exe"
$master = "C:/repos/.local/jsg50-master"   # a worktree of master; only build outputs are written there

& $dotnet build "$master/JsonSrcGen/JsonSrcGen.csproj" -c Release -p:UseSharedCompilation=false
& $dotnet build JsonSrcGen.GeneratorTests/JsonSrcGen.GeneratorTests.csproj -p:UseSharedCompilation=false

$env:JSONSRCGEN_MASTER_GENERATOR = "$master/JsonSrcGen/bin/Release/netstandard2.0/JsonSrcGen.dll"
& $dotnet test JsonSrcGen.GeneratorTests/JsonSrcGen.GeneratorTests.csproj --no-build --filter "Name=RegenerateMasterSnapshot"
Remove-Item Env:JSONSRCGEN_MASTER_GENERATOR
```

`RegenerateMasterSnapshot` is `[Explicit]` and is ignored unless `JSONSRCGEN_MASTER_GENERATOR` is set. It runs the
master generator over the same sample without ASP.NET Core and overwrites
`JsonSrcGen.GeneratorTests/Snapshots/JsonConverter.master.txt` with the exact generated text. Review the diff before
committing it.
