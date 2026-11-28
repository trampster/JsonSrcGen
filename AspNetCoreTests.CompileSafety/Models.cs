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

    [ApiController]
    [Route("app")]
    public class AppController : ControllerBase
    {
        [HttpPost("model")] public AppModel Model(AppModel m) => m;
        [HttpPost("recursive")] public Recursive Rec(Recursive m) => m;
        [HttpPost("nullables")] public WithNullables Nul(WithNullables m) => m;
        [HttpPost("struct")] public StructRoot Struct(StructRoot m) => m;
        [HttpGet("readonly-struct")] public ReadonlyStructRoot RoStruct() => new ReadonlyStructRoot(1, 2);
    }
}
