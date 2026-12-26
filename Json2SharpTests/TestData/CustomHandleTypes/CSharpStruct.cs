using System.Text.Json.Serialization;

public readonly struct custom_handle_types
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }

    [JsonPropertyName("duration")]
    public required TimeSpan Duration { get; init; }

    [JsonPropertyName("null_thing")]
    public required object? NullThing { get; init; }

    [JsonPropertyName("empty_thing")]
    public required object EmptyThing { get; init; }

    [JsonPropertyName("thing")]
    public required thing[] Thing { get; init; }
}

public readonly struct thing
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
    public required prop_custom_colon PropCustomColon { get; init; }
}

public readonly struct prop_custom_colon
{
    [JsonPropertyName("blep")]
    public required string Blep { get; init; }
}
