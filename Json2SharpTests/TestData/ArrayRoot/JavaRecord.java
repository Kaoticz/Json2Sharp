import com.fasterxml.jackson.annotation.JsonProperty;

public record Root(
    @JsonProperty("id") Integer id,
    @JsonProperty("number") Integer number,
    @JsonProperty("name") String name
) {}
