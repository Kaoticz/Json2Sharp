using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions.Abstractions;

namespace Json2SharpLib.Models.LanguageOptions;

/// <summary>
/// The parsing options for Java types.
/// </summary>
/// <remarks>
/// Detected dates are <c>LocalDate</c> if they have no time, <c>LocalDateTime</c> if they have a time without an offset, and
/// <c>OffsetDateTime</c> if they have both. Text those types cannot parse by default is plain text.
/// </remarks>
public sealed record Json2SharpJavaOptions : BaseLanguageOptions
{
    /// <summary>
    /// The serialization annotation to be used. <br />
    /// Default is <see cref="JavaSerializationAnnotation.Jackson"/>.
    /// </summary>
    public JavaSerializationAnnotation SerializationAnnotation { get; init; } = JavaSerializationAnnotation.Jackson;

    /// <summary>
    /// The nullability annotation to be used. <br />
    /// Default is <see cref="JavaNullabilityAnnotation.NoAnnotation"/>.
    /// </summary>
    public JavaNullabilityAnnotation NullabilityAnnotation { get; init; } = JavaNullabilityAnnotation.NoAnnotation;

    /// <summary>
    /// Defines whether the emitted class should be a Java record. <br />
    /// Default is <see langword="true"/>.
    /// </summary>
    public bool UseRecord { get; init; } = true;

    /// <summary>
    /// Defines whether text that represents an ISO 8601 duration, such as "PT1H30M", should have a duration type. Otherwise, it is plain text. <br />
    /// Default is <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// Only the durations supported by <c>java.time.Duration</c> are detected. The ones with years, months or weeks are plain text,
    /// and so is clock-like text, such as "01:30:00".
    /// </remarks>
    public bool DetectDurations { get; init; } = true;
}
