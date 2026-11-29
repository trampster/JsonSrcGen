# ![alt text](https://github.com/trampster/JsonSrcGen/blob/master/JsonSrcGen/icon.png "JsonSrcGen Logo") JsonSrcGen
Json library that uses .NET 5 c# Source Generators

Note: Requires the .NET 5 to run.

## ASP.NET Core

To use JsonSrcGen for MVC controller request and response bodies, reference JsonSrcGen in the project that defines your JSON types and references ASP.NET Core MVC. The generated input and output formatter types and the `AddJsonSrcGen` extension are internal to that assembly. If the MVC app and JSON types are in the same project, register the formatters at startup:

```csharp
using JsonSrcGen;

services.AddControllers().AddJsonSrcGen();
```

If your JSON types are in a separate library, expose a public wrapper in that library and call it from the app, for example `services.AddControllers().AddMyLibraryJson()`:

```csharp
using JsonSrcGen;
using Microsoft.Extensions.DependencyInjection;

public static class MyLibraryMvcExtensions
{
    public static IMvcBuilder AddMyLibraryJson(this IMvcBuilder builder)
        => builder.AddJsonSrcGen();
}
```

To disable formatter generation without disabling the converter, set the following property in the project that references MVC:

```xml
<PropertyGroup>
  <JsonSrcGenAspNetCore>false</JsonSrcGenAspNetCore>
</PropertyGroup>
```

The NuGet package exposes this property to the compiler. If you reference the generator via a `ProjectReference`, add `<CompilerVisibleProperty Include="JsonSrcGenAspNetCore" />` in an `ItemGroup` in that project yourself.

`AddJsonSrcGen` adds each generated formatter once. It inserts it before the first existing input or output formatter, respectively, that lists `application/json`, or appends it if none does. This works with `AddNewtonsoftJson()` and XML formatters; register those first to establish their order. Repeated `AddJsonSrcGen(configure)` calls apply the callbacks in order to the same options instance. MVC’s default handling of `string` responses as `text/plain` and `null` responses as HTTP 204 No Content is unchanged. Registration also works with `AddMvcCore()`. It does not change Minimal API endpoints, which use System.Text.Json rather than MVC formatters.

### Supported MVC root types

The formatters use generated converters for known root types: `[Json]` classes and structs, and roots declared with `JsonList`, `JsonArray`, `JsonDictionary`, or `JsonValue`. A `Nullable<T>` root (`T?`) maps to the entry for its underlying type when `T` is a known struct. Readonly structs and abstract classes are output-only. For a concrete class to accept input, it needs an accessible parameterless constructor that is not marked `[Obsolete]`. A class with any `required` property or field (including inherited members) is also output-only unless that constructor has `[SetsRequiredMembers]`. `ref struct` types are excluded.

MVC uses System.Text.Json by default for both input and output when a root contains a recursive model. This includes indirect cycles between models and roots such as `List<Node>` when `Node` has a `Node` property. The generated converter’s nested-object parsing is not depth-safe for untrusted input: even a shallow JSON document can exhaust the call stack. This is also a known limitation of using the converter directly. Do not call its `FromJson` methods on untrusted input for recursive models; use System.Text.Json instead.

For output, the formatter prefers a known runtime type over the declared type. Types it cannot handle, such as MVC’s `ProblemDetails`, fall through to your existing formatters (normally System.Text.Json). The output formatter reuses a thread-static builder that retains enough buffer capacity for the largest response it has serialized on that thread. The formatter does not set `Content-Length`.

In a file that imports both `using JsonSrcGen;` and `using System.Text.Json.Serialization;`, `[Json]` is ambiguous (CS0104) with `System.Text.Json.Serialization.JsonAttribute`; use `[JsonSrcGen.Json]` or an alias.

### Request validation

Both generated formatters have a parameterless constructor and a constructor that accepts the internal `JsonSrcGenFormatterOptions` type. The options control request parsing. To set these options through `AddJsonSrcGen` (or from inside a library wrapper), pass an optional configuration callback:

```csharp
services.AddControllers().AddJsonSrcGen(options =>
{
    options.MaxDepth = 32;
    options.ValidateJson = true;
});
```

- `ValidateJson` defaults to `false`. Set it to `true` to have `Utf8JsonReader` check that the full body contains exactly one syntactically valid JSON value. This checks JSON grammar, not whether the body conforms to a model or schema.
- `MaxDepth` sets the nesting limit for that validation pass only. It defaults to `64` and must be positive. It does not configure System.Text.Json’s MVC formatters.

With `ValidateJson` off, the checks depend on the root type:

- Primitive `JsonValue` roots require one primitive token compatible with the declared type, followed only by whitespace.
- Container roots check for the expected opening and closing delimiters at the first and last non-whitespace positions, or for the literal `null`. That check does not validate the entire grammar or reject all trailing values: a trailing value that ends with the same closing delimiter can pass.
- `[Json]` classes and structs check that only whitespace remains after the converter reads the value. This does not validate the interior; for example, a model with an integer `Id` property may accept `{"Id":notanumber}`.

The input formatter parses one contiguous buffer per request body. A complete, single-segment read is parsed in place; otherwise the formatter rents a buffer and grows it with the bytes received, not the declared `Content-Length`. UTF-16 input uses additional pooled buffers for transcoding. Set Kestrel’s `MaxRequestBodySize` to an appropriate limit for your endpoints and expected concurrency.

Parse errors become MVC model errors with the message “The JSON request body is invalid.” With `[ApiController]`, invalid model state produces HTTP 400 by default. The response does not echo the converter exception or request text. Internally, the existing converter can construct an `InvalidJsonException` message from the remaining body, so an invalid request can still allocate O(body size) for that message.


# Supported Types

**Classes**
Class serializers can be generated by defining a Json attribute on the class
```csharp
[Json]
public class MyType
{
    [JsonName("my_name")]
    public string MyProperty {get;set}

    [JsonIgnore]
    public string IgnoredProperty {get;set;}
}

var converter = new JsonConverter();

ReadOnlySpan<char> json = convert.ToJson(new MyType(){MyProperty = "Some value"});

var myType = new MyType();
convert.FromJson("{\"MyProperty\:\"Some value\"}", myType);
```
Properties with the following types are supported:

Integer Types | Others
------|--------
int | float?
int? | double
uint | double?
uint? | boolean
ushort | boolean?
ushort? | string 
short | DateTime
short? | DateTime?
byte | DateTimeOffset
byte? | DateTimeOffset?
long | Guid
long? | Arrays
float | List<T>
    
**Arrays**

Arrays are generated by defining a JsonArray attribute at the assembly level.

```csharp
[assembly: JsonArray(typeof(bool))]
```

**List**

Lists are generated by defining a JsonList attribute at the assembly level.

```csharp
[assembly: JsonList(typeof(bool))]
```

**Dictionary**

Dictionaries are generated by defining a JsonList attribute at the assembly level. Only Dictionaries with string keys are supported currently.

```csharp
[assembly: JsonDictionary(typeof(string), typeof(int))]
```

**Values**

Simple json values are generated by defining a JsonValue attribute at the assembly level.

```csharp
[assembly: JsonValue(typeof(int))]
```

**Custom Converters**

You can customize the conversion for specific types by providing your own converter. You must implement ICustomConverter<T> and
put the CustomConverter attribute on your class.

```csharp
[CustomConverter(typeof(int))]
public class CustomCaseStringConverter : ICustomConverter<int>
{
    public void ToJson(IJsonBuilder builder, int value)
    {
        // Write your json to the builder here
    }

    public ReadOnlySpan<char> FromJson(ReadOnlySpan<char> json, ref int value)
    {
        // Read the Json from the json span here
    }
}
```

**Leave out null properties**

You can instruct JsonSrcGen to skip serializing null property values by adding the following attribute:

```csharp
[JsonIgnoreNull]
public class MyJsonType
{
    int? MyProperty {get;set;}
}
```

**Set Property to default if missing**

By default JsonSrcGen doesn't set properties to there default value if they are missing in the JSON. If you always give FromJson a new instance this isn't a problem. However if you reused objects (which is a big performance boost) then the property wont get set unless present in the Json. If you want JsonSrcGen to set missing properties to default then you can specify this using the JsonOptionalAttribute

```csharp
public class MyJsonType
{
    [JsonOptional]
    string MyProperty{get;set;}
}
```

**UTF8 Support**

JsonSrcGen supports UTF8 via ReadOnlySpan<byte>.

To Json looks is the same as string ToJson byte with Utf8 at the end of the name

```csharp
ReadOnlySpan<byte> json = convert.ToJsonUtf8(new MyType(){MyProperty = "Some value"});
```

From Json is even easier as the method name is the same as string FromJson but takes a ReadOnlySpan<byte> instead of ReadOnlySpan<char>

```
ReadOnlySpan<byte> utf8Json = Encoding.Utf8.GetBytes("{\"MyProperty\:\"Some value\"}");
convert.FromJson(utf8Json, myType);
```

**Nuget Packages**

JsonSrcGen is available as a nuget package:
https://www.nuget.org/packages/JsonSrcGen/
