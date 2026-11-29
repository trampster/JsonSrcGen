namespace JsonSrcGen.GeneratorTests
{
    /// <summary>
    /// The fixed, representative input for every driver run. Changing it changes the generated converter,
    /// so regenerate Snapshots/JsonConverter.master.txt afterwards (see README.md).
    /// </summary>
    internal static class SampleSource
    {
        internal const string Code = """
            using System;
            using System.Collections.Generic;
            using JsonSrcGen;

            [assembly: JsonList(typeof(Sample.Person))]
            [assembly: JsonArray(typeof(Sample.Address))]
            [assembly: JsonDictionary(typeof(string), typeof(int))]
            [assembly: JsonValue(typeof(Guid))]

            namespace Sample
            {
                [Json]
                public class Person
                {
                    [JsonName("first_name")]
                    public string? FirstName { get; set; }
                    public int Age { get; set; }
                    public double? Height { get; set; }
                    public bool IsActive { get; set; }
                    public DateTime Born { get; set; }
                    public Address? Home { get; set; }
                    public List<string>? Tags { get; set; }
                    public Dictionary<string, int>? Counts { get; set; }
                    [JsonIgnore]
                    public string? Secret { get; set; }
                }

                [Json]
                [JsonIgnoreNull]
                public class Address
                {
                    public string? City { get; set; }
                    public decimal? Latitude { get; set; }
                    // Arrays live in a class without List properties: both writers name their local listN (pre-existing, CS0128).
                    public int[]? Codes { get; set; }
                }

                [Json]
                public struct Point
                {
                    public int X { get; set; }
                    public int Y { get; set; }
                }
            }
            """;
    }
}
