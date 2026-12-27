import com.fasterxml.jackson.annotation.JsonProperty;
import java.time.Duration;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.OffsetDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.UUID;

public class Root {
    @JsonProperty("text")
    private String text;

    @JsonProperty("empty_text")
    private String emptyText;

    @JsonProperty("nullable_text")
    private Object nullableText;

    @JsonProperty("timespan")
    private String timespan;

    @JsonProperty("timespans")
    private List<String> timespans = new ArrayList<>();

    @JsonProperty("nullable_timespans")
    private List<String> nullableTimespans = new ArrayList<>();

    @JsonProperty("date_time_offset")
    private OffsetDateTime dateTimeOffset;

    @JsonProperty("date_time_offset_array")
    private List<OffsetDateTime> dateTimeOffsetArray = new ArrayList<>();

    @JsonProperty("date_time_offset_nullable_array")
    private List<OffsetDateTime> dateTimeOffsetNullableArray = new ArrayList<>();

    @JsonProperty("local_date")
    private LocalDate localDate;

    @JsonProperty("local_dates")
    private List<LocalDate> localDates = new ArrayList<>();

    @JsonProperty("local_date_time")
    private LocalDateTime localDateTime;

    @JsonProperty("local_date_times")
    private List<LocalDateTime> localDateTimes = new ArrayList<>();

    @JsonProperty("iso_duration")
    private Duration isoDuration;

    @JsonProperty("iso_durations")
    private List<Duration> isoDurations = new ArrayList<>();

    @JsonProperty("id")
    private UUID id;

    @JsonProperty("ids")
    private List<UUID> ids = new ArrayList<>();

    @JsonProperty("nullable_ids")
    private List<UUID> nullableIds = new ArrayList<>();

    public String getText() {
        return text;
    }

    public void setText(String text) {
        this.text = text;
    }

    public String getEmptyText() {
        return emptyText;
    }

    public void setEmptyText(String emptyText) {
        this.emptyText = emptyText;
    }

    public Object getNullableText() {
        return nullableText;
    }

    public void setNullableText(Object nullableText) {
        this.nullableText = nullableText;
    }

    public String getTimespan() {
        return timespan;
    }

    public void setTimespan(String timespan) {
        this.timespan = timespan;
    }

    public List<String> getTimespans() {
        return timespans;
    }

    public void setTimespans(List<String> timespans) {
        this.timespans = timespans;
    }

    public List<String> getNullableTimespans() {
        return nullableTimespans;
    }

    public void setNullableTimespans(List<String> nullableTimespans) {
        this.nullableTimespans = nullableTimespans;
    }

    public OffsetDateTime getDateTimeOffset() {
        return dateTimeOffset;
    }

    public void setDateTimeOffset(OffsetDateTime dateTimeOffset) {
        this.dateTimeOffset = dateTimeOffset;
    }

    public List<OffsetDateTime> getDateTimeOffsetArray() {
        return dateTimeOffsetArray;
    }

    public void setDateTimeOffsetArray(List<OffsetDateTime> dateTimeOffsetArray) {
        this.dateTimeOffsetArray = dateTimeOffsetArray;
    }

    public List<OffsetDateTime> getDateTimeOffsetNullableArray() {
        return dateTimeOffsetNullableArray;
    }

    public void setDateTimeOffsetNullableArray(List<OffsetDateTime> dateTimeOffsetNullableArray) {
        this.dateTimeOffsetNullableArray = dateTimeOffsetNullableArray;
    }

    public LocalDate getLocalDate() {
        return localDate;
    }

    public void setLocalDate(LocalDate localDate) {
        this.localDate = localDate;
    }

    public List<LocalDate> getLocalDates() {
        return localDates;
    }

    public void setLocalDates(List<LocalDate> localDates) {
        this.localDates = localDates;
    }

    public LocalDateTime getLocalDateTime() {
        return localDateTime;
    }

    public void setLocalDateTime(LocalDateTime localDateTime) {
        this.localDateTime = localDateTime;
    }

    public List<LocalDateTime> getLocalDateTimes() {
        return localDateTimes;
    }

    public void setLocalDateTimes(List<LocalDateTime> localDateTimes) {
        this.localDateTimes = localDateTimes;
    }

    public Duration getIsoDuration() {
        return isoDuration;
    }

    public void setIsoDuration(Duration isoDuration) {
        this.isoDuration = isoDuration;
    }

    public List<Duration> getIsoDurations() {
        return isoDurations;
    }

    public void setIsoDurations(List<Duration> isoDurations) {
        this.isoDurations = isoDurations;
    }

    public UUID getId() {
        return id;
    }

    public void setId(UUID id) {
        this.id = id;
    }

    public List<UUID> getIds() {
        return ids;
    }

    public void setIds(List<UUID> ids) {
        this.ids = ids;
    }

    public List<UUID> getNullableIds() {
        return nullableIds;
    }

    public void setNullableIds(List<UUID> nullableIds) {
        this.nullableIds = nullableIds;
    }
}
