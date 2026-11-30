# ![alt text](https://github.com/trampster/JsonSrcGen/blob/master/JsonSrcGen/icon.png "JsonSrcGen Logo") JsonSrcGen
Json library that uses .NET 5 c# Source Generators

Note: Requires the .NET 5 to run.

## ASP.NET Core

To use JsonSrcGen for MVC controller request and response bodies, reference JsonSrcGen in the project that defines your JSON types and references ASP.NET Core MVC 5.0 or later. The generated input and output formatter types and the `AddJsonSrcGen` extension are internal to that assembly. If the MVC app and JSON types are in the same project, register the formatters at startup:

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

Each assembly that references JsonSrcGen gets its own copy of the generated types. When one such assembly references another, the compiler reports warning CS0436 (a type conflicts with an imported type) for the duplicated public types, the generated `JsonConverter` and attributes; this is pre-existing. If the referenced assembly also grants `InternalsVisibleTo` and both reference MVC, the warning now also covers the internal formatter types (`JsonSrcGenInputFormatter`, `JsonSrcGenOutputFormatter`, `JsonSrcGenFormatterOptions`, the `AddJsonSrcGen` extension class and their dispatch helper). Each assembly uses its own copy, so the warning is benign; suppress it with `<NoWarn>$(NoWarn);CS0436</NoWarn>` or avoid `InternalsVisibleTo` between such assemblies.

To disable formatter generation without disabling the converter, set the following property in the project that references MVC:

```xml
<PropertyGroup>
  <JsonSrcGenAspNetCore>false</JsonSrcGenAspNetCore>
</PropertyGroup>
```

The NuGet package exposes this property to the compiler. If you reference the generator via a `ProjectReference`, add `<CompilerVisibleProperty Include="JsonSrcGenAspNetCore" />` in an `ItemGroup` in that project yourself.

`AddJsonSrcGen` adds each generated formatter once. In each formatter list (input and output), it inserts the generated formatter before the first existing formatter that lists `application/json`, including user-provided formatters, or appends it if none does. Register other formatters, including those from `AddNewtonsoftJson()` and XML formatters, first to establish their order. Repeated `AddJsonSrcGen(configure)` calls apply the callbacks in order to the same options instance. MVC’s default handling of `string` responses as `text/plain` and `null` responses as HTTP 204 No Content is unchanged. Registration also works with `AddMvcCore()`. It does not change Minimal API endpoints, which use System.Text.Json rather than MVC formatters.

### Security limitation: unknown properties

> **Do not use the JsonSrcGen formatters for untrusted input on models with security-sensitive properties (for example `Role`, `IsAdmin`, `OwnerId`, prices) until this is fixed.**

When the converter skips a property that the model does not declare, it can misread where that property's value ends if the value contains an array (a comma inside `[...]`) or a string with an escaped quote (`\"`). The bytes that follow are then read as property names. A crafted but valid JSON body can therefore set properties it never names, or lose data:

- `{"Name":"bob","tags":[0,"Role"],"x":"admin"}` binds `Role` to `"admin"` (System.Text.Json leaves `Role` null).
- `{"Name":"root","children":[{"Name":"a"},{"Name":"b"}]}` makes the converter read `Name` as `"b"`; through MVC the formatter then sees leftover content and returns HTTP 400 for this valid body.
- `{"Name":"bob","note":"\"","Role":"admin"}` loses `Role`.
- `{"Name":"bob","x\":0,\"Role":"admin"}` binds `Role` to `"admin"`. This is a separate flaw: the object loop reads property **names** with `ReadToQuote`, which is not escape-aware, so the escaped quotes inside the unknown name `x":0,"Role` end the name early and the rest is read as a `Role` property. System.Text.Json sees one unknown property named `x":0,"Role`, so `Role` stays null. The value is a plain string, so it does not depend on skipping arrays or escaped quotes in values.

This affects all JsonSrcGen deserialization (`JsonConverter.FromJson` with string or UTF-8 input), not only MVC. `ValidateJson` does **not** mitigate it, because these bodies are valid JSON. Do not assume that unknown scalar or simple string values are always safe: the escaped-quote property-name case above needs no array or complex value.

Both cases, the skipping of unknown *values* and escape-aware reading of property *names*, are fixed in a separate pull request, [#77](https://github.com/trampster/JsonSrcGen/pull/77). It changes the converter's parsing code, so it is measured and reviewed on its own against the no-regression rule. Keep this warning until #77 is merged and released; until then use System.Text.Json for such models.

### Security limitation: dictionary keys are not escaped on output

> **The converter writes `Dictionary` keys without JSON escaping. Do not call `JsonConverter.ToJson` or `ToJsonUtf8` directly on a dictionary, or on a model that contains one, when any key can come from untrusted input.**

This is a pre-existing converter bug, not introduced by the formatters: a key containing `"` or `\` produces invalid JSON, a control character is written raw, and a key such as `x":0,"admin":true,"y` injects properties into the output (`{"x":0,"admin":true,"y":1}`). It affects every direct `ToJson`/`ToJsonUtf8` caller.

Through MVC, every root that can contain a `Dictionary` is therefore **input-only** until the generator escapes keys: `JsonDictionary` roots, `[Json]` classes and structs with a `Dictionary` property, and any root that reaches one through nested models, `List`/array/`Nullable` element types or dictionary values (for example `List<T>` where `T` has a `Dictionary` property). Requests for these types are read by JsonSrcGen; responses fall through to your other formatters (normally System.Text.Json), so they use System.Text.Json's naming (camelCase, no `[JsonName]`). Reading keys is not affected.

### Supported MVC root types

The formatters use generated converters for known root types: `[Json]` classes and structs, and roots declared with `JsonList`, `JsonArray`, `JsonDictionary`, or `JsonValue`. A `Nullable<T>` root (`T?`) maps to the entry for its underlying type when `T` is a known struct. Readonly structs and abstract classes are output-only. `Guid` and `Guid?` roots declared with `JsonValue` are input-only: their responses fall through to your other formatters (see [Known differences](#known-differences-from-systemtextjson)). Roots that can contain a `Dictionary` are also input-only (see [dictionary keys](#security-limitation-dictionary-keys-are-not-escaped-on-output)). For a concrete class to accept input, it needs an accessible parameterless constructor that is not marked `[Obsolete]`. A class with any `required` property or field (including inherited members) is also output-only unless that constructor has `[SetsRequiredMembers]`. `ref struct` types are excluded.

MVC uses System.Text.Json by default for both input and output when a root contains a recursive model. This includes indirect cycles between models and roots such as `List<Node>` when `Node` has a `Node` property. The generated converter’s nested-object parsing is not depth-safe for untrusted input: even a shallow JSON document can exhaust the call stack. This is also a known limitation of using the converter directly. Do not call its `FromJson` methods on untrusted input for recursive models; use System.Text.Json instead.

For output, the formatter uses the runtime type of the response object when it differs from the declared type (a boxed `Nullable<T>` counts as its declared type). If that runtime type is a writable root, it is written with the runtime type's converter, even when the declared type is an unregistered interface or base class. If it is not (for example an undecorated subclass of a `[Json]` base class, or a concrete subclass of an abstract `[Json]` class), the response falls through to your other formatters rather than being written as the declared type, which would drop the subclass's properties. Types it cannot handle, such as MVC’s `ProblemDetails`, also fall through to your existing formatters (normally System.Text.Json). The formatter does not set `Content-Length`.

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

- `ValidateJson` defaults to `false`. Set it to `true` to reject invalid UTF-8 and use `Utf8JsonReader` to check that the full body contains exactly one syntactically valid JSON value. This checks only JSON grammar and UTF-8 encoding; it does not validate property types, or change how values bind to the model. The one numeric check it makes is that every number is finite as a `double` (see [Known differences](#known-differences-from-systemtextjson)): a number such as `1e999` or a 400-digit integer is rejected, whatever the property type.
  - **Still not fixed by `ValidateJson`:** integer overflow wrap (`{"Id":99999999999}` becomes `1215752191` for an `int`), `1e2` binding as `1` for an integer, and `1.` followed by many 9s binding as `1` instead of rounding. These are valid JSON, so validation cannot reject them (see [Known differences](#known-differences-from-systemtextjson)).
  - **Measured cost** (in-process paired Kestrel, `Benchmarks.AspNetCore/results/paired-vj-head`): for large bodies (1000 items) `ValidateJson` costs about 1.28-1.37× the sequential latency of the default and about 15% less concurrent throughput; for small bodies the difference is within noise. It still measured faster than System.Text.Json reflection (about 0.82-0.92× its sequential latency and 1.29-1.34× its concurrent throughput on large bodies).
- `MaxDepth` sets the nesting limit for that validation pass only. It defaults to `64` and must be positive. It does not configure System.Text.Json’s MVC formatters.

With `ValidateJson` off, the checks depend on the root type:

- Primitive `JsonValue` roots require one primitive token compatible with the declared type, followed only by whitespace. `double` and `float` roots also reject numbers that overflow to infinity, such as `1e999` (and `1e39` for `float`); `decimal` roots reject numbers outside `decimal`'s range.
- Container roots (`JsonList`, `JsonArray`, `JsonDictionary`) check only that the first non-whitespace byte is the expected opening delimiter and the last non-whitespace byte is the matching closing delimiter, or that the body is the literal `null`. Anything between the end of the first value and that last delimiter is ignored. For example, a `List<int>` root accepts `[1]xyz]` and `[1],[2]` and binds `[1]`, and a `Dictionary<string, int>` root accepts `{"a":1} {"b":2}` and binds `{"a":1}`.
- `[Json]` classes and structs reject non-whitespace before the opening `{` and check that only whitespace remains after the converter reads the value. This does not validate the interior. Property names that are unquoted or single-quoted are skipped silently, so `{A:1}` and `{'A':1}` bind nothing (`A` keeps its default). A missing comma between properties is accepted (`{"Id":1 "Name":"a"}` binds both). A model with an integer `Id` property may accept `{"Id":notanumber}`.

`ValidateJson` rejects each of these malformed bodies (they are not valid JSON). Enable `ValidateJson` for untrusted input.

A whitespace-only body and a chunked body that ends without any bytes are parse errors, even with `EmptyBodyBehavior.Allow`. A request with `Content-Length: 0` is instead handled by MVC’s normal empty-body policy. For a nullable model, a JSON `null` binds to `null` when an empty body is allowed; otherwise the formatter reports no value and MVC can report a required-body error.

Parse errors become MVC model errors with the message “The JSON request body is invalid.” With `[ApiController]`, invalid model state produces HTTP 400 by default. The response does not echo the converter exception or request text.

Any other exception thrown while the body is deserialized also becomes this generic model error (HTTP 400), including an exception thrown by a model property setter. Only cancellation, `OutOfMemoryException`, `InsufficientExecutionStackException` and `BadHttpRequestException` (for example, a body that is too large) propagate. Failures are logged by the `JsonSrcGen.JsonSrcGenInputFormatter` logger with the model type name and the exception type name only, never the exception message or stack trace, because converter messages can contain request content. Parse failures (`InvalidJsonException`, `FormatException`, `IndexOutOfRangeException`, `ArgumentOutOfRangeException`, `OverflowException` and `System.Text.Json.JsonException`) are logged at `Debug`; any other exception, such as one from a property setter, is logged at `Warning` so application bugs are not hidden as bad requests.

#### Known differences from System.Text.Json

The MVC formatters use JsonSrcGen’s converters, which differ from MVC’s default System.Text.Json formatters:

- JsonSrcGen matches property names case-sensitively and writes them as declared in C# (typically PascalCase), unless `[JsonName]` provides a different name for both input and output. MVC’s default System.Text.Json settings match names case-insensitively, write camelCase names, and do not use `[JsonName]`. When migrating an existing API, use `[JsonName]` (for example, `[JsonName("id")]` on `Id`) to preserve the JSON names in your wire contract, and ensure clients send those names with the exact casing.
- For an `int Id` property, `{"Id":1e2}` binds `Id` to `1` and `{"Id":99999999999}` wraps to `1215752191`, even with `ValidateJson` enabled. MVC’s default System.Text.Json formatter rejects both values for this property.
- For a `double` or `float` property, valid JSON that a `double` cannot represent, such as `{"D":1e999}` or a 400-digit integer, binds `Infinity` by default, and the echoed model is then written with the bare token `Infinity`, which is not valid JSON (HTTP 200). `ValidateJson` rejects these bodies with the generic HTTP 400 (any number token for which `Utf8JsonReader.TryGetDouble` fails or yields a non-finite value). The check is made as a `double`, whatever the property type, so a `float` property still binds `Infinity` for a value above the `float` range but finite as a `double` (for example `1e39`), even with `ValidateJson` on.
- A number such as `1.` followed by many 9s (for example `1.9999999999999999999999999999999999999999`) binds as `1` for `int`, `double` and `float` properties, with or without `ValidateJson`, instead of rounding to `2` as System.Text.Json does. This is pre-existing converter behavior.
- JsonSrcGen rejects quoted integers such as `{"Id":"12"}` (HTTP 400 with `[ApiController]`), while MVC’s default System.Text.Json formatter accepts them.
- Like System.Text.Json, JsonSrcGen rejects leading garbage before a class or struct JSON object, even with `ValidateJson` off.
- An empty property name (`""`) is legal JSON, but some generated models cannot look it up and return HTTP 400. This also applies to those models inside collections.
- By default, invalid UTF-8 in strings is replaced with U+FFFD rather than rejected. `ValidateJson` rejects invalid UTF-8 anywhere in the body.
- By default the converter may accept invalid escapes such as `\x` in a string, a trailing comma in an array, or a trailing comma in an object (`{"I":1,}`). `ValidateJson` rejects these.
- Non-numeric bytes in an integer position are bound as computed values (for example `[x]` binds `[72]` for a `List<int>` root, `[1,x]` binds `[1,72]`, and `{"LI":[1,x,3]}` is accepted); `ValidateJson` rejects these. This is pre-existing converter behavior.
- The converter's writer for a `Guid` `JsonValue` root omits the closing quote (`"12141618-1a1c-1e10-1214-161812345678`), a pre-existing converter bug that also affects `JsonConverter.ToJson` and `ToJsonUtf8` for that root when called directly. The output formatter therefore does not write `Guid` or `Guid?` roots; they fall through to your other formatters (normally System.Text.Json). The input formatter still reads them. `Guid` properties of `[Json]` types and `Guid` list elements are written correctly.
- The converter writes `Dictionary` keys without escaping, so keys containing `"`, `\` or control characters produce invalid JSON or inject properties. Roots that can contain a `Dictionary` are input-only through MVC; their responses are written by your other formatters. Direct `ToJson`/`ToJsonUtf8` callers are affected. See [Security limitation: dictionary keys](#security-limitation-dictionary-keys-are-not-escaped-on-output).
- `double` and `float` values that are NaN or infinite inside models or collections (properties, list or array elements) are written as the bare tokens `NaN`, `Infinity` and `-Infinity`, which are not valid JSON and which clients may fail to parse. System.Text.Json's default settings throw instead of writing them. This is pre-existing converter behavior, and the formatter cannot check nested values cheaply. A non-finite `double` or `float` response root (a `JsonValue` root, `T?`, or a boxed value) is not written by JsonSrcGen; it falls through to your other formatters (System.Text.Json's defaults throw, so the request fails rather than returning invalid JSON).
- The converter's UTF-16 builder (`JsonStringBuilder`, used by `JsonConverter.ToJson`) reserves 19 characters before a `long`, but `long.MinValue` needs 20 (`-9223372036854775808`), so it can silently drop that value (`{"A":"aaaa","X":}`) depending on where the builder has to grow. This is pre-existing and affects direct `ToJson` callers. The MVC output formatter does not use `ToJson`: UTF-8 responses use `ToJsonUtf8` (which reserves 26 bytes for a `long`), and responses in another negotiated encoding (for example UTF-16 through `Accept-Charset`) are transcoded from that UTF-8 output.
- Unknown properties are skipped, as in System.Text.Json, but an unknown value that contains an array or a string with an escaped quote, or an unknown property name containing an escaped quote, can be misread: later bytes are read as property names, so a valid body can set properties it does not name, lose later properties, or (through MVC) be rejected with HTTP 400. `ValidateJson` does not change this. See [Security limitation: unknown properties](#security-limitation-unknown-properties).

#### Fixed in this release

- Fixed in [#76](https://github.com/trampster/JsonSrcGen/pull/76): `ToJsonUtf8` used to write the bytes 0x12, 0x14, 0x16 and 0x18 of a `Guid` as `02`, `04`, `06` and `08`, corrupting about 22% of uniformly random Guids and about 20% of `Guid.NewGuid()` values. (The closing-quote omission for a `Guid` root, above, is still present.)
- Fixed in [#76](https://github.com/trampster/JsonSrcGen/pull/76): the converter's builders used to reserve only 19 bytes (UTF-8) or characters (UTF-16) before formatting a `double` or `float`, and 30 before a `decimal`, without checking whether formatting succeeded. A `double` can need 24 (`-2.2250738585072014E-308`) and a `decimal` 31 (`-7.9228162514264337593543950335`), so such a value was silently dropped when it did not fit, producing invalid JSON such as `[,]` or `{"D":}`. This happened readily on a thread's first (cold, 5-byte) builder, not only in large documents. Both builders now reserve 32 for each of these types.

Enable `ValidateJson` to check JSON grammar and UTF-8 encoding on untrusted requests; it does not protect against the unknown-property limitation above. Use System.Text.Json where you need its binding behavior.

### Buffering and memory limits

The input formatter needs the entire request body in a contiguous buffer before parsing. A complete, single-segment read is parsed in place; otherwise the formatter uses a buffer: rented from `ArrayPool<T>.Shared` for sizes up to 1 MiB, allocated directly above that. Buffers above 1 MiB are never returned to the shared pool (they are left to the garbage collector without being cleared), so large requests do not leave big arrays pinned in the process-wide pool; pooled buffers are cleared before they are returned. A known `Content-Length` is only a size hint: it can size the initial rental up to 64 KiB (unless more bytes have already arrived) and keeps the buffer from doubling past the declared end, but it is not a request size limit and it is ignored once more bytes than declared have arrived. `Content-Length` does not always describe the bytes the formatter reads: request decompression (`UseRequestDecompression`) keeps the compressed length, and middleware can replace `Request.Body`. The first buffer is at most 64 KiB and then doubles, so a body is copied several times: a 10 MB body with an accurate `Content-Length` costs about 8 copies and roughly 2.5x the body size in allocation. This is a deliberate trade-off: it means a client that declares a huge `Content-Length` and then uploads slowly (or aborts) never makes the server allocate the declared size up front. Growth is geometric in every case (at least doubling, or to the bytes received when a single read exceeds that), so total buffer allocation stays linear in the body size. An individual buffer may have roughly twice the capacity currently needed during growth. This is not a bound on total memory: `ArrayPool` can round up rental sizes, both buffers coexist during a copy, and UTF-16 input needs additional buffers (pooled up to 1 MiB, otherwise allocated) for transcoding.

The output formatter builds the entire response before writing it. For a negotiated encoding other than UTF-8 (for example UTF-16), it transcodes the UTF-8 output into the response through a pooled 4,096-character buffer, which is cleared before it is returned to the pool. The converter’s pre-existing thread-static builders retain their peak capacity on each thread for its lifetime, which can be as long as the process lifetime. Large requests and responses can therefore have a lasting effect on memory usage.

A failed parse can allocate O(body size) for the existing converter’s `InvalidJsonException` message, even though the client sees only a generic error. For an ASCII request near Kestrel’s `MaxRequestBodySize`, the UTF-16 message alone can use roughly twice that limit in bytes per bad request. Account for concurrent malformed requests when sizing the service against denial of service.

Set Kestrel’s `MaxRequestBodySize` and limit the number of concurrent requests that can buffer large bodies. Choose both limits together to fit your memory budget.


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
