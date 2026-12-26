using System.Text.Json.Serialization;

public sealed record Root(
    [property: JsonPropertyName("float")] float Float,
    [property: JsonPropertyName("double")] float Double,
    [property: JsonPropertyName("decimal")] float Decimal,
    [property: JsonPropertyName("nullable_float")] object? NullableFloat,
    [property: JsonPropertyName("float_number")] float FloatNumber,
    [property: JsonPropertyName("double_number")] double DoubleNumber,
    [property: JsonPropertyName("decimal_number")] decimal DecimalNumber
);
