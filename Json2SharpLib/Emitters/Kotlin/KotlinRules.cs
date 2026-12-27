using Json2SharpLib.Common;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Text;
using System.Text.Json;

namespace Json2SharpLib.Emitters.Kotlin;

/// <summary>
/// Defines how Kotlin represents inferred types and names.
/// </summary>
/// <param name="options">The parsing options.</param>
/// <param name="kotlinxTypeHandling">
/// How to handle the types kotlinx.serialization does not support or <see langword="null"/> if the generated code does not use it.
/// </param>
internal sealed class KotlinRules(Json2SharpKotlinOptions options, KotlinxTypeHandling? kotlinxTypeHandling)
    : JvmLanguageRules(Language.Kotlin, options, options.DetectDurations)
{
    /// <summary>
    /// The types kotlinx.serialization has no serializer for and the types that can replace them.
    /// </summary>
    private static readonly FrozenDictionary<string, string> _kotlinxBuiltInTypes = new Dictionary<string, string>()
    {
        ["UUID"] = "Uuid",
        ["LocalDate"] = "String",
        ["LocalDateTime"] = "String",
        ["OffsetDateTime"] = "String",
        ["Duration"] = "String",
        ["BigInteger"] = "JsonPrimitive",
        ["Any"] = "JsonElement"
    }.ToFrozenDictionary();

    /// <summary>
    /// The names that would hide something used by the generated code.
    /// </summary>
    private static readonly FrozenSet<string> _reservedTypeNames = new[]
    {
        "String", "Int", "Long", "Float", "Double", "Boolean", "Any",
        "BigInteger", "UUID", "Duration", "LocalDate", "LocalDateTime", "OffsetDateTime", "List", "Map",
        "SerialName", "Serializable", "JsonProperty", "SerializedName", "Json", "JsonClass"
    }.ToFrozenSet();

    /// <summary>
    /// The names that would only hide something used by the generated code if it uses kotlinx.serialization.
    /// </summary>
    private static readonly FrozenSet<string> _reservedKotlinxTypeNames = new[]
    {
        "Contextual", "Uuid", "JsonPrimitive", "JsonElement"
    }.ToFrozenSet();

    private readonly KotlinxTypeHandling? _kotlinxTypeHandling = kotlinxTypeHandling;

    /// <inheritdoc />
    public override string UnknownType
        => ToSupportedType(base.UnknownType);

    /// <inheritdoc />
    protected override bool HasMissingKeySyntax
        => true;

    /// <inheritdoc />
    public override bool IsReservedTypeName(string typeName)
    {
        return _reservedTypeNames.Contains(typeName)
            || Keywords.Kotlin.Contains(typeName)
            || (_kotlinxTypeHandling is not null && _reservedKotlinxTypeNames.Contains(typeName));
    }

    /// <summary>
    /// Checks if the specified type must be annotated with "@Contextual".
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> if the type must be annotated, <see langword="false"/> otherwise.</returns>
    public bool IsContextual(InferredType type)
        => _kotlinxTypeHandling is KotlinxTypeHandling.Contextual && type.Scalar is not null && _kotlinxBuiltInTypes.ContainsKey(type.Scalar);

    /// <inheritdoc />
    public override string GetTextType(JsonElement jsonElement)
        => ToSupportedType(base.GetTextType(jsonElement));

    /// <inheritdoc />
    public override string GetNumberType(NumberSamples numbers)
        => ToSupportedType(base.GetNumberType(numbers));

    /// <inheritdoc />
    public override string ToIdentifier(string memberName)
        => (Keywords.Kotlin.Contains(memberName)) ? $"`{memberName}`" : memberName;

    /// <inheritdoc />
    public override string EscapeString(string text)
        => EscapeString(text, "\"$", static x => $@"\u{(int)x:x4}");

    /// <inheritdoc />
    public override bool IsIdentifier(string text)
        => base.IsIdentifier(text) && text.Any(static x => x is not '_');    // Names that only have underscores are reserved

    /// <inheritdoc />
    protected override bool IsIdentifierStart(Rune character)
        => character.Value is '_' || (character.IsBmp && Rune.IsLetter(character));

    /// <inheritdoc />
    protected override bool IsIdentifierPart(Rune character)
        => IsIdentifierStart(character) || (character.IsBmp && Rune.IsDigit(character));

    /// <inheritdoc />
    protected override string ConvertMemberName(string jsonName)
    {
        var name = jsonName.ToCamelCase();
        return (name.Length is not 0 && char.IsDigit(name[0])) ? '_' + name : name;
    }

    /// <inheritdoc />
    protected override string GetTypeCode(InferredType type, string innermostName)
    {
        var typeCode = (type.IsDictionary) ? $"Map<String, {GetTypeCode(type.Element!, innermostName)}>"
            : (type.IsArray) ? $"List<{GetTypeCode(type.Element!, innermostName)}>"
            : (IsContextual(type)) ? $"@Contextual {innermostName}"
            : innermostName;

        return (type.IsNullable)
            ? typeCode + '?'
            : typeCode;
    }

    /// <summary>
    /// Replaces a type that kotlinx.serialization has no serializer for, if that was requested.
    /// </summary>
    /// <param name="typeName">The name of the type.</param>
    /// <returns>The name of the type that should be used.</returns>
    private string ToSupportedType(string typeName)
        => (_kotlinxTypeHandling is KotlinxTypeHandling.BuiltIn) ? _kotlinxBuiltInTypes.GetValueOrDefault(typeName, typeName) : typeName;
}
