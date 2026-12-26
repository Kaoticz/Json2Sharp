using System.Text.Json.Serialization;

public sealed record Root(
    [property: JsonPropertyName("bool")] bool Bool,
    [property: JsonPropertyName("nullable_bool")] object? NullableBool,
    [property: JsonPropertyName("true_bool")] bool TrueBool,
    [property: JsonPropertyName("false_bool")] bool FalseBool
);
