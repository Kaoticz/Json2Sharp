import com.fasterxml.jackson.annotation.JsonProperty;
import java.time.Duration;
import java.time.OffsetDateTime;
import java.util.List;
import java.util.UUID;

public record custom_handle_types(
    @JsonProperty("id") UUID id,
    @JsonProperty("date") OffsetDateTime date,
    @JsonProperty("duration") Duration duration,
    @JsonProperty("null_thing") Object nullThing,
    @JsonProperty("empty_thing") Object emptyThing,
    @JsonProperty("thing") List<thing> thing
) {}

public record thing(
    @JsonProperty("text") String text,
    @JsonProperty("number") Integer number,
    @JsonProperty("int_array") List<Integer> intArray,
    @JsonProperty("prop_base:colon") Integer propBaseColon,
    @JsonProperty("prop_custom:colon") prop_custom_colon propCustomColon
) {}

public record prop_custom_colon(
    @JsonProperty("blep") String blep
) {}
