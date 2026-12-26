import com.fasterxml.jackson.annotation.JsonProperty;
import java.math.BigInteger;
import java.time.Duration;
import java.time.OffsetDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.UUID;

public class Root {
    @JsonProperty("by_date")
    private Map<String, ByDateItem> byDate = new HashMap<>();

    @JsonProperty("by_instant")
    private Map<String, Double> byInstant = new HashMap<>();

    @JsonProperty("by_guid")
    private Map<String, OffsetDateTime> byGuid = new HashMap<>();

    @JsonProperty("by_number")
    private Map<String, UUID> byNumber = new HashMap<>();

    @JsonProperty("nullable_values")
    private Map<String, Duration> nullableValues = new HashMap<>();

    @JsonProperty("of_arrays")
    private Map<String, List<OfArraysItem>> ofArrays = new HashMap<>();

    @JsonProperty("in_array")
    private List<Map<String, InArrayItem>> inArray = new ArrayList<>();

    @JsonProperty("nested")
    private Map<String, Map<String, Map<String, List<List<BigInteger>>>>> nested = new HashMap<>();

    @JsonProperty("one_name")
    private OneName oneName;

    @JsonProperty("mixed")
    private Mixed mixed;

    public Map<String, ByDateItem> getByDate() {
        return byDate;
    }

    public void setByDate(Map<String, ByDateItem> byDate) {
        this.byDate = byDate;
    }

    public Map<String, Double> getByInstant() {
        return byInstant;
    }

    public void setByInstant(Map<String, Double> byInstant) {
        this.byInstant = byInstant;
    }

    public Map<String, OffsetDateTime> getByGuid() {
        return byGuid;
    }

    public void setByGuid(Map<String, OffsetDateTime> byGuid) {
        this.byGuid = byGuid;
    }

    public Map<String, UUID> getByNumber() {
        return byNumber;
    }

    public void setByNumber(Map<String, UUID> byNumber) {
        this.byNumber = byNumber;
    }

    public Map<String, Duration> getNullableValues() {
        return nullableValues;
    }

    public void setNullableValues(Map<String, Duration> nullableValues) {
        this.nullableValues = nullableValues;
    }

    public Map<String, List<OfArraysItem>> getOfArrays() {
        return ofArrays;
    }

    public void setOfArrays(Map<String, List<OfArraysItem>> ofArrays) {
        this.ofArrays = ofArrays;
    }

    public List<Map<String, InArrayItem>> getInArray() {
        return inArray;
    }

    public void setInArray(List<Map<String, InArrayItem>> inArray) {
        this.inArray = inArray;
    }

    public Map<String, Map<String, Map<String, List<List<BigInteger>>>>> getNested() {
        return nested;
    }

    public void setNested(Map<String, Map<String, Map<String, List<List<BigInteger>>>>> nested) {
        this.nested = nested;
    }

    public OneName getOneName() {
        return oneName;
    }

    public void setOneName(OneName oneName) {
        this.oneName = oneName;
    }

    public Mixed getMixed() {
        return mixed;
    }

    public void setMixed(Mixed mixed) {
        this.mixed = mixed;
    }
}

public class ByDateItem {
    @JsonProperty("amount")
    private Integer amount;

    @JsonProperty("note")
    private String note;

    @JsonProperty("tags")
    private List<String> tags = new ArrayList<>();

    public Integer getAmount() {
        return amount;
    }

    public void setAmount(Integer amount) {
        this.amount = amount;
    }

    public String getNote() {
        return note;
    }

    public void setNote(String note) {
        this.note = note;
    }

    public List<String> getTags() {
        return tags;
    }

    public void setTags(List<String> tags) {
        this.tags = tags;
    }
}

public class OfArraysItem {
    @JsonProperty("x")
    private Integer x;

    public Integer getX() {
        return x;
    }

    public void setX(Integer x) {
        this.x = x;
    }
}

public class InArrayItem {
    @JsonProperty("y")
    private Integer y;

    public Integer getY() {
        return y;
    }

    public void setY(Integer y) {
        this.y = y;
    }
}

public class OneName {
    @JsonProperty("1")
    private Integer _1;

    @JsonProperty("a2")
    private Integer a2;

    public Integer get_1() {
        return _1;
    }

    public void set_1(Integer _1) {
        this._1 = _1;
    }

    public Integer getA2() {
        return a2;
    }

    public void setA2(Integer a2) {
        this.a2 = a2;
    }
}

public class Mixed {
    @JsonProperty("1")
    private Integer _1;

    @JsonProperty("2")
    private String _2;

    public Integer get_1() {
        return _1;
    }

    public void set_1(Integer _1) {
        this._1 = _1;
    }

    public String get_2() {
        return _2;
    }

    public void set_2(String _2) {
        this._2 = _2;
    }
}
