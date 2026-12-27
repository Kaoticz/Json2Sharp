namespace Json2SharpTests;

/// <summary>
/// Contains text that Java and Kotlin represent with the types of <c>java.time</c>, and similar text that is not detected.
/// </summary>
internal static class JvmTextSamples
{
    /// <summary>
    /// The samples and their types, which have the same names in both languages.
    /// </summary>
    public static TheoryData<string, string> Data { get; } = new()
    {
        // Dates without time
        { "2024-05-19", "LocalDate" },
        { "2024-02-29", "LocalDate" },
        { "0001-01-01", "LocalDate" },
        { "9999-12-31", "LocalDate" },
        // Dates without offset
        { "2024-05-19T01:23", "LocalDateTime" },
        { "2024-05-19T01:23:10", "LocalDateTime" },
        { "2024-05-19T01:23:10.5", "LocalDateTime" },
        { "2024-05-19T01:23:10.123456789", "LocalDateTime" },
        { "0001-01-01T00:00:00", "LocalDateTime" },
        { "9999-12-31T23:59:59.999999999", "LocalDateTime" },
        // Dates with offset
        { "2024-05-19T01:23Z", "OffsetDateTime" },
        { "2024-05-19T01:23:10Z", "OffsetDateTime" },
        { "2024-05-19T01:23:10.123456789Z", "OffsetDateTime" },
        { "2024-05-19T01:23:10+02:00", "OffsetDateTime" },
        { "2024-05-19T01:23:10-00:00", "OffsetDateTime" },
        { "2024-05-19T01:23:10-18:00", "OffsetDateTime" },
        { "0001-01-01T00:00:00+18:00", "OffsetDateTime" },
        { "9999-12-31T23:59:59-17:59", "OffsetDateTime" },
        // Durations
        { "PT1H30M", "Duration" },
        { "PT0S", "Duration" },
        { "P1D", "Duration" },
        { "P1DT2H3M4.5S", "Duration" },
        { "PT0.123456789S", "Duration" },
        { "PT1,5S", "Duration" },
        { "-PT1H", "Duration" },
        { "+PT1H", "Duration" },
        { "PT-1H+30M", "Duration" },
        { "P99999999999999DT99999999999999H99999999999999M99999999999999.999999999S", "Duration" },
        { "-P-99999999999999DT-99999999999999H-99999999999999M-99999999999999.999999999S", "Duration" },
        // Invalid dates and times
        { "2024-02-30", "String" },
        { "2023-02-29", "String" },
        { "2024-13-01", "String" },
        { "0000-01-01", "String" },
        { "2024-05-19T24:00:00", "String" },
        { "2024-05-19T23:59:60", "String" },
        { "2024-02-30T01:23:10Z", "String" },
        // Dates in other formats
        { "2024-05", "String" },
        { "2024-05-19 01:23:10", "String" },
        { "2024-05-19T01", "String" },
        { "2024-05-19Z", "String" },
        { "2024-05-19T01:23:10.", "String" },
        { "2024-05-19T01:23:10.1234567890", "String" },
        { "2024-05-19T01:23:10.1234567890Z", "String" },
        { "2024-05-19T01:23:10+02", "String" },
        { "2024-05-19T01:23:10+0200", "String" },
        { "2024-05-19T01:23:10+18:01", "String" },
        { "2024-05-19\n", "String" },
        { "\u0662\u0660\u0662\u0664-05-19", "String" },
        // Durations in other formats
        { "10:30", "String" },
        { "16:9", "String" },
        { "01:30:00", "String" },
        { "1.02:03:04.5", "String" },
        // Durations that depend on the calendar, that are incomplete or that don't fit
        { "P1Y", "String" },
        { "P1M", "String" },
        { "P1W", "String" },
        { "P1Y2M3DT4H", "String" },
        { "P", "String" },
        { "PT", "String" },
        { "P1", "String" },
        { "PT1", "String" },
        { "P1DT", "String" },
        { "P1H", "String" },
        { "PT1.5H", "String" },
        { "PT1.S", "String" },
        { "PT1M1H", "String" },
        { "PT+", "String" },
        { "PT0.1234567890S", "String" },
        { "P999999999999999999D", "String" },
        { "pt1h", "String" }
    };
}
