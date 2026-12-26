import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.ArrayList;
import java.util.List;

public class Root {
    @JsonProperty("null_thing")
    private Object nullThing;

    @JsonProperty("empty_thing")
    private Object emptyThing;

    @JsonProperty("thing")
    private Thing thing;

    @JsonProperty("simple_object")
    private SimpleObject simpleObject;

    @JsonProperty("nested_object")
    private NestedObject nestedObject;

    public Object getNullThing() {
        return nullThing;
    }

    public void setNullThing(Object nullThing) {
        this.nullThing = nullThing;
    }

    public Object getEmptyThing() {
        return emptyThing;
    }

    public void setEmptyThing(Object emptyThing) {
        this.emptyThing = emptyThing;
    }

    public Thing getThing() {
        return thing;
    }

    public void setThing(Thing thing) {
        this.thing = thing;
    }

    public SimpleObject getSimpleObject() {
        return simpleObject;
    }

    public void setSimpleObject(SimpleObject simpleObject) {
        this.simpleObject = simpleObject;
    }

    public NestedObject getNestedObject() {
        return nestedObject;
    }

    public void setNestedObject(NestedObject nestedObject) {
        this.nestedObject = nestedObject;
    }
}

public class Thing {
    @JsonProperty("text")
    private String text;

    @JsonProperty("number")
    private Integer number;

    @JsonProperty("int_array")
    private List<Integer> intArray = new ArrayList<>();

    @JsonProperty("prop_base:colon")
    private Integer propBaseColon;

    @JsonProperty("prop_custom:colon")
    private PropCustomColon propCustomColon;

    public String getText() {
        return text;
    }

    public void setText(String text) {
        this.text = text;
    }

    public Integer getNumber() {
        return number;
    }

    public void setNumber(Integer number) {
        this.number = number;
    }

    public List<Integer> getIntArray() {
        return intArray;
    }

    public void setIntArray(List<Integer> intArray) {
        this.intArray = intArray;
    }

    public Integer getPropBaseColon() {
        return propBaseColon;
    }

    public void setPropBaseColon(Integer propBaseColon) {
        this.propBaseColon = propBaseColon;
    }

    public PropCustomColon getPropCustomColon() {
        return propCustomColon;
    }

    public void setPropCustomColon(PropCustomColon propCustomColon) {
        this.propCustomColon = propCustomColon;
    }
}

public class PropCustomColon {
    @JsonProperty("blep")
    private String blep;

    public String getBlep() {
        return blep;
    }

    public void setBlep(String blep) {
        this.blep = blep;
    }
}

public class SimpleObject {
    @JsonProperty("text")
    private String text;

    public String getText() {
        return text;
    }

    public void setText(String text) {
        this.text = text;
    }
}

public class NestedObject {
    @JsonProperty("id")
    private Integer id;

    @JsonProperty("data")
    private Data data;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public Data getData() {
        return data;
    }

    public void setData(Data data) {
        this.data = data;
    }
}

public class Data {
    @JsonProperty("text")
    private String text;

    public String getText() {
        return text;
    }

    public void setText(String text) {
        this.text = text;
    }
}
