import com.fasterxml.jackson.annotation.JsonProperty;
import java.math.BigInteger;

public class Root {
    @JsonProperty("int")
    private Integer intValue;

    @JsonProperty("long")
    private Long longValue;

    @JsonProperty("nullable_int")
    private Object nullableInt;

    @JsonProperty("int_number")
    private Integer intNumber;

    @JsonProperty("uint_number")
    private Long uintNumber;

    @JsonProperty("long_number")
    private Long longNumber;

    @JsonProperty("ulong_number")
    private BigInteger ulongNumber;

    @JsonProperty("big_int")
    private BigInteger bigInt;

    public Integer getIntValue() {
        return intValue;
    }

    public void setIntValue(Integer intValue) {
        this.intValue = intValue;
    }

    public Long getLongValue() {
        return longValue;
    }

    public void setLongValue(Long longValue) {
        this.longValue = longValue;
    }

    public Object getNullableInt() {
        return nullableInt;
    }

    public void setNullableInt(Object nullableInt) {
        this.nullableInt = nullableInt;
    }

    public Integer getIntNumber() {
        return intNumber;
    }

    public void setIntNumber(Integer intNumber) {
        this.intNumber = intNumber;
    }

    public Long getUintNumber() {
        return uintNumber;
    }

    public void setUintNumber(Long uintNumber) {
        this.uintNumber = uintNumber;
    }

    public Long getLongNumber() {
        return longNumber;
    }

    public void setLongNumber(Long longNumber) {
        this.longNumber = longNumber;
    }

    public BigInteger getUlongNumber() {
        return ulongNumber;
    }

    public void setUlongNumber(BigInteger ulongNumber) {
        this.ulongNumber = ulongNumber;
    }

    public BigInteger getBigInt() {
        return bigInt;
    }

    public void setBigInt(BigInteger bigInt) {
        this.bigInt = bigInt;
    }
}
