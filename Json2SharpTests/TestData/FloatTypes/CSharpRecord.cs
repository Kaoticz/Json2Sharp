using System.Text.Json.Serialization;

public sealed record Root(
    [property: JsonPropertyName("float")] double Float,
    [property: JsonPropertyName("double")] double Double,
    [property: JsonPropertyName("decimal")] double Decimal,
    [property: JsonPropertyName("nullable_float")] object? NullableFloat,
    [property: JsonPropertyName("float_number")] double FloatNumber,
    [property: JsonPropertyName("double_number")] double DoubleNumber,
    [property: JsonPropertyName("decimal_number")] decimal DecimalNumber
);
