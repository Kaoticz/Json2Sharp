using System.Text.Json.Serialization;

public sealed record Root(
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("empty_text")] string EmptyText,
    [property: JsonPropertyName("nullable_text")] object? NullableText,
    [property: JsonPropertyName("timespan")] TimeSpan Timespan,
    [property: JsonPropertyName("timespans")] TimeSpan[] Timespans,
    [property: JsonPropertyName("nullable_timespans")] TimeSpan?[] NullableTimespans,
    [property: JsonPropertyName("date_time_offset")] DateTimeOffset DateTimeOffset,
    [property: JsonPropertyName("date_time_offset_array")] DateTimeOffset[] DateTimeOffsetArray,
    [property: JsonPropertyName("date_time_offset_nullable_array")] DateTimeOffset?[] DateTimeOffsetNullableArray,
    [property: JsonPropertyName("local_date")] DateTimeOffset LocalDate,
    [property: JsonPropertyName("local_dates")] DateTimeOffset?[] LocalDates,
    [property: JsonPropertyName("local_date_time")] DateTimeOffset LocalDateTime,
    [property: JsonPropertyName("local_date_times")] DateTimeOffset?[] LocalDateTimes,
    [property: JsonPropertyName("iso_duration")] string IsoDuration,
    [property: JsonPropertyName("iso_durations")] string?[] IsoDurations,
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("ids")] Guid[] Ids,
    [property: JsonPropertyName("nullable_ids")] Guid?[] NullableIds
);
