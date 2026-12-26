import com.fasterxml.jackson.annotation.JsonProperty;

public class Root {
    @JsonProperty("snake_case")
    private Integer snakeCase;

    @JsonProperty("camelCase")
    private Integer camelCase;

    @JsonProperty("PascalCase")
    private Integer pascalCase;

    @JsonProperty("SCREAMINGCASE")
    private Integer screamingcase;

    @JsonProperty("SCREAMING_SNAKE")
    private Integer screamingSnake;

    @JsonProperty("kebab-case")
    private Integer kebabCase;

    @JsonProperty("Pascal_Snake")
    private Integer pascalSnake;

    @JsonProperty("snake_case:colon")
    private Integer snakeCaseColon;

    @JsonProperty("camelCase:colon")
    private Integer camelCaseColon;

    @JsonProperty("PascalCase:Colon")
    private Integer pascalCaseColon;

    @JsonProperty("SCREAMINGCASE:COLON")
    private Integer screamingcaseColon;

    @JsonProperty("SCREAMING_SNAKE:COLON")
    private Integer screamingSnakeColon;

    @JsonProperty("kebab-case:colon")
    private Integer kebabCaseColon;

    @JsonProperty("Pascal_Snake:Colon")
    private Integer pascalSnakeColon;

    @JsonProperty("colon:object")
    private ColonObject colonObject;

    @JsonProperty("snake.dot")
    private Integer snakeDot;

    @JsonProperty("snake@at")
    private Integer snakeAt;

    @JsonProperty("snake#hash")
    private Integer snakeHash;

    @JsonProperty("snake$dollar")
    private Integer snakeDollar;

    @JsonProperty("snake%percentage")
    private Integer snakePercentage;

    @JsonProperty("snake&ampersand")
    private Integer snakeAmpersand;

    @JsonProperty("snake*asterisk")
    private Integer snakeAsterisk;

    @JsonProperty("1-weird-name")
    private String _1WeirdName;

    @JsonProperty("class")
    private String classValue;

    @JsonProperty("for")
    private String forValue;

    public Integer getSnakeCase() {
        return snakeCase;
    }

    public void setSnakeCase(Integer snakeCase) {
        this.snakeCase = snakeCase;
    }

    public Integer getCamelCase() {
        return camelCase;
    }

    public void setCamelCase(Integer camelCase) {
        this.camelCase = camelCase;
    }

    public Integer getPascalCase() {
        return pascalCase;
    }

    public void setPascalCase(Integer pascalCase) {
        this.pascalCase = pascalCase;
    }

    public Integer getScreamingcase() {
        return screamingcase;
    }

    public void setScreamingcase(Integer screamingcase) {
        this.screamingcase = screamingcase;
    }

    public Integer getScreamingSnake() {
        return screamingSnake;
    }

    public void setScreamingSnake(Integer screamingSnake) {
        this.screamingSnake = screamingSnake;
    }

    public Integer getKebabCase() {
        return kebabCase;
    }

    public void setKebabCase(Integer kebabCase) {
        this.kebabCase = kebabCase;
    }

    public Integer getPascalSnake() {
        return pascalSnake;
    }

    public void setPascalSnake(Integer pascalSnake) {
        this.pascalSnake = pascalSnake;
    }

    public Integer getSnakeCaseColon() {
        return snakeCaseColon;
    }

    public void setSnakeCaseColon(Integer snakeCaseColon) {
        this.snakeCaseColon = snakeCaseColon;
    }

    public Integer getCamelCaseColon() {
        return camelCaseColon;
    }

    public void setCamelCaseColon(Integer camelCaseColon) {
        this.camelCaseColon = camelCaseColon;
    }

    public Integer getPascalCaseColon() {
        return pascalCaseColon;
    }

    public void setPascalCaseColon(Integer pascalCaseColon) {
        this.pascalCaseColon = pascalCaseColon;
    }

    public Integer getScreamingcaseColon() {
        return screamingcaseColon;
    }

    public void setScreamingcaseColon(Integer screamingcaseColon) {
        this.screamingcaseColon = screamingcaseColon;
    }

    public Integer getScreamingSnakeColon() {
        return screamingSnakeColon;
    }

    public void setScreamingSnakeColon(Integer screamingSnakeColon) {
        this.screamingSnakeColon = screamingSnakeColon;
    }

    public Integer getKebabCaseColon() {
        return kebabCaseColon;
    }

    public void setKebabCaseColon(Integer kebabCaseColon) {
        this.kebabCaseColon = kebabCaseColon;
    }

    public Integer getPascalSnakeColon() {
        return pascalSnakeColon;
    }

    public void setPascalSnakeColon(Integer pascalSnakeColon) {
        this.pascalSnakeColon = pascalSnakeColon;
    }

    public ColonObject getColonObject() {
        return colonObject;
    }

    public void setColonObject(ColonObject colonObject) {
        this.colonObject = colonObject;
    }

    public Integer getSnakeDot() {
        return snakeDot;
    }

    public void setSnakeDot(Integer snakeDot) {
        this.snakeDot = snakeDot;
    }

    public Integer getSnakeAt() {
        return snakeAt;
    }

    public void setSnakeAt(Integer snakeAt) {
        this.snakeAt = snakeAt;
    }

    public Integer getSnakeHash() {
        return snakeHash;
    }

    public void setSnakeHash(Integer snakeHash) {
        this.snakeHash = snakeHash;
    }

    public Integer getSnakeDollar() {
        return snakeDollar;
    }

    public void setSnakeDollar(Integer snakeDollar) {
        this.snakeDollar = snakeDollar;
    }

    public Integer getSnakePercentage() {
        return snakePercentage;
    }

    public void setSnakePercentage(Integer snakePercentage) {
        this.snakePercentage = snakePercentage;
    }

    public Integer getSnakeAmpersand() {
        return snakeAmpersand;
    }

    public void setSnakeAmpersand(Integer snakeAmpersand) {
        this.snakeAmpersand = snakeAmpersand;
    }

    public Integer getSnakeAsterisk() {
        return snakeAsterisk;
    }

    public void setSnakeAsterisk(Integer snakeAsterisk) {
        this.snakeAsterisk = snakeAsterisk;
    }

    public String get_1WeirdName() {
        return _1WeirdName;
    }

    public void set_1WeirdName(String _1WeirdName) {
        this._1WeirdName = _1WeirdName;
    }

    public String getClassValue() {
        return classValue;
    }

    public void setClassValue(String classValue) {
        this.classValue = classValue;
    }

    public String getForValue() {
        return forValue;
    }

    public void setForValue(String forValue) {
        this.forValue = forValue;
    }
}

public class ColonObject {
    @JsonProperty("normal_prop")
    private Integer normalProp;

    @JsonProperty("nested:colon")
    private Integer nestedColon;

    public Integer getNormalProp() {
        return normalProp;
    }

    public void setNormalProp(Integer normalProp) {
        this.normalProp = normalProp;
    }

    public Integer getNestedColon() {
        return nestedColon;
    }

    public void setNestedColon(Integer nestedColon) {
        this.nestedColon = nestedColon;
    }
}
