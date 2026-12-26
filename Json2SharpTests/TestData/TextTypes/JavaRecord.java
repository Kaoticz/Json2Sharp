import com.fasterxml.jackson.annotation.JsonProperty;
import java.time.Duration;
import java.time.OffsetDateTime;
import java.util.List;
import java.util.UUID;

public record Root(
    @JsonProperty("text") String text,
    @JsonProperty("empty_text") String emptyText,
    @JsonProperty("nullable_text") Object nullableText,
    @JsonProperty("timespan") Duration timespan,
    @JsonProperty("timespans") List<Duration> timespans,
    @JsonProperty("nullable_timespans") List<Duration> nullableTimespans,
    @JsonProperty("date_time_offset") OffsetDateTime dateTimeOffset,
    @JsonProperty("date_time_offset_array") List<OffsetDateTime> dateTimeOffsetArray,
    @JsonProperty("date_time_offset_nullable_array") List<OffsetDateTime> dateTimeOffsetNullableArray,
    @JsonProperty("id") UUID id,
    @JsonProperty("ids") List<UUID> ids,
    @JsonProperty("nullable_ids") List<UUID> nullableIds
) {}
