import com.fasterxml.jackson.annotation.JsonProperty;

public class Root {
    @JsonProperty("bool")
    private Boolean bool;

    @JsonProperty("nullable_bool")
    private Object nullableBool;

    @JsonProperty("true_bool")
    private Boolean trueBool;

    @JsonProperty("false_bool")
    private Boolean falseBool;

    public Boolean getBool() {
        return bool;
    }

    public void setBool(Boolean bool) {
        this.bool = bool;
    }

    public Object getNullableBool() {
        return nullableBool;
    }

    public void setNullableBool(Object nullableBool) {
        this.nullableBool = nullableBool;
    }

    public Boolean getTrueBool() {
        return trueBool;
    }

    public void setTrueBool(Boolean trueBool) {
        this.trueBool = trueBool;
    }

    public Boolean getFalseBool() {
        return falseBool;
    }

    public void setFalseBool(Boolean falseBool) {
        this.falseBool = falseBool;
    }
}
