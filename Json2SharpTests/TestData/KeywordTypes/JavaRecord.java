import com.fasterxml.jackson.annotation.JsonProperty;

public record Root(
    @JsonProperty("class") String classValue,
    @JsonProperty("for") String forValue,
    @JsonProperty("1_number") String _1Number
) {}
