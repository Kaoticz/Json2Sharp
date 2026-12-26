import com.fasterxml.jackson.annotation.JsonProperty;

public class Root {
    @JsonProperty("float")
    private Double floatValue;

    @JsonProperty("double")
    private Double doubleValue;

    @JsonProperty("decimal")
    private Double decimal;

    @JsonProperty("nullable_float")
    private Object nullableFloat;

    @JsonProperty("float_number")
    private Double floatNumber;

    @JsonProperty("double_number")
    private Double doubleNumber;

    @JsonProperty("decimal_number")
    private Double decimalNumber;

    public Double getFloatValue() {
        return floatValue;
    }

    public void setFloatValue(Double floatValue) {
        this.floatValue = floatValue;
    }

    public Double getDoubleValue() {
        return doubleValue;
    }

    public void setDoubleValue(Double doubleValue) {
        this.doubleValue = doubleValue;
    }

    public Double getDecimal() {
        return decimal;
    }

    public void setDecimal(Double decimal) {
        this.decimal = decimal;
    }

    public Object getNullableFloat() {
        return nullableFloat;
    }

    public void setNullableFloat(Object nullableFloat) {
        this.nullableFloat = nullableFloat;
    }

    public Double getFloatNumber() {
        return floatNumber;
    }

    public void setFloatNumber(Double floatNumber) {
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
