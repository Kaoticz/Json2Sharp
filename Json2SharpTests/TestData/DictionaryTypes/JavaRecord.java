import com.fasterxml.jackson.annotation.JsonProperty;
import java.math.BigInteger;
import java.time.Duration;
import java.time.OffsetDateTime;
import java.util.List;
import java.util.Map;
import java.util.UUID;

public record Root(
    @JsonProperty("by_date") Map<String, ByDateItem> byDate,
    @JsonProperty("by_instant") Map<String, Double> byInstant,
    @JsonProperty("by_guid") Map<String, OffsetDateTime> byGuid,
    @JsonProperty("by_number") Map<String, UUID> byNumber,
    @JsonProperty("nullable_values") Map<String, Duration> nullableValues,
    @JsonProperty("of_arrays") Map<String, List<OfArraysItem>> ofArrays,
    @JsonProperty("in_array") List<Map<String, InArrayItem>> inArray,
    @JsonProperty("nested") Map<String, Map<String, Map<String, List<List<BigInteger>>>>> nested,
    @JsonProperty("one_name") OneName oneName,
    @JsonProperty("mixed") Mixed mixed
) {}

public record ByDateItem(
    @JsonProperty("amount") Integer amount,
    @JsonProperty("note") String note,
    @JsonProperty("tags") List<String> tags
) {}

public record OfArraysItem(
    @JsonProperty("x") Integer x
) {}

public record InArrayItem(
    @JsonProperty("y") Integer y
) {}

public record OneName(
    @JsonProperty("1") Integer _1,
    @JsonProperty("a2") Integer a2
) {}

public record Mixed(
    @JsonProperty("1") Integer _1,
    @JsonProperty("2") String _2
) {}
