using System.Text.Json.Serialization;

public sealed record Root(
    [property: JsonPropertyName("null_thing")] object? NullThing,
    [property: JsonPropertyName("empty_thing")] object EmptyThing,
    [property: JsonPropertyName("thing")] Thing Thing,
    [property: JsonPropertyName("simple_object")] SimpleObject SimpleObject,
    [property: JsonPropertyName("nested_object")] NestedObject NestedObject
);

public sealed record Thing(
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("number")] int Number,
    [property: JsonPropertyName("int_array")] int[] IntArray,
    [property: JsonPropertyName("prop_base:colon")] int PropBaseColon,
    [property: JsonPropertyName("prop_custom:colon")] PropCustomColon PropCustomColon
);

public sealed record PropCustomColon(
    [property: JsonPropertyName("blep")] string Blep
);

public sealed record SimpleObject(
    [property: JsonPropertyName("text")] string Text
);

public sealed record NestedObject(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("data")] Data Data
);

public sealed record Data(
    [property: JsonPropertyName("text")] string Text
);
