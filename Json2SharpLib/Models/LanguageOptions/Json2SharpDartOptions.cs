using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions.Abstractions;

namespace Json2SharpLib.Models.LanguageOptions;

/// <summary>
/// The parsing options for Dart types.
/// </summary>
/// <remarks>
/// Unlike the other languages, the default indentation is 2 spaces, as in the official Dart style.
/// The amount and the character are independent, so both should be set to use tabs. <br />
/// Integers that don't fit in 64 bits are read by Dart as <c>double</c>, so they lose precision. <br />
/// Dates are <c>DateTime</c>, which has a precision of microseconds and no offsets. Dates with an offset are converted to UTC when they
/// are read, so the instant is preserved, but the original text is not. Disable <see cref="BaseLanguageOptions.DetectDates"/> to keep it. <br />
/// <see cref="BaseLanguageOptions.DetectGuids"/> has no effect, because Dart has no type for GUIDs. They are always <c>String</c>. <br />
/// Keys that were missing are written back as null.
/// </remarks>
public sealed record Json2SharpDartOptions : BaseLanguageOptions
{
    /// <summary>
    /// The library used to serialize the generated classes. <br />
    /// Default is <see cref="DartSerializationLibrary.JsonSerializable"/>.
    /// </summary>
    /// <remarks>
    /// Except for <see cref="DartSerializationLibrary.DartConvert"/> and <see cref="DartSerializationLibrary.None"/>, the generated code refers
    /// to files that have to be created by <c>build_runner</c>. Their names are based on the name of the root
    /// type in snake_case, so the code for <c>MyType</c> should be saved to <c>my_type.dart</c>.
    /// </remarks>
    public DartSerializationLibrary SerializationLibrary { get; init; } = DartSerializationLibrary.JsonSerializable;

    /// <summary>
    /// Defines how the classes of the <c>freezed</c> package are declared. <br />
    /// Default is <see cref="DartFreezedClassStyle.PrimaryConstructor"/>, which needs Dart 3.13 and freezed 4, or later versions.
    /// Use <see cref="DartFreezedClassStyle.FactoryConstructor"/> to support older versions.
    /// </summary>
    /// <remarks>This has no effect unless <see cref="SerializationLibrary"/> is <see cref="DartSerializationLibrary.Freezed"/>.</remarks>
    public DartFreezedClassStyle FreezedClassStyle { get; init; } = DartFreezedClassStyle.PrimaryConstructor;

    /// <summary>
    /// Defines whether the fields can be changed. Otherwise, they are final and the constructors are constant. <br />
    /// Default is <see langword="false"/>.
    /// </summary>
    public bool IsMutable { get; init; }

    /// <summary>
    /// The name of the file the generated code is saved to, without its extension, or <see langword="null"/> to infer it from the root type.
    /// </summary>
    internal string? FileName { get; init; }

    /// <summary>
    /// Initializes the parsing options for Dart types.
    /// </summary>
    public Json2SharpDartOptions()
        => IndentationCharacterAmount = 2;
}
