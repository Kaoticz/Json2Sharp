using System.Text.Json.Serialization;

public sealed record Root(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("number")] int? Number,
    [property: JsonPropertyName("name")] string? Name
);
