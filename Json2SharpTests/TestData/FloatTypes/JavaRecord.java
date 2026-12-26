import com.fasterxml.jackson.annotation.JsonProperty;

public record Root(
    @JsonProperty("float") Float floatValue,
    @JsonProperty("double") Float doubleValue,
    @JsonProperty("decimal") Float decimal,
    @JsonProperty("nullable_float") Object nullableFloat,
    @JsonProperty("float_number") Float floatNumber,
    @JsonProperty("double_number") Double doubleNumber,
    @JsonProperty("decimal_number") Double decimalNumber
) {}
