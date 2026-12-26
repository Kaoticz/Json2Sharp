import com.fasterxml.jackson.annotation.JsonProperty;
import java.time.Duration;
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
    private Duration timespan;

    @JsonProperty("timespans")
    private List<Duration> timespans = new ArrayList<>();

    @JsonProperty("nullable_timespans")
    private List<Duration> nullableTimespans = new ArrayList<>();

    @JsonProperty("date_time_offset")
    private OffsetDateTime dateTimeOffset;

    @JsonProperty("date_time_offset_array")
    private List<OffsetDateTime> dateTimeOffsetArray = new ArrayList<>();

    @JsonProperty("date_time_offset_nullable_array")
    private List<OffsetDateTime> dateTimeOffsetNullableArray = new ArrayList<>();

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

    public Duration getTimespan() {
        return timespan;
    }

    public void setTimespan(Duration timespan) {
        this.timespan = timespan;
    }

    public List<Duration> getTimespans() {
        return timespans;
    }

    public void setTimespans(List<Duration> timespans) {
        this.timespans = timespans;
    }

    public List<Duration> getNullableTimespans() {
        return nullableTimespans;
    }

    public void setNullableTimespans(List<Duration> nullableTimespans) {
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
