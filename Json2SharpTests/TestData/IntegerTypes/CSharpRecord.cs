using System.Text.Json.Serialization;
using System.Numerics;

public sealed record Root(
    [property: JsonPropertyName("int")] int Int,
    [property: JsonPropertyName("long")] uint Long,
    [property: JsonPropertyName("nullable_int")] object? NullableInt,
    [property: JsonPropertyName("int_number")] int IntNumber,
    [property: JsonPropertyName("uint_number")] uint UintNumber,
    [property: JsonPropertyName("long_number")] long LongNumber,
    [property: JsonPropertyName("ulong_number")] ulong UlongNumber,
    [property: JsonPropertyName("big_int")] BigInteger BigInt
);
