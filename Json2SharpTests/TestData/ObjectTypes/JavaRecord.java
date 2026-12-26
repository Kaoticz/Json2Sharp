import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.List;

public record Root(
    @JsonProperty("null_thing") Object nullThing,
    @JsonProperty("empty_thing") Object emptyThing,
    @JsonProperty("thing") Thing thing,
    @JsonProperty("simple_object") SimpleObject simpleObject,
    @JsonProperty("nested_object") NestedObject nestedObject
) {}

public record Thing(
    @JsonProperty("text") String text,
    @JsonProperty("number") Integer number,
    @JsonProperty("int_array") List<Integer> intArray,
    @JsonProperty("prop_base:colon") Integer propBaseColon,
    @JsonProperty("prop_custom:colon") PropCustomColon propCustomColon
) {}

public record PropCustomColon(
    @JsonProperty("blep") String blep
) {}

public record SimpleObject(
    @JsonProperty("text") String text
) {}

public record NestedObject(
    @JsonProperty("id") Integer id,
    @JsonProperty("data") Data data
) {}

public record Data(
    @JsonProperty("text") String text
) {}
