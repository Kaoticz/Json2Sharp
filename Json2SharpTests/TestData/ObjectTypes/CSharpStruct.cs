using System.Text.Json.Serialization;

public readonly struct Root
{
    [JsonPropertyName("null_thing")]
    public required object? NullThing { get; init; }

    [JsonPropertyName("empty_thing")]
    public required object EmptyThing { get; init; }

    [JsonPropertyName("thing")]
    public required Thing Thing { get; init; }

    [JsonPropertyName("simple_object")]
    public required SimpleObject SimpleObject { get; init; }

    [JsonPropertyName("nested_object")]
    public required NestedObject NestedObject { get; init; }
}

public readonly struct Thing
{
    [JsonPropertyName("text")]
    public required string Text { get; init; }

    [JsonPropertyName("number")]
    public required int Number { get; init; }

    [JsonPropertyName("int_array")]
    public required int[] IntArray { get; init; }

    [JsonPropertyName("prop_base:colon")]
    public required int PropBaseColon { get; init; }

    [JsonPropertyName("prop_custom:colon")]
    public required PropCustomColon PropCustomColon { get; init; }
}

public readonly struct PropCustomColon
{
    [JsonPropertyName("blep")]
    public required string Blep { get; init; }
}

public readonly struct SimpleObject
{
    [JsonPropertyName("text")]
    public required string Text { get; init; }
}

public readonly struct NestedObject
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("data")]
    public required Data Data { get; init; }
}

public readonly struct Data
{
    [JsonPropertyName("text")]
    public required string Text { get; init; }
}
