import com.fasterxml.jackson.annotation.JsonProperty;

public record Root(
    @JsonProperty("float") Double floatValue,
    @JsonProperty("double") Double doubleValue,
    @JsonProperty("decimal") Double decimal,
    @JsonProperty("nullable_float") Object nullableFloat,
    @JsonProperty("float_number") Double floatNumber,
    @JsonProperty("double_number") Double doubleNumber,
    @JsonProperty("decimal_number") Double decimalNumber
) {}
