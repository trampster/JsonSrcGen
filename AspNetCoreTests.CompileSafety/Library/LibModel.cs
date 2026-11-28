using JsonSrcGen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CompileSafety.Library
{
    [Json]
    public class LibModel
    {
        [JsonName("lib_value")]
        public int Value { get; set; }
    }

    [ApiController]
    [Route("lib")]
    public class LibController : ControllerBase
    {
        [HttpPost("echo")] public LibModel Echo(LibModel m) => m;
    }

    public static class LibraryRegistration
    {
        // Calls this assembly's INTERNAL generated AddJsonSrcGen.
        public static IMvcBuilder AddLibraryJsonSrcGen(this IMvcBuilder builder) => builder.AddJsonSrcGen();
    }
}
