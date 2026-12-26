import com.fasterxml.jackson.annotation.JsonProperty;

public class Root {
    @JsonProperty("float")
    private Float floatValue;

    @JsonProperty("double")
    private Float doubleValue;

    @JsonProperty("decimal")
    private Float decimal;

    @JsonProperty("nullable_float")
    private Object nullableFloat;

    @JsonProperty("float_number")
    private Float floatNumber;

    @JsonProperty("double_number")
    private Double doubleNumber;

    @JsonProperty("decimal_number")
    private Double decimalNumber;

    public Float getFloatValue() {
        return floatValue;
    }

    public void setFloatValue(Float floatValue) {
        this.floatValue = floatValue;
    }

    public Float getDoubleValue() {
        return doubleValue;
    }

    public void setDoubleValue(Float doubleValue) {
        this.doubleValue = doubleValue;
    }

    public Float getDecimal() {
        return decimal;
    }

    public void setDecimal(Float decimal) {
        this.decimal = decimal;
    }

    public Object getNullableFloat() {
        return nullableFloat;
    }

    public void setNullableFloat(Object nullableFloat) {
        this.nullableFloat = nullableFloat;
    }

    public Float getFloatNumber() {
        return floatNumber;
    }

    public void setFloatNumber(Float floatNumber) {
        this.floatNumber = floatNumber;
    }

    public Double getDoubleNumber() {
        return doubleNumber;
    }

    public void setDoubleNumber(Double doubleNumber) {
        this.doubleNumber = doubleNumber;
    }

    public Double getDecimalNumber() {
        return decimalNumber;
    }

    public void setDecimalNumber(Double decimalNumber) {
        this.decimalNumber = decimalNumber;
    }
}
