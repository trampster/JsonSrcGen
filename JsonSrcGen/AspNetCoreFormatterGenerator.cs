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

        // default(T) skips an explicit parameterless struct constructor (C# 10+). Use new T() only when such a constructor
        // exists and is usable; otherwise new T() is identical to default(T) or would not compile.
        static bool HasExplicitAccessibleConstructor(Compilation compilation, string fullName)
        {
            INamedTypeSymbol type = null;
            for (string name = fullName; type == null; )
            {
                type = compilation.GetTypeByMetadataName(name);
                int dot = name.LastIndexOf('.');
                if (type != null || dot < 0) break;
                name = name.Substring(0, dot) + "+" + name.Substring(dot + 1); // nested types use '+'
            }
            return type != null && type.IsValueType &&
                type.InstanceConstructors.Any(c => c.Parameters.Length == 0 && !c.IsImplicitlyDeclared) &&
                CanConstruct(type, compilation);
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
            internal bool UseNew; // struct with an accessible explicit parameterless constructor
        }

        internal static string Generate(Compilation compilation, IEnumerable<JsonClass> classes,
            IEnumerable<JsonType> lists, IEnumerable<JsonType> arrays, IEnumerable<(JsonType, JsonType)> dictionaries,
            IEnumerable<JsonType> values, Func<string> loadTemplate)
        {
            var models = classes.ToDictionary(c => c.FullName);
            var dependents = FindDependents(models);
            var cyclic = FindCyclicModels(models, dependents);
            bool ContainsCycle(JsonType type) => ReferencesAny(type, cyclic);

            // The converter's Dictionary writer does not escape keys (pre-existing DictionaryGenerator bug), so a key
            // containing a quote produces invalid JSON or injects properties. Leave every response that can contain a
            // Dictionary, directly or through nested models and generic arguments, to the next formatter.
            var withDictionary = FindModelsReaching(models, dependents, IsDictionary);
            bool ContainsDictionary(JsonType type) => Flatten(type).Any(t => IsDictionary(t) || withDictionary.Contains(t.FullName));

            var roots = new List<Root>();
            foreach (var c in models.Values.Where(c => c.CanFormatMvcRoot && !cyclic.Contains(c.FullName)))
                roots.Add(new Root("global::" + c.FullName, c.StructRef ? RootKind.Struct : RootKind.Class)
                { Readable = c.CanReadMvcRoot, Writable = !withDictionary.Contains(c.FullName), NullableAlias = c.StructRef,
                  UseNew = c.StructRef && HasExplicitAccessibleConstructor(compilation, c.FullName) });
            foreach (var t in lists.Where(t => !ContainsCycle(t)))
                roots.Add(new Root($"{Collections}List<global::{t.FullName}>", RootKind.Sequence)
                { ReadType = $"{Collections}List<global::{t.FullNameWithNullableAnnotation}>", Writable = !ContainsDictionary(t) });
            foreach (var t in arrays.Where(t => !ContainsCycle(t)))
                roots.Add(new Root($"global::{t.FullName}[]", RootKind.Sequence)
                { ReadType = $"global::{t.FullNameWithNullableAnnotation}[]", Writable = !ContainsDictionary(t) });
            foreach (var (k, v) in dictionaries.Where(d => !ContainsCycle(d.Item1) && !ContainsCycle(d.Item2)))
                roots.Add(new Root($"{Collections}Dictionary<global::{k.FullName}, global::{v.FullName}>", RootKind.Dictionary) { Writable = false });
            foreach (var t in values.Where(t => !t.IsRefLikeType && !models.ContainsKey(t.FullName) && !ContainsCycle(t)))
                roots.Add(new Root("global::" + t.FullName, RootKind.Scalar)
                {
                    NullableAlias = !t.CanBeNull,
                    // The converter's ToJson/ToJsonUtf8 for a Guid JsonValue root omits the closing quote
                    // (pre-existing GuidGenerator bug), so leave Guid and Guid? responses to the next formatter.
                    Writable = t.FullName.TrimEnd('?') != "System.Guid" && !ContainsDictionary(t),
                });

            // A root that is neither readable nor writable (an output-only model that contains a Dictionary) is left to
            // the other formatters entirely and needs no index.
            roots.RemoveAll(r => !r.Readable && !r.Writable);

            // Order: read-only, read-write, write-only. Readable indices are [0, ReadableCount) and writable
            // indices are [WritableStart, Count), so CanReadType and CanWriteType each need a single comparison.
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
                // Other encodings transcode the UTF-8 output; the UTF-16 JsonStringBuilder (ToJson) is not used.
                write.AppendLine($"                    else Write(response, Converter.ToJsonUtf8({arg}), encoding);");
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

        // The DictionaryGenerator handles every type whose generator id is "Dictionary" (a [Json] class named
        // Dictionary has a namespace-qualified id). A custom converter registered for that id is treated the same way.
        static bool IsDictionary(JsonType type) => type.GeneratorId == "Dictionary";

        // Reverse edges of the model reference graph: for each model, the models whose properties reference it
        // (directly or through generic and array arguments), once per reference.
        static Dictionary<string, List<string>> FindDependents(Dictionary<string, JsonClass> models)
        {
            var dependents = new Dictionary<string, List<string>>();
            foreach (var name in models.Keys) dependents[name] = new List<string>();
            foreach (var model in models.Values)
                foreach (var property in model.Properties)
                    foreach (var type in Flatten(property.Type))
                        if (models.ContainsKey(type.FullName)) dependents[type.FullName].Add(model.FullName);
            return dependents;
        }

        // Returns the models whose property type graph contains a type matching the predicate, directly or through
        // other models, in linear time: seed the models that contain a match, then walk the reverse edges.
        static HashSet<string> FindModelsReaching(Dictionary<string, JsonClass> models, Dictionary<string, List<string>> dependents, Func<JsonType, bool> predicate)
        {
            var found = new HashSet<string>(models.Values
                .Where(m => m.Properties.Any(p => Flatten(p.Type).Any(predicate)))
                .Select(m => m.FullName));
            var pending = new Queue<string>(found);
            while (pending.Count > 0)
                foreach (var dependent in dependents[pending.Dequeue()])
                    if (found.Add(dependent)) pending.Enqueue(dependent);
            return found;
        }

        // Returns the models that lie on, or can reach, a reference cycle, in linear time.
        // Reverse topological pruning (Kahn): repeatedly remove models with no remaining model dependencies
        // and decrement their dependents. Whatever is left cannot be fully ordered, i.e. it reaches a cycle.
        static HashSet<string> FindCyclicModels(Dictionary<string, JsonClass> models, Dictionary<string, List<string>> dependents)
        {
            var remaining = models.Keys.ToDictionary(name => name, name => 0); // unresolved dependency edges per model
            foreach (var edges in dependents.Values)
                foreach (var dependent in edges)
                    remaining[dependent]++; // Duplicate edges are counted on both sides, so they cancel out below.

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
                Line($"var value = {(isClass ? $"new {root.Type}()" : $"{(root.UseNew ? $"new {root.Type}()" : $"default({root.Type})")}")};");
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
                    // Reader accessors such as GetString throw InvalidOperationException for invalid UTF-8; that is a parse error too.
                    Line("bool compatible;");
                    Line($"try {{ compatible = {ScalarPredicate(root.Type)}; }}");
                    Line("catch (global::System.InvalidOperationException) { compatible = false; }");
                    Line($"if (!compatible) throw new global::System.FormatException(\"Expected a JSON value compatible with {root.Type.Substring("global::".Length)}.\");");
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
            // Measured: an if-chain beats a dictionary up to ~16 comparisons (see Benchmarks.AspNetCore/README.md). Above that the
            // choice is immaterial (a few ns per lookup): TypeDispatchN32 shows FrozenDictionary about equal to Dictionary, and
            // ConcurrentDictionary faster on a miss. FrozenDictionary is kept where available; it is not a measured win.
            // The threshold counts if-chain entries (roots plus their T? aliases), not roots.
            const int LinearSearchThreshold = 16;
            var indices = roots.Select((root, index) => (root, index)).ToDictionary(p => p.root.Type, p => p.index);
            for (int i = 0; i < roots.Count; i++)
                if (roots[i].NullableAlias && !indices.ContainsKey(roots[i].Type + "?")) indices.Add(roots[i].Type + "?", i);

            var code = new StringBuilder();
            if (indices.Count <= LinearSearchThreshold)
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