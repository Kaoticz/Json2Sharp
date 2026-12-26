using System.Text.Json.Serialization;

public sealed class Root
{
    [JsonPropertyName("bool")]
    public required bool Bool { get; init; }

    [JsonPropertyName("nullable_bool")]
    public required object? NullableBool { get; init; }

    [JsonPropertyName("true_bool")]
    public required bool TrueBool { get; init; }

    [JsonPropertyName("false_bool")]
    public required bool FalseBool { get; init; }
}
