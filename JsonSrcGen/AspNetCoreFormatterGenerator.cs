using Microsoft.CodeAnalysis;
using System;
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
            compilation.GetTypeByMetadataName("Microsoft.AspNetCore.Http.BadHttpRequestException") != null &&
            compilation.GetTypeByMetadataName("Microsoft.AspNetCore.Http.HttpRequest")?.GetMembers("BodyReader").OfType<IPropertySymbol>().Any() == true;

        internal static bool CanConstruct(INamedTypeSymbol type, Compilation compilation)
        {
            if (type.IsAbstract) return false;
            var ctor = type.InstanceConstructors.FirstOrDefault(c => c.Parameters.Length == 0 &&
                compilation.IsSymbolAccessibleWithin(c, compilation.Assembly));
            if (ctor == null || HasAttribute(ctor, "System.ObsoleteAttribute")) return false;
            if (HasAttribute(ctor, "System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute")) return true;
            for (var current = type; current != null; current = current.BaseType)
                if (current.GetMembers().Any(IsRequired)) return false;
            return true;
        }

        // The analyzer targets Roslyn 3.8. Newer hosts expose IsRequired on these interfaces;
        // older hosts can still encounter RequiredMemberAttribute in referenced assemblies.
        static readonly System.Reflection.PropertyInfo RequiredProperty = typeof(IPropertySymbol).GetProperty("IsRequired");
        static readonly System.Reflection.PropertyInfo RequiredField = typeof(IFieldSymbol).GetProperty("IsRequired");

        static bool IsRequired(ISymbol member)
        {
            if (!(member is IPropertySymbol || member is IFieldSymbol)) return false;
            var flag = member is IPropertySymbol ? RequiredProperty : RequiredField;
            return flag != null ? (bool)flag.GetValue(member) : HasAttribute(member, "System.Runtime.CompilerServices.RequiredMemberAttribute");
        }

        static bool HasAttribute(ISymbol symbol, string name) => symbol.GetAttributes().Any(a => a.AttributeClass?.ToDisplayString() == name);

        const string Collections = "global::System.Collections.Generic.";
        enum RootKind { Class, Struct, Sequence, Dictionary, Scalar }

        sealed class Root
        {
            internal Root(string type, RootKind kind) { Type = type; Kind = kind; }
            internal readonly string Type;
            internal readonly RootKind Kind;
            internal string ReadType;
            internal bool Readable = true;
            internal bool Writable = true;
            internal bool NullableAlias;
        }

        internal static string Generate(Compilation compilation, IEnumerable<JsonClass> classes,
            IEnumerable<JsonType> lists, IEnumerable<JsonType> arrays, IEnumerable<(JsonType, JsonType)> dictionaries,
            IEnumerable<JsonType> values, Func<string> loadTemplate)
        {
            var models = classes.ToDictionary(c => c.FullName);
            var cyclic = FindCyclicModels(models);
            bool ContainsCycle(JsonType type) => ReferencesAny(type, cyclic);

            var roots = new List<Root>();
            foreach (var c in models.Values.Where(c => c.CanFormatMvcRoot && !cyclic.Contains(c.FullName)))
                roots.Add(new Root("global::" + c.FullName, c.StructRef ? RootKind.Struct : RootKind.Class)
                { Readable = c.CanReadMvcRoot, NullableAlias = c.StructRef });
            foreach (var t in lists.Where(t => !ContainsCycle(t)))
                roots.Add(new Root($"{Collections}List<global::{t.FullName}>", RootKind.Sequence)
                { ReadType = $"{Collections}List<global::{t.FullNameWithNullableAnnotation}>" });
            foreach (var t in arrays.Where(t => !ContainsCycle(t)))
                roots.Add(new Root($"global::{t.FullName}[]", RootKind.Sequence)
                { ReadType = $"global::{t.FullNameWithNullableAnnotation}[]" });
            foreach (var (k, v) in dictionaries.Where(d => !ContainsCycle(d.Item1) && !ContainsCycle(d.Item2)))
                roots.Add(new Root($"{Collections}Dictionary<global::{k.FullName}, global::{v.FullName}>", RootKind.Dictionary));
            foreach (var t in values.Where(t => !t.IsRefLikeType && !models.ContainsKey(t.FullName) && !ContainsCycle(t)))
                roots.Add(new Root("global::" + t.FullName, RootKind.Scalar)
                {
                    NullableAlias = !t.CanBeNull,
                    // The converter's ToJson/ToJsonUtf8 for a Guid JsonValue root omits the closing quote
                    // (pre-existing GuidGenerator bug), so leave Guid and Guid? responses to the next formatter.
                    Writable = t.FullName.TrimEnd('?') != "System.Guid",
                });

            // Order: read-only, read-write, write-only. Readable indices are [0, ReadableCount) and writable
            // indices are [WritableStart, Count), so CanReadType and CanWriteType each need a single comparison.
            // Every root is readable or writable: only scalar roots (always readable) can be output-excluded.
            roots = roots.OrderBy(r => r.Writable).ThenBy(r => !r.Readable).ToList();
            var read = new StringBuilder();
            var write = new StringBuilder();
            for (int i = 0; i < roots.Count; i++)
            {
                var root = roots[i];
                if (root.Readable) AppendReadCase(read, root, i);
                if (!root.Writable) continue;
                write.AppendLine($"                case {i}:");
                write.AppendLine("                {");
                write.AppendLine($"                    var value = ({root.Type})obj;");
                string arg = root.Kind == RootKind.Struct ? "ref value" : "value";
                write.AppendLine($"                    if (utf8) Write(response, Converter.ToJsonUtf8({arg}));");
                write.AppendLine($"                    else Write(response, Converter.ToJson({arg}), encoding);");
                write.AppendLine("                    return;");
                write.AppendLine("                }");
            }

            return loadTemplate()
                .Replace("/*TypeIndex*/", EmitTypeIndex(compilation, roots))
                .Replace("/*ReadableCount*/", roots.Count(r => r.Readable).ToString())
                .Replace("/*WritableStart*/", roots.Count(r => !r.Writable).ToString())
                .Replace("/*ReadCases*/", read.ToString())
                .Replace("/*WriteCases*/", write.ToString());
        }

        internal static string LoadTemplate()
        {
            using var reader = new StreamReader(typeof(AspNetCoreFormatterGenerator).Assembly.GetManifestResourceStream("JsonSrcGen.AspNetCoreFormatters"));
            return reader.ReadToEnd();
        }

        // Visits every type in a finite type tree (the type and its nested generic/array arguments) without recursion.
        static IEnumerable<JsonType> Flatten(JsonType root)
        {
            var stack = new Stack<JsonType>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                var type = stack.Pop();
                yield return type;
                foreach (var argument in type.GenericArguments) stack.Push(argument);
            }
        }

        static bool ReferencesAny(JsonType type, HashSet<string> models) => Flatten(type).Any(t => models.Contains(t.FullName));

        // Returns the models that lie on, or can reach, a reference cycle, in linear time.
        // Reverse topological pruning (Kahn): repeatedly remove models with no remaining model dependencies
        // and decrement their dependents. Whatever is left cannot be fully ordered, i.e. it reaches a cycle.
        static HashSet<string> FindCyclicModels(Dictionary<string, JsonClass> models)
        {
            var remaining = new Dictionary<string, int>();                // unresolved dependency edges per model
            var dependents = new Dictionary<string, List<string>>();     // reverse edges: who references this model
            foreach (var name in models.Keys) dependents[name] = new List<string>();
            foreach (var model in models.Values)
            {
                int count = 0;
                foreach (var property in model.Properties)
                    foreach (var type in Flatten(property.Type))
                        if (models.ContainsKey(type.FullName))
                        {
                            count++; // Duplicate edges are counted on both sides, so they cancel out below.
                            dependents[type.FullName].Add(model.FullName);
                        }
                remaining[model.FullName] = count;
            }

            var leaves = new Queue<string>(remaining.Where(p => p.Value == 0).Select(p => p.Key));
            while (leaves.Count > 0)
                foreach (var dependent in dependents[leaves.Dequeue()])
                    if (--remaining[dependent] == 0) leaves.Enqueue(dependent);

            return new HashSet<string>(remaining.Where(p => p.Value > 0).Select(p => p.Key));
        }

        static void AppendReadCase(StringBuilder read, Root root, int index)
        {
            void Line(string code) => read.AppendLine("                    " + code);
            read.AppendLine($"                case {index}:");
            read.AppendLine("                {");
            if (root.Kind == RootKind.Class || root.Kind == RootKind.Struct)
            {
                bool isClass = root.Kind == RootKind.Class;
                Line(isClass ? "if (IsNull(json)) return null;" : $"if (modelType == typeof({root.Type}?) && IsNull(json)) return null;");
                // The input formatter has already trimmed JSON whitespace.
                Line("if (json.IsEmpty || json[0] != (byte)'{') throw new global::JsonSrcGen.InvalidJsonException(\"Expected a JSON object.\");");
                Line($"var value = {(isClass ? $"new {root.Type}()" : $"default({root.Type})")};");
                Line($"EnsureEnd(Converter.FromJson({(isClass ? "" : "ref ")}value, json));");
                Line("return value;");
            }
            else
            {
                if (root.Kind == RootKind.Scalar)
                {
                    Line("var reader = new global::System.Text.Json.Utf8JsonReader(json);");
                    Line("if (!reader.Read()) throw new global::System.FormatException(\"Expected a JSON value.\");");
                    Line("EnsureEnd(json.Slice((int)reader.BytesConsumed));");
                    Line("if (reader.TokenType == global::System.Text.Json.JsonTokenType.Null && (!modelType.IsValueType || global::System.Nullable.GetUnderlyingType(modelType) != null)) return null;");
                    Line($"if (!({ScalarPredicate(root.Type)})) throw new global::System.FormatException(\"Expected a JSON value compatible with {root.Type.Substring("global::".Length)}.\");");
                }
                else
                {
                    Line("if (IsNull(json)) return null;");
                    Line(root.Kind == RootKind.Dictionary ? "CheckDelimiters(json, (byte)'{', (byte)'}');" : "CheckDelimiters(json, (byte)'[', (byte)']');");
                }
                Line($"return Converter.FromJson(default({root.ReadType ?? root.Type}), json);");
            }
            read.AppendLine("                }");
        }

        static string ScalarPredicate(string type)
        {
            const string token = "global::System.Text.Json.JsonTokenType.";
            switch (type.TrimEnd('?'))
            {
                case "global::System.Boolean": return $"reader.TokenType == {token}True || reader.TokenType == {token}False";
                case "global::System.Char": return $"reader.TokenType == {token}String && reader.GetString()?.Length == 1";
                case "global::System.String": case "global::System.DateTime": case "global::System.DateTimeOffset": case "global::System.Guid":
                    return $"reader.TokenType == {token}String";
                case "global::System.Byte": case "global::System.Int16": case "global::System.UInt16": case "global::System.Int32":
                case "global::System.UInt32": case "global::System.Int64": case "global::System.UInt64": case "global::System.Decimal":
                    // TryGetDecimal fails for values outside decimal's range, so a decimal root is always finite.
                    return $"reader.TokenType == {token}Number && reader.TryGet{type.Substring("global::System.".Length).TrimEnd('?')}(out _)";
                case "global::System.Single": case "global::System.Double":
                    // Reject numbers that overflow to infinity (for example 1e999) instead of binding a non-finite value.
                    string name = type.Substring("global::System.".Length).TrimEnd('?');
                    string clr = name == "Single" ? "float" : "double";
                    return $"reader.TokenType == {token}Number && reader.TryGet{name}(out {clr} number) && {clr}.IsFinite(number)";
                default: // A custom scalar converter chooses its own primitive representation.
                    return $"reader.TokenType == {token}String || reader.TokenType == {token}Number || reader.TokenType == {token}True || reader.TokenType == {token}False";
            }
        }

        static string EmitTypeIndex(Compilation compilation, List<Root> roots)
        {
            // Measured crossover: if-chain beats FrozenDictionary up to ~16 roots; see Benchmarks.AspNetCore/README.md.
            const int LinearSearchThreshold = 16;
            var indices = roots.Select((root, index) => (root, index)).ToDictionary(p => p.root.Type, p => p.index);
            for (int i = 0; i < roots.Count; i++)
                if (roots[i].NullableAlias && !indices.ContainsKey(roots[i].Type + "?")) indices.Add(roots[i].Type + "?", i);

            var code = new StringBuilder();
            if (roots.Count <= LinearSearchThreshold)
            {
                code.AppendLine("        internal static int GetTypeIndex(global::System.Type? type)");
                code.AppendLine("        {");
                foreach (var entry in indices)
                    code.AppendLine($"            if (type == typeof({entry.Key})) return {entry.Value};");
                code.AppendLine("            return -1;");
                code.AppendLine("        }");
            }
            else
            {
                bool frozen = compilation.GetTypeByMetadataName("System.Collections.Frozen.FrozenDictionary`2") != null;
                string dictionary = Collections + "Dictionary<global::System.Type, int>";
                string table = "global::System.Collections.Frozen.FrozenDictionary";
                code.AppendLine($"        static readonly {(frozen ? table + "<global::System.Type, int>" : dictionary)} Indices =");
                if (frozen) code.AppendLine($"            {table}.ToFrozenDictionary(");
                code.AppendLine($"            new {dictionary}");
                code.AppendLine("            {");
                foreach (var entry in indices)
                    code.AppendLine($"                [typeof({entry.Key})] = {entry.Value},");
                code.AppendLine(frozen ? "            });" : "            };");
                code.AppendLine("        internal static int GetTypeIndex(global::System.Type? type) => type != null && Indices.TryGetValue(type, out var i) ? i : -1;");
            }
            return code.ToString();
        }
    }
}