using System.Collections.Generic;
using JsonSrcGen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

[assembly: JsonList(typeof(AspNetCoreTests.Item))]
[assembly: JsonList(typeof(AspNetCoreTests.Node))]
[assembly: JsonArray(typeof(AspNetCoreTests.Item))]
[assembly: JsonDictionary(typeof(string), typeof(AspNetCoreTests.Item))]
[assembly: JsonValue(typeof(int))]
[assembly: JsonValue(typeof(string))]

namespace AspNetCoreTests
{
    [Json]
    public class Item
    {
        public int Id { get; set; }

        [JsonName("full_name")]
        public string Name { get; set; } = "";
    }

    [Json]
    public class ThrowingItem
    {
        public int Value
        {
            get => 0;
            set => throw new System.InvalidOperationException("Application setter failed.");
        }
    }

    [Json]
    public class Outer
    {
        [JsonName("the_inner")]
        public Item Inner { get; set; } = new Item();

        public List<Item> Items { get; set; } = new List<Item>();
    }

    [Json]
    public struct PointStruct
    {
        public int X { get; set; }

        [JsonName("why")]
        public int Y { get; set; }
    }

    // An explicit parameterless constructor (C# 10+) must run when MVC binds the struct; default(T) would skip it.
    [Json]
    public struct CtorStruct
    {
        public CtorStruct()
        {
            Marker = 42;
        }

        public int Marker { get; set; }

        public int Value { get; set; }
    }

    // Ref structs cannot be MVC model types; the generator must tolerate them and the formatter must ignore them.
    [Json]
    public readonly ref struct RefPoint
    {
        public int X { get; }

        public RefPoint(int x)
        {
            X = x;
        }
    }

    [Json]
    public readonly struct ReadonlyPoint
    {
        public int X { get; }

        [JsonName("why")]
        public int Y { get; }

        public ReadonlyPoint(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    // Only a private constructor: formatter must not claim it for reading.
    [Json]
    public class PrivateCtorItem
    {
        PrivateCtorItem()
        {
        }

        public static PrivateCtorItem Create(string value) => new PrivateCtorItem { Value = value };

        [JsonName("val")]
        public string Value { get; set; } = "";
    }

    // Not marked [Json]: must be handled by the default System.Text.Json formatter.
    public class Unknown
    {
        public string Title { get; set; } = "";
        public int Count { get; set; }
    }


    [Json]
    public class Node
    {
        public Node? Child { get; set; }

        [JsonName("node_label")]
        public string? Label { get; set; }
    }

    // Cycle through a list.
    [Json]
    public class Tree
    {
        public List<Tree>? Children { get; set; }

        [JsonName("tree_label")]
        public string? Label { get; set; }
    }

    [Json]
    public class MutualLeft
    {
        public MutualRight? Right { get; set; }
    }

    [Json]
    public class MutualRight
    {
        public MutualLeft? Left { get; set; }
    }

    [Json]
    public class ReachesMutualCycle
    {
        public MutualLeft? Start { get; set; }
    }

    [Json]
    public class Animal
    {
        [JsonName("animal_name")]
        public string Name { get; set; } = "";
    }

    [Json]
    public class Dog : Animal
    {
        [JsonName("dog_breed")]
        public string Breed { get; set; } = "";
    }

    // Not [Json] and not a root: responses declared as Animal must fall through to System.Text.Json.
    public class Cat : Animal
    {
        public int Lives { get; set; }
    }

    // Abstract: output only. The JsonName proves the generated writer ran.
    [Json]
    public abstract class AbstractShape
    {
        [JsonName("shape_sides")]
        public int Sides { get; set; }
    }

    public sealed class Square : AbstractShape
    {
        public Square() { Sides = 4; }
    }

    // No accessible parameterless constructor: output only.
    [Json]
    public class ParameterCtorItem
    {
        public ParameterCtorItem(int value) { Value = value; }

        [JsonName("pc_value")]
        public int Value { get; set; }
    }

    [Json]
    public class RequiredItem
    {
        [JsonName("wire_value")]
        public required int Value { get; set; }
    }

    [Json]
    public class InitializedRequiredItem
    {
        [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
        public InitializedRequiredItem() { Value = 1; }

        [JsonName("wire_value")]
        public required int Value { get; set; }
    }

    [Json]
    public class ObsoleteCtorItem
    {
        [System.Obsolete("For reflection only.", true)]
        public ObsoleteCtorItem() { }

        [JsonName("wire_value")]
        public int Value { get; set; }
    }

    // Keep this project's MVC root count above 16 to exercise FrozenDictionary dispatch.
    [Json] public class Root00 { public int V { get; set; } }
    [Json] public class Root01 { public int V { get; set; } }
    [Json] public class Root02 { public int V { get; set; } }
    [Json] public class Root03 { public int V { get; set; } }
    [Json] public class Root04 { public int V { get; set; } }
    [Json] public class Root05 { public int V { get; set; } }
    [Json] public class Root06 { public int V { get; set; } }
    [Json] public class Root07 { public int V { get; set; } }
    [Json] public class Root08 { public int V { get; set; } }

    [Json]
    public class Root09
    {
        [JsonName("root_value")]
        public int V { get; set; }
    }

    [ApiController]
    [Route("api")]
    public class EchoController : ControllerBase
    {
        [HttpPost("required")] public RequiredItem EchoRequired(RequiredItem value) => value;
        [HttpPost("initialized-required")] public InitializedRequiredItem EchoInitializedRequired(InitializedRequiredItem value) => value;
        [HttpPost("obsolete-ctor")] public ObsoleteCtorItem EchoObsoleteCtor(ObsoleteCtorItem value) => value;
        [HttpPost("root")] public Root01 EchoRoot(Root01 value) => value;
        [HttpPost("root09")] public Root09 EchoRoot09(Root09 value) => value;
        [HttpPost("item")] public Item EchoItem(Item value) => value;
        [HttpPost("outer")] public Outer EchoOuter(Outer value) => value;
        [HttpPost("struct")] public PointStruct EchoStruct(PointStruct value) => value;
        [HttpPost("ctor-struct")] public CtorStruct EchoCtorStruct(CtorStruct value) => value;
        [HttpPost("list")] public List<Item> EchoList(List<Item> value) => value;
        [HttpPost("array")] public Item[] EchoArray(Item[] value) => value;
        [HttpPost("dict")] public Dictionary<string, Item> EchoDict(Dictionary<string, Item> value) => value;
        [HttpPost("value")] public int EchoValue([FromBody] int value) => value;
        [HttpPost("node")] public Node EchoNode(Node value) => value;
        [HttpPost("node-list")] public List<Node> EchoNodeList([FromBody] List<Node> value) => value;
        [HttpPost("tree")] public Tree EchoTree(Tree value) => value;

        [HttpPost("nullable-struct")] public PointStruct? EchoNullableStruct([FromBody] PointStruct? value) => value;

        [HttpPost("nullable-struct-check")]
        public ContentResult NullableStructCheck([FromBody] PointStruct? value) =>
            Content(value.HasValue ? "x=" + value.Value.X : "null");

        [HttpGet("nullable-struct-null")] public PointStruct? NullableStructNull() => null;
        [HttpGet("nullable-struct-set")] public PointStruct? NullableStructSet() => new PointStruct { X = 5, Y = 6 };

        [HttpGet("object-item")] public object GetObjectItem() => new Item { Id = 1, Name = "obj" };
        [HttpGet("text")] public string Text() => "hello";
        [HttpGet("abstract")] public AbstractShape GetAbstract() => new Square();
        [HttpGet("param-ctor")] public ParameterCtorItem GetParamCtor() => new ParameterCtorItem(11);

        // Declared base, runtime derived [Json] type.
        [HttpGet("animal")] public Animal GetAnimal() => new Dog { Name = "rex", Breed = "lab" };

        // Declared base, runtime derived type that is not a JsonSrcGen root.
        [HttpGet("unregistered-derived")] public ActionResult<Animal> GetUnregisteredDerived() => new Cat { Name = "tom", Lives = 9 };

        [HttpGet("unregistered-derived-object-result")]
        public ObjectResult GetUnregisteredDerivedObjectResult() => new ObjectResult(new Cat { Name = "tom", Lives = 9 }) { DeclaredType = typeof(Animal) };

        [HttpPost("empty-allow")]
        public ContentResult EmptyAllow([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] Item? value) =>
            Content(value == null ? "null" : "set");

#nullable disable
        [HttpPost("oblivious-item")]
        public ContentResult ObliviousItem([FromBody] Item value) =>
            Content(value == null ? "null" : "set");

        [HttpPost("empty-disallow")]
        public ContentResult EmptyDisallow([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Disallow)] Item value) =>
            Content(value == null ? "null" : "set");
#nullable restore

        [HttpPost("unknown")] public Unknown EchoUnknown(Unknown value) => value;

        [HttpPost("null-check")]
        public ContentResult NullCheck(Item? value) => Content(value == null ? "null" : "set");

        // Known type in, unknown type out and vice versa.
        [HttpPost("known-to-unknown")]
        public Unknown KnownToUnknown(Item value) => new Unknown { Title = value.Name, Count = value.Id };

        [HttpPost("unknown-to-known")]
        public Item UnknownToKnown(Unknown value) => new Item { Id = value.Count, Name = value.Title };

        [HttpGet("readonly-struct")] public ReadonlyPoint GetReadonlyStruct() => new ReadonlyPoint(1, 2);

        [HttpGet("null-item")]
        public ObjectResult NullItem() => new ObjectResult(null) { DeclaredType = typeof(Item) };

        [HttpGet("private-ctor")]
        public PrivateCtorItem GetPrivateCtor() => PrivateCtorItem.Create("abc");

        [HttpGet("big")]
        public List<Item> Big(int count)
        {
            var list = new List<Item>();
            for (int i = 0; i < count; i++) list.Add(new Item { Id = i, Name = "name" + i });
            return list;
        }
    }
}
