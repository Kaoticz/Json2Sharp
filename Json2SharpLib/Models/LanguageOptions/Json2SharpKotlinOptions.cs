using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions.Abstractions;

namespace Json2SharpLib.Models.LanguageOptions;

/// <summary>
/// The parsing options for Kotlin types.
/// </summary>
public sealed record Json2SharpKotlinOptions : BaseLanguageOptions
{
    /// <summary>
    /// The serialization annotation to be used. <br />
    /// Default is <see cref="KotlinSerializationAnnotation.Kotlinx"/>.
    /// </summary>
    public KotlinSerializationAnnotation SerializationAnnotation { get; init; } = KotlinSerializationAnnotation.Kotlinx;

    /// <summary>
    /// Defines how the types that kotlinx.serialization has no serializer for are handled. <br />
    /// Default is <see cref="Enums.KotlinxTypeHandling.Contextual"/>.
    /// </summary>
    /// <remarks>
    /// This only has an effect if <see cref="SerializationAnnotation"/> is <see cref="KotlinSerializationAnnotation.Kotlinx"/>. <br />
    /// <see cref="Enums.KotlinxTypeHandling.Contextual"/> needs serializers to be registered at run time. <br />
    /// <see cref="Enums.KotlinxTypeHandling.BuiltIn"/> needs <c>kotlinx-serialization-json</c> and a Kotlin version that has <c>kotlin.uuid.Uuid</c>.
    /// </remarks>
    public KotlinxTypeHandling KotlinxTypeHandling { get; init; } = KotlinxTypeHandling.Contextual;

    /// <summary>
    /// The character to be used for indentation. <br />
    /// Default is <see cref="IndentationCharacterType.Space"/>.
    /// </summary>
    public new IndentationCharacterType IndentationPaddingCharacter { get; init; } = IndentationCharacterType.Space;

    /// <summary>
    /// The amount of characters to be used for indentation. <br />
    /// Default is 4.
    /// </summary>
    public new int IndentationCharacterAmount { get; init; } = 4;

    /// <summary>
    /// Defines whether text that represents a duration, such as "01:30:00", should have a duration type. Otherwise, it is plain text. <br />
    /// Default is <see langword="true"/>.
    /// </summary>
    public bool DetectDurations { get; init; } = true;
}
