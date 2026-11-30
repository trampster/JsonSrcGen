using System;
using System.Collections.Generic;

namespace Benchmarks.AspNetCore
{
    [JsonSrcGen.Json]
    public class Item
    {
        public int Id { get; set; }
        // Renamed on the wire for both serializers, so every host must honour the same attribute.
        [JsonSrcGen.JsonName("item_name")]
        [System.Text.Json.Serialization.JsonPropertyName("item_name")]
        public string Name { get; set; }
        public double Price { get; set; }
        public bool Active { get; set; }
        public DateTime Created { get; set; }
    }

    [System.Text.Json.Serialization.JsonSerializable(typeof(Item))]
    [System.Text.Json.Serialization.JsonSerializable(typeof(List<Item>))]
    public partial class StjContext : System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    public static class Payloads
    {
        public static Item MakeItem(int i) => new Item
        {
            Id = i,
            Name = "Item-" + i + " sample product name",
            Price = i * 1.25 + 0.5,
            Active = (i & 1) == 0,
            Created = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMinutes(i),
        };

        public static List<Item> MakeList(int count)
        {
            var list = new List<Item>(count);
            for (int i = 0; i < count; i++) list.Add(MakeItem(i));
            return list;
        }
    }
}
