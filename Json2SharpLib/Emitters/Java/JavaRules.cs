using Json2SharpLib.Common;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Globalization;
using System.Text;

namespace Json2SharpLib.Emitters.Java;

/// <summary>
/// Defines how Java represents inferred types and names.
/// </summary>
/// <param name="options">The parsing options.</param>
/// <param name="hasNullabilityAnnotations">Whether the nullability of the members is part of the generated code.</param>
/// <param name="reservedMemberNames">The member names that are not keywords, but would break the generated code.</param>
internal sealed class JavaRules(Json2SharpJavaOptions options, bool hasNullabilityAnnotations, FrozenSet<string> reservedMemberNames)
    : JvmLanguageRules(Language.Java, options, options.DetectDurations)
{
    private readonly bool _hasNullabilityAnnotations = hasNullabilityAnnotations;
    private readonly FrozenSet<string> _reservedMemberNames = reservedMemberNames;

    /// <summary>
    /// The names that would hide something used by the generated code and the contextual keywords that are not valid type names. <br />
    /// "Data" is not present because Lombok's annotation can be written with its full name.
    /// </summary>
    private static readonly FrozenSet<string> _reservedTypeNames = new[]
    {
        "String", "Integer", "Long", "Float", "Double", "Boolean", "Object",
        "BigInteger", "UUID", "Duration", "LocalDate", "LocalDateTime", "OffsetDateTime", "List", "ArrayList", "Map", "HashMap",
        "JsonProperty", "SerializedName", "Json", "Nullable", "NotNull", "NonNull", "Nonnull", "lombok",
        "var", "yield", "record", "sealed", "permits", "_"
    }.ToFrozenSet();

    /// <summary>
    /// Checks if a member should be treated as nullable.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <returns><see langword="true"/> if the member, its direct elements or its direct values can be null, <see langword="false"/> otherwise.</returns>
    public static bool IsNullable(InferredMember member)
        => member.Type.IsNullable || member.Type.Element is { IsNullable: true };

    /// <inheritdoc />
    public override string GetMemberSignature(InferredMember member)
    {
        var signature = base.GetMemberSignature(member);

        return (_hasNullabilityAnnotations && IsNullable(member))
            ? signature + " nullable"
            : signature;
    }

    /// <inheritdoc />
    public override bool IsReservedTypeName(string typeName)
        => _reservedTypeNames.Contains(typeName) || Keywords.Java.Contains(typeName);

    /// <inheritdoc />
    public override string EscapeString(string text)
        => EscapeString(text, "\"", static x => $@"\u{(int)x:x4}");

    /// <inheritdoc />
    protected override bool IsIdentifierStart(Rune character)
        => base.IsIdentifierStart(character) || Rune.GetUnicodeCategory(character) is UnicodeCategory.CurrencySymbol or UnicodeCategory.ConnectorPunctuation;

    /// <inheritdoc />
    protected override string ConvertMemberName(string jsonName)
    {
        var name = jsonName.ToCamelCase();

        return (Keywords.Java.Contains(name) || _reservedMemberNames.Contains(name)) ? name + "Value"
            : (name.Length is not 0 && char.IsDigit(name[0])) ? '_' + name
            : name;
    }

    /// <inheritdoc />
    protected override string GetTypeCode(InferredType type, string innermostName)
    {
        return (type.Element is null)
            ? innermostName
            : (type.IsDictionary) ? $"Map<String, {GetTypeCode(type.Element, innermostName)}>"
            : $"List<{GetTypeCode(type.Element, innermostName)}>";
    }
}
