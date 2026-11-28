using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace JsonSrcGen
{
    internal static class AspNetCoreFormatterGenerator
    {
        internal static bool IsAvailable(Compilation compilation) =>
            compilation.GetTypeByMetadataName("Microsoft.AspNetCore.Mvc.Formatters.TextInputFormatter") != null &&
            compilation.GetTypeByMetadataName("Microsoft.AspNetCore.Mvc.Formatters.TextOutputFormatter") != null &&
            compilation.GetTypeByMetadataName("Microsoft.AspNetCore.Http.HttpRequest")?.GetMembers("BodyReader").OfType<IPropertySymbol>().Any() == true;

        enum RootKind { Class, Struct, ReadOnlyStruct, Value }

        internal static string Generate(Compilation compilation, IEnumerable<JsonClass> classes,
            IEnumerable<JsonType> lists, IEnumerable<JsonType> arrays, IEnumerable<(JsonType, JsonType)> dictionaries,
            IEnumerable<JsonType> values)
        {
            var roots = new List<(string Type, RootKind Kind, string ReadType)>();
            foreach (var c in classes.Where(c => c.CanFormatMvcRoot))
                roots.Add(("global::" + c.FullName, !c.StructRef ? RootKind.Class : c.ReadOnly ? RootKind.ReadOnlyStruct : RootKind.Struct, null));
            foreach (var t in lists)
                roots.Add(($"List<global::{t.FullName}>", RootKind.Value, $"List<global::{t.FullNameWithNullableAnnotation}>"));
            foreach (var t in arrays)
                roots.Add(($"global::{t.FullName}[]", RootKind.Value, $"global::{t.FullNameWithNullableAnnotation}[]"));
            foreach (var (k, v) in dictionaries)
                roots.Add(($"Dictionary<global::{k.FullName}, global::{v.FullName}>", RootKind.Value, null));
            foreach (var t in values.Where(t => !t.IsRefLikeType))
                roots.Add(("global::" + t.FullName, RootKind.Value, null));

            // Readonly structs only have a ToJson overload. Keep readable indices contiguous.
            roots = roots.OrderBy(r => r.Kind == RootKind.ReadOnlyStruct).ToList();
            var read = new StringBuilder();
            var write = new StringBuilder();
            for (int i = 0; i < roots.Count; i++)
            {
                var (type, kind, readType) = roots[i];
                if (kind != RootKind.ReadOnlyStruct)
                {
                    read.AppendLine($"                case {i}:");
                    read.AppendLine("                {");
                    if (kind == RootKind.Value)
                        read.AppendLine($"                    return Converter.FromJson(default({readType ?? type}), json);");
                    else
                    {
                        if (kind == RootKind.Class)
                            read.AppendLine("                    if (IsNull(json)) return null;");
                        read.AppendLine($"                    var value = {(kind == RootKind.Class ? $"new {type}()" : $"default({type})")};");
                        read.AppendLine($"                    EnsureEnd(Converter.FromJson({(kind == RootKind.Struct ? "ref " : "")}value, json));");
                        read.AppendLine("                    return value;");
                    }
                    read.AppendLine("                }");
                }

                write.AppendLine($"                case {i}:");
                write.AppendLine("                {");
                write.AppendLine($"                    var value = ({type})obj;");
                string arg = kind == RootKind.Struct || kind == RootKind.ReadOnlyStruct ? "ref value" : "value";
                write.AppendLine($"                    if (utf8) Write(response, Converter.ToJsonUtf8({arg}));");
                write.AppendLine($"                    else Write(response, Converter.ToJson({arg}), encoding);");
                write.AppendLine("                    return;");
                write.AppendLine("                }");
            }

            using var reader = new StreamReader(typeof(JsonGenerator).Assembly.GetManifestResourceStream("JsonSrcGen.AspNetCoreFormatters"));
            return reader.ReadToEnd()
                .Replace("/*TypeIndex*/", EmitTypeIndex(compilation, roots.Select(r => r.Type).ToArray()))
                .Replace("/*ReadableCount*/", roots.Count(r => r.Kind != RootKind.ReadOnlyStruct).ToString())
                .Replace("/*ReadCases*/", read.ToString())
                .Replace("/*WriteCases*/", write.ToString());
        }

        static string EmitTypeIndex(Compilation compilation, string[] types)
        {
            // Measured crossover: if-chain beats FrozenDictionary up to ~16 types and ties at ~32; see Benchmarks.AspNetCore/README.md
            const int LinearSearchThreshold = 16;
            var code = new StringBuilder();
            if (types.Length <= LinearSearchThreshold)
            {
                code.AppendLine("        internal static int GetTypeIndex(Type? type)");
                code.AppendLine("        {");
                for (int i = 0; i < types.Length; i++)
                    code.AppendLine($"            if (type == typeof({types[i]})) return {i};");
                code.AppendLine("            return -1;");
                code.AppendLine("        }");
            }
            else
            {
                bool frozen = compilation.GetTypeByMetadataName("System.Collections.Frozen.FrozenDictionary`2") != null;
                string table = frozen ? "global::System.Collections.Frozen.FrozenDictionary" : "Dictionary";
                code.AppendLine($"        static readonly {table}<Type, int> Indices =");
                if (frozen) code.AppendLine($"            {table}.ToFrozenDictionary(");
                code.AppendLine("            new Dictionary<Type, int>");
                code.AppendLine("            {");
                for (int i = 0; i < types.Length; i++)
                    code.AppendLine($"                [typeof({types[i]})] = {i},");
                code.AppendLine(frozen ? "            });" : "            };");
                code.AppendLine("        internal static int GetTypeIndex(Type? type) => type != null && Indices.TryGetValue(type, out var i) ? i : -1;");
            }
            return code.ToString();
        }
    }
}
