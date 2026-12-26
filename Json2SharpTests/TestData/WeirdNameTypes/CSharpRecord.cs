using System.Text.Json.Serialization;

public sealed record Root(
    [property: JsonPropertyName("snake_case")] int SnakeCase,
    [property: JsonPropertyName("camelCase")] int CamelCase,
    [property: JsonPropertyName("PascalCase")] int PascalCase,
    [property: JsonPropertyName("SCREAMINGCASE")] int Screamingcase,
    [property: JsonPropertyName("SCREAMING_SNAKE")] int ScreamingSnake,
    [property: JsonPropertyName("kebab-case")] int KebabCase,
    [property: JsonPropertyName("Pascal_Snake")] int PascalSnake,
    [property: JsonPropertyName("snake_case:colon")] int SnakeCaseColon,
    [property: JsonPropertyName("camelCase:colon")] int CamelCaseColon,
    [property: JsonPropertyName("PascalCase:Colon")] int PascalCaseColon,
    [property: JsonPropertyName("SCREAMINGCASE:COLON")] int ScreamingcaseColon,
    [property: JsonPropertyName("SCREAMING_SNAKE:COLON")] int ScreamingSnakeColon,
    [property: JsonPropertyName("kebab-case:colon")] int KebabCaseColon,
    [property: JsonPropertyName("Pascal_Snake:Colon")] int PascalSnakeColon,
    [property: JsonPropertyName("colon:object")] ColonObject ColonObject,
    [property: JsonPropertyName("snake.dot")] int SnakeDot,
    [property: JsonPropertyName("snake@at")] int SnakeAt,
    [property: JsonPropertyName("snake#hash")] int SnakeHash,
    [property: JsonPropertyName("snake$dollar")] int SnakeDollar,
    [property: JsonPropertyName("snake%percentage")] int SnakePercentage,
    [property: JsonPropertyName("snake&ampersand")] int SnakeAmpersand,
    [property: JsonPropertyName("snake*asterisk")] int SnakeAsterisk,
    [property: JsonPropertyName("1-weird-name")] string _1WeirdName,
    [property: JsonPropertyName("class")] string Class,
    [property: JsonPropertyName("for")] string For
);

public sealed record ColonObject(
    [property: JsonPropertyName("normal_prop")] int NormalProp,
    [property: JsonPropertyName("nested:colon")] int NestedColon
);
