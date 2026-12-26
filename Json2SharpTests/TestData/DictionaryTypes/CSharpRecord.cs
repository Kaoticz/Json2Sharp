using System.Text.Json.Serialization;
using System.Collections.Generic;
using System.Numerics;

public sealed record Root(
    [property: JsonPropertyName("by_date")] Dictionary<string, ByDateItem> ByDate,
    [property: JsonPropertyName("by_instant")] Dictionary<string, double> ByInstant,
    [property: JsonPropertyName("by_guid")] Dictionary<string, DateTimeOffset> ByGuid,
    [property: JsonPropertyName("by_number")] Dictionary<string, Guid> ByNumber,
    [property: JsonPropertyName("nullable_values")] Dictionary<string, TimeSpan?> NullableValues,
    [property: JsonPropertyName("of_arrays")] Dictionary<string, OfArraysItem[]> OfArrays,
    [property: JsonPropertyName("in_array")] Dictionary<string, InArrayItem>?[] InArray,
    [property: JsonPropertyName("nested")] Dictionary<string, Dictionary<string, Dictionary<string, BigInteger[][]>>> Nested,
    [property: JsonPropertyName("one_name")] OneName OneName,
    [property: JsonPropertyName("mixed")] Mixed Mixed
);

public sealed record ByDateItem(
    [property: JsonPropertyName("amount")] int Amount,
    [property: JsonPropertyName("note")] string? Note,
    [property: JsonPropertyName("tags")] string[]? Tags
);

public sealed record OfArraysItem(
    [property: JsonPropertyName("x")] int X
);

public sealed record InArrayItem(
    [property: JsonPropertyName("y")] int Y
);

public sealed record OneName(
    [property: JsonPropertyName("1")] int _1,
    [property: JsonPropertyName("a2")] int A2
);

public sealed record Mixed(
    [property: JsonPropertyName("1")] int _1,
    [property: JsonPropertyName("2")] string _2
);
