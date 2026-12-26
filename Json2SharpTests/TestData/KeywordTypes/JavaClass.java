import com.fasterxml.jackson.annotation.JsonProperty;

public class Root {
    @JsonProperty("class")
    private String classValue;

    @JsonProperty("for")
    private String forValue;

    @JsonProperty("1_number")
    private String _1Number;

    public String getClassValue() {
        return classValue;
    }

    public void setClassValue(String classValue) {
        this.classValue = classValue;
    }

    public String getForValue() {
        return forValue;
    }

    public void setForValue(String forValue) {
        this.forValue = forValue;
    }

    public String get_1Number() {
        return _1Number;
    }

    public void set_1Number(String _1Number) {
        this._1Number = _1Number;
    }
}
