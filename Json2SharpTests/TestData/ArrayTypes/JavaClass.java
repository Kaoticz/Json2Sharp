import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.ArrayList;
import java.util.List;

public class Root {
    @JsonProperty("empty_array")
    private List<Object> emptyArray = new ArrayList<>();

    @JsonProperty("int_array")
    private List<Integer> intArray = new ArrayList<>();

    @JsonProperty("nullable_int_array")
    private List<Integer> nullableIntArray = new ArrayList<>();

    @JsonProperty("float_array")
    private List<Double> floatArray = new ArrayList<>();

    @JsonProperty("nullable_float_array")
    private List<Double> nullableFloatArray = new ArrayList<>();

    @JsonProperty("string_array")
    private List<String> stringArray = new ArrayList<>();

    @JsonProperty("nullable_string_array")
    private List<String> nullableStringArray = new ArrayList<>();

    @JsonProperty("mixed_array")
    private List<Object> mixedArray = new ArrayList<>();

    @JsonProperty("nullable_mixed_array")
    private List<Object> nullableMixedArray = new ArrayList<>();

    @JsonProperty("thing_array")
    private List<ThingArrayItem> thingArray = new ArrayList<>();

    @JsonProperty("nullable_thing_array")
    private List<NullableThingArrayItem> nullableThingArray = new ArrayList<>();

    @JsonProperty("null_array")
    private List<Object> nullArray = new ArrayList<>();

    @JsonProperty("objects_array")
    private List<ObjectsArrayItem> objectsArray = new ArrayList<>();

    @JsonProperty("nullable_objects_array")
    private List<NullableObjectsArrayItem> nullableObjectsArray = new ArrayList<>();

    public List<Object> getEmptyArray() {
        return emptyArray;
    }

    public void setEmptyArray(List<Object> emptyArray) {
        this.emptyArray = emptyArray;
    }

    public List<Integer> getIntArray() {
        return intArray;
    }

    public void setIntArray(List<Integer> intArray) {
        this.intArray = intArray;
    }

    public List<Integer> getNullableIntArray() {
        return nullableIntArray;
    }

    public void setNullableIntArray(List<Integer> nullableIntArray) {
        this.nullableIntArray = nullableIntArray;
    }

    public List<Double> getFloatArray() {
        return floatArray;
    }

    public void setFloatArray(List<Double> floatArray) {
        this.floatArray = floatArray;
    }

    public List<Double> getNullableFloatArray() {
        return nullableFloatArray;
    }

    public void setNullableFloatArray(List<Double> nullableFloatArray) {
        this.nullableFloatArray = nullableFloatArray;
    }

    public List<String> getStringArray() {
        return stringArray;
    }

    public void setStringArray(List<String> stringArray) {
        this.stringArray = stringArray;
    }

    public List<String> getNullableStringArray() {
        return nullableStringArray;
    }

    public void setNullableStringArray(List<String> nullableStringArray) {
        this.nullableStringArray = nullableStringArray;
    }

    public List<Object> getMixedArray() {
        return mixedArray;
    }

    public void setMixedArray(List<Object> mixedArray) {
        this.mixedArray = mixedArray;
    }

    public List<Object> getNullableMixedArray() {
        return nullableMixedArray;
    }

    public void setNullableMixedArray(List<Object> nullableMixedArray) {
        this.nullableMixedArray = nullableMixedArray;
    }

    public List<ThingArrayItem> getThingArray() {
        return thingArray;
    }

    public void setThingArray(List<ThingArrayItem> thingArray) {
        this.thingArray = thingArray;
    }

    public List<NullableThingArrayItem> getNullableThingArray() {
        return nullableThingArray;
    }

    public void setNullableThingArray(List<NullableThingArrayItem> nullableThingArray) {
        this.nullableThingArray = nullableThingArray;
    }

    public List<Object> getNullArray() {
        return nullArray;
    }

    public void setNullArray(List<Object> nullArray) {
        this.nullArray = nullArray;
    }

    public List<ObjectsArrayItem> getObjectsArray() {
        return objectsArray;
    }

    public void setObjectsArray(List<ObjectsArrayItem> objectsArray) {
        this.objectsArray = objectsArray;
    }

    public List<NullableObjectsArrayItem> getNullableObjectsArray() {
        return nullableObjectsArray;
    }

    public void setNullableObjectsArray(List<NullableObjectsArrayItem> nullableObjectsArray) {
        this.nullableObjectsArray = nullableObjectsArray;
    }
}

public class ThingArrayItem {
    @JsonProperty("text")
    private String text;

    public String getText() {
        return text;
    }

    public void setText(String text) {
        this.text = text;
    }
}

public class NullableThingArrayItem {
    @JsonProperty("text")
    private String text;

    public String getText() {
        return text;
    }

    public void setText(String text) {
        this.text = text;
    }
}

public class ObjectsArrayItem {
    @JsonProperty("text")
    private String text;

    @JsonProperty("id")
    private Integer id;

    public String getText() {
        return text;
    }

    public void setText(String text) {
        this.text = text;
    }

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }
}

public class NullableObjectsArrayItem {
    @JsonProperty("text")
    private String text;

    @JsonProperty("id")
    private Integer id;

    public String getText() {
        return text;
    }

    public void setText(String text) {
        this.text = text;
    }

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }
}
