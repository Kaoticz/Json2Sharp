import com.fasterxml.jackson.annotation.JsonProperty;

public record Root(
    @JsonProperty("bool") Boolean bool,
    @JsonProperty("nullable_bool") Object nullableBool,
    @JsonProperty("true_bool") Boolean trueBool,
    @JsonProperty("false_bool") Boolean falseBool
) {}
