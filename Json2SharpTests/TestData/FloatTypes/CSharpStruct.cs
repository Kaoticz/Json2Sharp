using System.Text.Json.Serialization;

public readonly struct Root
{
    [JsonPropertyName("float")]
    public required double Float { get; init; }

    [JsonPropertyName("double")]
    public required double Double { get; init; }

    [JsonPropertyName("decimal")]
    public required double Decimal { get; init; }

    [JsonPropertyName("nullable_float")]
    public required object? NullableFloat { get; init; }

    [JsonPropertyName("float_number")]
    public required double FloatNumber { get; init; }

    [JsonPropertyName("double_number")]
    public required double DoubleNumber { get; init; }

    [JsonPropertyName("decimal_number")]
    public required decimal DecimalNumber { get; init; }
}
