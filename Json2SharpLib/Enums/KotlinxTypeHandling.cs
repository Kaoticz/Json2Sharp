namespace Json2SharpLib.Enums;

/// <summary>
/// Represents how the types that kotlinx.serialization has no serializer for are handled.
/// </summary>
public enum KotlinxTypeHandling : byte
{
    /// <summary>
    /// The types are kept and annotated with <c>@Contextual</c>. <br />
    /// A serializer for each of them must be registered at run time, in the <c>serializersModule</c> of the JSON format.
    /// Otherwise, the code compiles, but reading and writing JSON data fails.
    /// </summary>
    Contextual,

    /// <summary>
    /// The types are replaced by ones that have a built-in serializer: <c>UUID</c> becomes <c>kotlin.uuid.Uuid</c>,
    /// <c>OffsetDateTime</c> and <c>Duration</c> become <c>String</c>, <c>BigInteger</c> becomes <c>JsonPrimitive</c>,
    /// and <c>Any</c> becomes <c>JsonElement</c>. <br />
    /// The generated code needs <c>kotlinx-serialization-json</c> and a Kotlin version that has <c>kotlin.uuid.Uuid</c>.
    /// </summary>
    BuiltIn
}
