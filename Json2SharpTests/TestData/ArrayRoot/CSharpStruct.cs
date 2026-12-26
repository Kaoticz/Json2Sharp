using System.Text.Json.Serialization;

public readonly struct Root
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("number")]
    public int? Number { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
