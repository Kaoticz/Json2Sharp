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
    @JsonProperty("thing_array") List<ThingArrayItem> thingArray,
    @JsonProperty("nullable_thing_array") List<NullableThingArrayItem> nullableThingArray,
    @JsonProperty("null_array") List<Object> nullArray,
    @JsonProperty("objects_array") List<ObjectsArrayItem> objectsArray,
    @JsonProperty("nullable_objects_array") List<NullableObjectsArrayItem> nullableObjectsArray
) {}

public record ThingArrayItem(
    @JsonProperty("text") String text
) {}

public record NullableThingArrayItem(
    @JsonProperty("text") String text
) {}

public record ObjectsArrayItem(
    @JsonProperty("text") String text,
    @JsonProperty("id") Integer id
) {}

public record NullableObjectsArrayItem(
    @JsonProperty("text") String text,
    @JsonProperty("id") Integer id
) {}
