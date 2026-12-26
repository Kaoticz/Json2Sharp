import com.fasterxml.jackson.annotation.JsonProperty;

public record Root(
    @JsonProperty("snake_case") Integer snakeCase,
    @JsonProperty("camelCase") Integer camelCase,
    @JsonProperty("PascalCase") Integer pascalCase,
    @JsonProperty("SCREAMINGCASE") Integer screamingcase,
    @JsonProperty("SCREAMING_SNAKE") Integer screamingSnake,
    @JsonProperty("kebab-case") Integer kebabCase,
    @JsonProperty("Pascal_Snake") Integer pascalSnake,
    @JsonProperty("snake_case:colon") Integer snakeCaseColon,
    @JsonProperty("camelCase:colon") Integer camelCaseColon,
    @JsonProperty("PascalCase:Colon") Integer pascalCaseColon,
    @JsonProperty("SCREAMINGCASE:COLON") Integer screamingcaseColon,
    @JsonProperty("SCREAMING_SNAKE:COLON") Integer screamingSnakeColon,
    @JsonProperty("kebab-case:colon") Integer kebabCaseColon,
    @JsonProperty("Pascal_Snake:Colon") Integer pascalSnakeColon,
    @JsonProperty("colon:object") ColonObject colonObject,
    @JsonProperty("snake.dot") Integer snakeDot,
    @JsonProperty("snake@at") Integer snakeAt,
    @JsonProperty("snake#hash") Integer snakeHash,
    @JsonProperty("snake$dollar") Integer snakeDollar,
    @JsonProperty("snake%percentage") Integer snakePercentage,
    @JsonProperty("snake&ampersand") Integer snakeAmpersand,
    @JsonProperty("snake*asterisk") Integer snakeAsterisk,
    @JsonProperty("1-weird-name") String _1WeirdName,
    @JsonProperty("class") String classValue,
    @JsonProperty("for") String forValue
) {}

public record ColonObject(
    @JsonProperty("normal_prop") Integer normalProp,
    @JsonProperty("nested:colon") Integer nestedColon
) {}
