using System.Text.Json.Serialization;

public sealed class Root
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("number")]
    public int? Number { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
