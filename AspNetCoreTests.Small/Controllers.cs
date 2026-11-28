using JsonSrcGen;
using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreTests.Small
{
    // Keep this project's MVC root count at or below 16 to exercise if-chain dispatch.
    [Json]
    public class Item
    {
        [JsonName("item_name")]
        public string Name { get; set; } = "";
    }

    [Json]
    public struct Point
    {
        [JsonName("x_coordinate")]
        public int X { get; set; }
    }

    [ApiController]
    [Route("api")]
    public class EchoController : ControllerBase
    {
        [HttpPost("item")] public Item EchoItem(Item value) => value;
        [HttpPost("point")] public Point EchoPoint(Point value) => value;
    }
}
