using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions.Abstractions;

namespace Json2SharpLib.Models.LanguageOptions;

/// <summary>
/// The parsing options for C# types.
/// </summary>
public sealed record Json2SharpCSharpOptions : BaseLanguageOptions
{
    /// <summary>
    /// The type definition to generate in the output. <br />
    /// Default is <see cref="CSharpObjectType.Record"/>.
    /// </summary>
    public CSharpObjectType TargetType { get; init; } = CSharpObjectType.Record;

    /// <summary>
    /// The accessibility level of the type. <br />
    /// Default is <see cref="CSharpAccessibilityLevel.Public"/>.
    /// </summary>
    public CSharpAccessibilityLevel AccessibilityLevel { get; init; } = CSharpAccessibilityLevel.Public;

    /// <summary>
    /// The library serialization attribute to use. <br />
    /// Default is <see cref="CSharpSerializationAttribute.SystemTextJson"/>.
    /// </summary>
    public CSharpSerializationAttribute SerializationAttribute { get; init; } = CSharpSerializationAttribute.SystemTextJson;

    /// <summary>
    /// The type of setter to be used. <br />
    /// Default is <see cref="CSharpSetterType.Init"/>.
    /// </summary>
    public CSharpSetterType SetterType { get; init; } = CSharpSetterType.Init;

    /// <summary>
    /// Determines whether the type definitions should allow inheritance or not. <br />
    /// Default is <see langword="true"/>.
    /// </summary>
    public bool IsSealed { get; init; } = true;

    /// <summary>
    /// Determines whether the type properties should be required or not. <br />
    /// Default is <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// When a type is inferred from multiple JSON objects, the properties that are missing from at least one of them
    /// are never required.
    /// </remarks>
    public bool IsPropertyRequired { get; init; } = true;

    /// <summary>
    /// Defines whether text that represents a duration, such as "01:30:00", should have a duration type. Otherwise, it is plain text. <br />
    /// Default is <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// Durations must have hours, minutes and seconds with two digits each. The sign, the days and the fraction are optional, such as in "-1.02:03:04.5". <br />
    /// Any other text is not a duration, including "10:30", "24:00:00" and ISO 8601 durations.
    /// </remarks>
    public bool DetectDurations { get; init; } = true;
}
