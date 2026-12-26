using System.Text.Json.Serialization;

public sealed record Root(
    [property: JsonPropertyName("empty_array")] object[] EmptyArray,
    [property: JsonPropertyName("int_array")] int[] IntArray,
    [property: JsonPropertyName("nullable_int_array")] int?[] NullableIntArray,
    [property: JsonPropertyName("float_array")] double[] FloatArray,
    [property: JsonPropertyName("nullable_float_array")] double?[] NullableFloatArray,
    [property: JsonPropertyName("string_array")] string[] StringArray,
    [property: JsonPropertyName("nullable_string_array")] string?[] NullableStringArray,
    [property: JsonPropertyName("mixed_array")] object[] MixedArray,
    [property: JsonPropertyName("nullable_mixed_array")] object?[] NullableMixedArray,
    [property: JsonPropertyName("thing_array")] ThingArray[] ThingArray,
    [property: JsonPropertyName("nullable_thing_array")] NullableThingArray?[] NullableThingArray,
    [property: JsonPropertyName("null_array")] object?[] NullArray,
    [property: JsonPropertyName("objects_array")] ObjectsArray[] ObjectsArray,
    [property: JsonPropertyName("nullable_objects_array")] NullableObjectsArray?[] NullableObjectsArray
);

public sealed record ThingArray(
    [property: JsonPropertyName("text")] string Text
);

public sealed record NullableThingArray(
    [property: JsonPropertyName("text")] string Text
);

public sealed record ObjectsArray(
    [property: JsonPropertyName("text")] string? Text,
    [property: JsonPropertyName("id")] int? Id
);

public sealed record NullableObjectsArray(
    [property: JsonPropertyName("text")] string? Text,
    [property: JsonPropertyName("id")] int? Id
);
