import kotlinx.serialization.Serializable
import kotlinx.serialization.SerialName

@Serializable
data class Root(
    @SerialName("snake_case") val snakeCase: Int,
    @SerialName("camelCase") val camelCase: Int,
    @SerialName("PascalCase") val pascalCase: Int,
    @SerialName("SCREAMINGCASE") val screamingcase: Int,
    @SerialName("SCREAMING_SNAKE") val screamingSnake: Int,
    @SerialName("kebab-case") val kebabCase: Int,
    @SerialName("Pascal_Snake") val pascalSnake: Int,
    @SerialName("snake_case:colon") val snakeCaseColon: Int,
    @SerialName("camelCase:colon") val camelCaseColon: Int,
    @SerialName("PascalCase:Colon") val pascalCaseColon: Int,
    @SerialName("SCREAMINGCASE:COLON") val screamingcaseColon: Int,
    @SerialName("SCREAMING_SNAKE:COLON") val screamingSnakeColon: Int,
    @SerialName("kebab-case:colon") val kebabCaseColon: Int,
    @SerialName("Pascal_Snake:Colon") val pascalSnakeColon: Int,
    @SerialName("colon:object") val colonObject: ColonObject,
    @SerialName("snake.dot") val snakeDot: Int,
    @SerialName("snake@at") val snakeAt: Int,
    @SerialName("snake#hash") val snakeHash: Int,
    @SerialName("snake\$dollar") val snakeDollar: Int,
    @SerialName("snake%percentage") val snakePercentage: Int,
    @SerialName("snake&ampersand") val snakeAmpersand: Int,
    @SerialName("snake*asterisk") val snakeAsterisk: Int,
    @SerialName("1-weird-name") val _1WeirdName: String,
    @SerialName("class") val `class`: String,
    @SerialName("for") val `for`: String
)

@Serializable
data class ColonObject(
    @SerialName("normal_prop") val normalProp: Int,
    @SerialName("nested:colon") val nestedColon: Int
)
