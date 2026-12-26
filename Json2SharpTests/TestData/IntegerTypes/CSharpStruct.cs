using System.Text.Json.Serialization;
using System.Numerics;

public readonly struct Root
{
    [JsonPropertyName("int")]
    public required int Int { get; init; }

    [JsonPropertyName("long")]
    public required uint Long { get; init; }

    [JsonPropertyName("nullable_int")]
    public required object? NullableInt { get; init; }

    [JsonPropertyName("int_number")]
    public required int IntNumber { get; init; }

    [JsonPropertyName("uint_number")]
    public required uint UintNumber { get; init; }

    [JsonPropertyName("long_number")]
    public required long LongNumber { get; init; }

    [JsonPropertyName("ulong_number")]
    public required ulong UlongNumber { get; init; }

    [JsonPropertyName("big_int")]
    public required BigInteger BigInt { get; init; }
}
