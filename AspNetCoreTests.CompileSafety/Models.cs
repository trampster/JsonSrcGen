using System;
using System.Diagnostics.CodeAnalysis;
using JsonSrcGen;
using Microsoft.AspNetCore.Mvc;

namespace CompileSafety
{
    [Json]
    public class AppModel
    {
        [JsonName("app_value")]
        public int Value { get; set; }
    }

    [Json]
    public class Recursive
    {
        [JsonName("kid")]
        public Recursive? Child { get; set; }

        public int Depth { get; set; }
    }

    [Json]
    public class WithNullables
    {
        [JsonName("n_int")]
        public int? Number { get; set; }

        [JsonName("n_str")]
        public string? Text { get; set; }
    }

    // Nested [Json] types are NOT supported by the pre-existing JsonConverter generator (it emits CompileSafety.Nested instead of
    // CompileSafety.Container.Nested -> CS0234), independent of the MVC formatters, so no nested root is included.

    [Json]
    public struct StructRoot
    {
        [JsonName("sx")]
        public int X { get; set; }
    }

    [Json]
    public readonly struct ReadonlyStructRoot
    {
        public int X { get; }

        [JsonName("why")]
        public int Y { get; }

        public ReadonlyStructRoot(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    // Generic [Json] classes are not supported by the generator (type arguments are only understood for
    // List/Dictionary/Nullable/array properties), so there is deliberately no generic root here.

    // Output-only: 'required' members cannot be created by the generated formatter, so input falls back to System.Text.Json.
    [Json]
    public class WithRequired
    {
        [JsonName("req_value")]
        public required int Value { get; set; }
    }

    // Output-only: the only parameterless constructor is [Obsolete].
    [Json]
    public class WithObsoleteCtor
    {
        [Obsolete]
        public WithObsoleteCtor() { }

        [JsonName("obs_value")]
        public int Value { get; set; }
    }

    // Output-only: the only parameterless constructor is [Obsolete(error: true)].
    [Json]
    public class WithObsoleteErrorCtor
    {
        [Obsolete("x", true)]
        public WithObsoleteErrorCtor() { }

        [JsonName("err_value")]
        public int Value { get; set; }
    }

    // Input-capable: the constructor promises to set the required member.
    [Json]
    public class WithSetsRequired
    {
        [SetsRequiredMembers]
        public WithSetsRequired() { Value = 0; }

        [JsonName("sr_value")]
        public required int Value { get; set; }
    }

    [ApiController]
    [Route("app")]
    public class AppController : ControllerBase
    {
        [HttpPost("required")] public WithRequired Required(WithRequired m) => m;
        [HttpPost("obsolete")] public WithObsoleteCtor Obs(WithObsoleteCtor m) => m;
        [HttpPost("obsolete-error")] public WithObsoleteErrorCtor ObsErr(WithObsoleteErrorCtor m) => m;
        [HttpPost("sets-required")] public WithSetsRequired SetsReq(WithSetsRequired m) => m;
        [HttpPost("model")] public AppModel Model(AppModel m) => m;
        [HttpPost("recursive")] public Recursive Rec(Recursive m) => m;
        [HttpPost("nullables")] public WithNullables Nul(WithNullables m) => m;
        [HttpPost("struct")] public StructRoot Struct(StructRoot m) => m;
        [HttpGet("readonly-struct")] public ReadonlyStructRoot RoStruct() => new ReadonlyStructRoot(1, 2);
    }
}
