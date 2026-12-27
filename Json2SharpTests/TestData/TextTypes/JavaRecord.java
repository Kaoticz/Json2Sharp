import com.fasterxml.jackson.annotation.JsonProperty;
import java.time.Duration;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.OffsetDateTime;
import java.util.List;
import java.util.UUID;

public record Root(
    @JsonProperty("text") String text,
    @JsonProperty("empty_text") String emptyText,
    @JsonProperty("nullable_text") Object nullableText,
    @JsonProperty("timespan") String timespan,
    @JsonProperty("timespans") List<String> timespans,
    @JsonProperty("nullable_timespans") List<String> nullableTimespans,
    @JsonProperty("date_time_offset") OffsetDateTime dateTimeOffset,
    @JsonProperty("date_time_offset_array") List<OffsetDateTime> dateTimeOffsetArray,
    @JsonProperty("date_time_offset_nullable_array") List<OffsetDateTime> dateTimeOffsetNullableArray,
    @JsonProperty("local_date") LocalDate localDate,
    @JsonProperty("local_dates") List<LocalDate> localDates,
    @JsonProperty("local_date_time") LocalDateTime localDateTime,
    @JsonProperty("local_date_times") List<LocalDateTime> localDateTimes,
    @JsonProperty("iso_duration") Duration isoDuration,
    @JsonProperty("iso_durations") List<Duration> isoDurations,
    @JsonProperty("id") UUID id,
    @JsonProperty("ids") List<UUID> ids,
    @JsonProperty("nullable_ids") List<UUID> nullableIds
) {}
