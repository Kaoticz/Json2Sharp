using System.Text.Json.Serialization;
using System.Collections.Generic;
using System.Numerics;

public readonly struct Root
{
    [JsonPropertyName("by_date")]
    public required Dictionary<string, ByDateItem> ByDate { get; init; }

    [JsonPropertyName("by_instant")]
    public required Dictionary<string, double> ByInstant { get; init; }

    [JsonPropertyName("by_guid")]
    public required Dictionary<string, DateTimeOffset> ByGuid { get; init; }

    [JsonPropertyName("by_number")]
    public required Dictionary<string, Guid> ByNumber { get; init; }

    [JsonPropertyName("nullable_values")]
    public required Dictionary<string, TimeSpan?> NullableValues { get; init; }

    [JsonPropertyName("of_arrays")]
    public required Dictionary<string, OfArraysItem[]> OfArrays { get; init; }

    [JsonPropertyName("in_array")]
    public required Dictionary<string, InArrayItem>?[] InArray { get; init; }

    [JsonPropertyName("nested")]
    public required Dictionary<string, Dictionary<string, Dictionary<string, BigInteger[][]>>> Nested { get; init; }

    [JsonPropertyName("one_name")]
    public required OneName OneName { get; init; }

    [JsonPropertyName("mixed")]
    public required Mixed Mixed { get; init; }
}

public readonly struct ByDateItem
{
    [JsonPropertyName("amount")]
    public required int Amount { get; init; }

    [JsonPropertyName("note")]
    public required string? Note { get; init; }

    [JsonPropertyName("tags")]
    public string[]? Tags { get; init; }
}

public readonly struct OfArraysItem
{
    [JsonPropertyName("x")]
    public required int X { get; init; }
}

public readonly struct InArrayItem
{
    [JsonPropertyName("y")]
    public required int Y { get; init; }
}

public readonly struct OneName
{
    [JsonPropertyName("1")]
    public required int _1 { get; init; }

    [JsonPropertyName("a2")]
    public required int A2 { get; init; }
}

public readonly struct Mixed
{
    [JsonPropertyName("1")]
    public required int _1 { get; init; }

    [JsonPropertyName("2")]
    public required string _2 { get; init; }
}
