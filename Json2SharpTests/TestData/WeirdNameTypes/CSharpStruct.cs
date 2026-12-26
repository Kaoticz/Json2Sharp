using System.Text.Json.Serialization;

public readonly struct Root
{
    [JsonPropertyName("snake_case")]
    public required int SnakeCase { get; init; }

    [JsonPropertyName("camelCase")]
    public required int CamelCase { get; init; }

    [JsonPropertyName("PascalCase")]
    public required int PascalCase { get; init; }

    [JsonPropertyName("SCREAMINGCASE")]
    public required int Screamingcase { get; init; }

    [JsonPropertyName("SCREAMING_SNAKE")]
    public required int ScreamingSnake { get; init; }

    [JsonPropertyName("kebab-case")]
    public required int KebabCase { get; init; }

    [JsonPropertyName("Pascal_Snake")]
    public required int PascalSnake { get; init; }

    [JsonPropertyName("snake_case:colon")]
    public required int SnakeCaseColon { get; init; }

    [JsonPropertyName("camelCase:colon")]
    public required int CamelCaseColon { get; init; }

    [JsonPropertyName("PascalCase:Colon")]
    public required int PascalCaseColon { get; init; }

    [JsonPropertyName("SCREAMINGCASE:COLON")]
    public required int ScreamingcaseColon { get; init; }

    [JsonPropertyName("SCREAMING_SNAKE:COLON")]
    public required int ScreamingSnakeColon { get; init; }

    [JsonPropertyName("kebab-case:colon")]
    public required int KebabCaseColon { get; init; }

    [JsonPropertyName("Pascal_Snake:Colon")]
    public required int PascalSnakeColon { get; init; }

    [JsonPropertyName("colon:object")]
    public required ColonObject ColonObject { get; init; }

    [JsonPropertyName("snake.dot")]
    public required int SnakeDot { get; init; }

    [JsonPropertyName("snake@at")]
    public required int SnakeAt { get; init; }

    [JsonPropertyName("snake#hash")]
    public required int SnakeHash { get; init; }

    [JsonPropertyName("snake$dollar")]
    public required int SnakeDollar { get; init; }

    [JsonPropertyName("snake%percentage")]
    public required int SnakePercentage { get; init; }

    [JsonPropertyName("snake&ampersand")]
    public required int SnakeAmpersand { get; init; }

    [JsonPropertyName("snake*asterisk")]
    public required int SnakeAsterisk { get; init; }

    [JsonPropertyName("1-weird-name")]
    public required string _1WeirdName { get; init; }

    [JsonPropertyName("class")]
    public required string Class { get; init; }

    [JsonPropertyName("for")]
    public required string For { get; init; }
}

public readonly struct ColonObject
{
    [JsonPropertyName("normal_prop")]
    public required int NormalProp { get; init; }

    [JsonPropertyName("nested:colon")]
    public required int NestedColon { get; init; }
}
