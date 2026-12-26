using System.Text.Json.Serialization;

public sealed class Root
{
    [JsonPropertyName("class")]
    public required string Class { get; init; }

    [JsonPropertyName("for")]
    public required string For { get; init; }

    [JsonPropertyName("1_number")]
    public required string _1Number { get; init; }
}
