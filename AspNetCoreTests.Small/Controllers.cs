using System.Collections.Generic;
using JsonSrcGen;
using Microsoft.AspNetCore.Mvc;

[assembly: JsonList(typeof(AspNetCoreTests.Small.Node))]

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

    [Json]
    public class Node
    {
        public Node? Child { get; set; }

        [JsonName("node_label")]
        public string? Label { get; set; }
    }

    [ApiController]
    [Route("api")]
    public class EchoController : ControllerBase
    {
        [HttpPost("item")] public Item EchoItem(Item value) => value;
        [HttpPost("node")] public Node EchoNode(Node value) => value;
        [HttpPost("node-list")] public List<Node> EchoNodeList([FromBody] List<Node> value) => value;
        [HttpPost("nullable-point")] public Point? EchoNullablePoint([FromBody] Point? value) => value;
        [HttpPost("point")] public Point EchoPoint(Point value) => value;
    }
}
