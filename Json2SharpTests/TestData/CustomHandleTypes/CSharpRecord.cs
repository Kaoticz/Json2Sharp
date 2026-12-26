using System.Text.Json.Serialization;

public sealed record custom_handle_types(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("date")] DateTimeOffset Date,
    [property: JsonPropertyName("duration")] TimeSpan Duration,
    [property: JsonPropertyName("null_thing")] object? NullThing,
    [property: JsonPropertyName("empty_thing")] object EmptyThing,
    [property: JsonPropertyName("thing")] thing[] Thing
);

public sealed record thing(
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("number")] int Number,
    [property: JsonPropertyName("int_array")] int[] IntArray,
    [property: JsonPropertyName("prop_base:colon")] int PropBaseColon,
    [property: JsonPropertyName("prop_custom:colon")] prop_custom_colon PropCustomColon
);

public sealed record prop_custom_colon(
    [property: JsonPropertyName("blep")] string Blep
);
