import com.fasterxml.jackson.annotation.JsonProperty;
import java.time.Duration;
import java.time.OffsetDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.UUID;

public class custom_handle_types {
    @JsonProperty("id")
    private UUID id;

    @JsonProperty("date")
    private OffsetDateTime date;

    @JsonProperty("duration")
    private Duration duration;

    @JsonProperty("null_thing")
    private Object nullThing;

    @JsonProperty("empty_thing")
    private Object emptyThing;

    @JsonProperty("thing")
    private List<thing> thing = new ArrayList<>();

    public UUID getId() {
        return id;
    }

    public void setId(UUID id) {
        this.id = id;
    }

    public OffsetDateTime getDate() {
        return date;
    }

    public void setDate(OffsetDateTime date) {
        this.date = date;
    }

    public Duration getDuration() {
        return duration;
    }

    public void setDuration(Duration duration) {
        this.duration = duration;
    }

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

    public List<thing> getThing() {
        return thing;
    }

    public void setThing(List<thing> thing) {
        this.thing = thing;
    }
}

public class thing {
    @JsonProperty("text")
    private String text;

    @JsonProperty("number")
    private Integer number;

    @JsonProperty("int_array")
    private List<Integer> intArray = new ArrayList<>();

    @JsonProperty("prop_base:colon")
    private Integer propBaseColon;

    @JsonProperty("prop_custom:colon")
    private prop_custom_colon propCustomColon;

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

    public prop_custom_colon getPropCustomColon() {
        return propCustomColon;
    }

    public void setPropCustomColon(prop_custom_colon propCustomColon) {
        this.propCustomColon = propCustomColon;
    }
}

public class prop_custom_colon {
    @JsonProperty("blep")
    private String blep;

    public String getBlep() {
        return blep;
    }

    public void setBlep(String blep) {
        this.blep = blep;
    }
}
