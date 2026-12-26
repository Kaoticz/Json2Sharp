import com.fasterxml.jackson.annotation.JsonProperty;
import java.math.BigInteger;

public record Root(
    @JsonProperty("int") Integer intValue,
    @JsonProperty("long") Long longValue,
    @JsonProperty("nullable_int") Object nullableInt,
    @JsonProperty("int_number") Integer intNumber,
    @JsonProperty("uint_number") Long uintNumber,
    @JsonProperty("long_number") Long longNumber,
    @JsonProperty("ulong_number") BigInteger ulongNumber,
    @JsonProperty("big_int") BigInteger bigInt
) {}
