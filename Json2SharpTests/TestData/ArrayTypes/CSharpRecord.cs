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
    [property: JsonPropertyName("thing_array")] ThingArrayItem[] ThingArray,
    [property: JsonPropertyName("nullable_thing_array")] NullableThingArrayItem?[] NullableThingArray,
    [property: JsonPropertyName("null_array")] object?[] NullArray,
    [property: JsonPropertyName("objects_array")] ObjectsArrayItem[] ObjectsArray,
    [property: JsonPropertyName("nullable_objects_array")] NullableObjectsArrayItem?[] NullableObjectsArray
);

public sealed record ThingArrayItem(
    [property: JsonPropertyName("text")] string Text
);

public sealed record NullableThingArrayItem(
    [property: JsonPropertyName("text")] string Text
);

public sealed record ObjectsArrayItem(
    [property: JsonPropertyName("text")] string? Text,
    [property: JsonPropertyName("id")] int? Id
);

public sealed record NullableObjectsArrayItem(
    [property: JsonPropertyName("text")] string? Text,
    [property: JsonPropertyName("id")] int? Id
);
