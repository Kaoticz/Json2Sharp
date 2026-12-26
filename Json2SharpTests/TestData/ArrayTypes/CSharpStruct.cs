using System.Text.Json.Serialization;

public readonly struct Root
{
    [JsonPropertyName("empty_array")]
    public required object[] EmptyArray { get; init; }

    [JsonPropertyName("int_array")]
    public required int[] IntArray { get; init; }

    [JsonPropertyName("nullable_int_array")]
    public required int?[] NullableIntArray { get; init; }

    [JsonPropertyName("float_array")]
    public required double[] FloatArray { get; init; }

    [JsonPropertyName("nullable_float_array")]
    public required double?[] NullableFloatArray { get; init; }

    [JsonPropertyName("string_array")]
    public required string[] StringArray { get; init; }

    [JsonPropertyName("nullable_string_array")]
    public required string?[] NullableStringArray { get; init; }

    [JsonPropertyName("mixed_array")]
    public required object[] MixedArray { get; init; }

    [JsonPropertyName("nullable_mixed_array")]
    public required object?[] NullableMixedArray { get; init; }

    [JsonPropertyName("thing_array")]
    public required ThingArrayItem[] ThingArray { get; init; }

    [JsonPropertyName("nullable_thing_array")]
    public required NullableThingArrayItem?[] NullableThingArray { get; init; }

    [JsonPropertyName("null_array")]
    public required object?[] NullArray { get; init; }

    [JsonPropertyName("objects_array")]
    public required ObjectsArrayItem[] ObjectsArray { get; init; }

    [JsonPropertyName("nullable_objects_array")]
    public required NullableObjectsArrayItem?[] NullableObjectsArray { get; init; }
}

public readonly struct ThingArrayItem
{
    [JsonPropertyName("text")]
    public required string Text { get; init; }
}

public readonly struct NullableThingArrayItem
{
    [JsonPropertyName("text")]
    public required string Text { get; init; }
}

public readonly struct ObjectsArrayItem
{
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    [JsonPropertyName("id")]
    public int? Id { get; init; }
}

public readonly struct NullableObjectsArrayItem
{
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    [JsonPropertyName("id")]
    public int? Id { get; init; }
}
