using System.Text.Json.Serialization;

public readonly struct Root
{
    [JsonPropertyName("text")]
    public required string Text { get; init; }

    [JsonPropertyName("empty_text")]
    public required string EmptyText { get; init; }

    [JsonPropertyName("nullable_text")]
    public required object? NullableText { get; init; }

    [JsonPropertyName("timespan")]
    public required TimeSpan Timespan { get; init; }

    [JsonPropertyName("timespans")]
    public required TimeSpan[] Timespans { get; init; }

    [JsonPropertyName("nullable_timespans")]
    public required TimeSpan?[] NullableTimespans { get; init; }

    [JsonPropertyName("date_time_offset")]
    public required DateTimeOffset DateTimeOffset { get; init; }

    [JsonPropertyName("date_time_offset_array")]
    public required DateTimeOffset[] DateTimeOffsetArray { get; init; }

    [JsonPropertyName("date_time_offset_nullable_array")]
    public required DateTimeOffset?[] DateTimeOffsetNullableArray { get; init; }

    [JsonPropertyName("local_date")]
    public required DateTimeOffset LocalDate { get; init; }

    [JsonPropertyName("local_dates")]
    public required DateTimeOffset?[] LocalDates { get; init; }

    [JsonPropertyName("local_date_time")]
    public required DateTimeOffset LocalDateTime { get; init; }

    [JsonPropertyName("local_date_times")]
    public required DateTimeOffset?[] LocalDateTimes { get; init; }

    [JsonPropertyName("iso_duration")]
    public required string IsoDuration { get; init; }

    [JsonPropertyName("iso_durations")]
    public required string?[] IsoDurations { get; init; }

    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("ids")]
    public required Guid[] Ids { get; init; }

    [JsonPropertyName("nullable_ids")]
    public required Guid?[] NullableIds { get; init; }
}
