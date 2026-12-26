using System.Text.Json.Serialization;

public sealed record Root(
    [property: JsonPropertyName("class")] string Class,
    [property: JsonPropertyName("for")] string For,
    [property: JsonPropertyName("1_number")] string _1Number
);
