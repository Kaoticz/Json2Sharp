import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.List;

public record Root(
    @JsonProperty("empty_array") List<Object> emptyArray,
    @JsonProperty("int_array") List<Integer> intArray,
    @JsonProperty("nullable_int_array") List<Integer> nullableIntArray,
    @JsonProperty("float_array") List<Double> floatArray,
    @JsonProperty("nullable_float_array") List<Double> nullableFloatArray,
    @JsonProperty("string_array") List<String> stringArray,
    @JsonProperty("nullable_string_array") List<String> nullableStringArray,
    @JsonProperty("mixed_array") List<Object> mixedArray,
    @JsonProperty("nullable_mixed_array") List<Object> nullableMixedArray,
    @JsonProperty("thing_array") List<ThingArray> thingArray,
    @JsonProperty("nullable_thing_array") List<NullableThingArray> nullableThingArray,
    @JsonProperty("null_array") List<Object> nullArray,
    @JsonProperty("objects_array") List<ObjectsArray> objectsArray,
    @JsonProperty("nullable_objects_array") List<NullableObjectsArray> nullableObjectsArray
) {}

public record ThingArray(
    @JsonProperty("text") String text
) {}

public record NullableThingArray(
    @JsonProperty("text") String text
) {}

public record ObjectsArray(
    @JsonProperty("text") String text,
    @JsonProperty("id") Integer id
) {}

public record NullableObjectsArray(
    @JsonProperty("text") String text,
    @JsonProperty("id") Integer id
) {}
