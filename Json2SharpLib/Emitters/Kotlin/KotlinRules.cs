using Json2SharpLib.Common;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using System.Collections.Frozen;

namespace Json2SharpLib.Emitters.Kotlin;

/// <summary>
/// Defines how Kotlin represents inferred types and names.
/// </summary>
/// <param name="typeNameHandler">Converts a JSON key into the requested name of a generated type.</param>
internal sealed class KotlinRules(Func<string, string> typeNameHandler) : AliasedLanguageRules(Language.Kotlin, typeNameHandler)
{
    /// <summary>
    /// The names that would hide something used by the generated code.
    /// </summary>
    private static readonly FrozenSet<string> _reservedTypeNames = new[]
    {
        "String", "Int", "Long", "Float", "Double", "Boolean", "Any",
        "BigInteger", "UUID", "Duration", "OffsetDateTime", "List",
        "SerialName", "Serializable", "JsonProperty", "SerializedName", "Json", "JsonClass"
    }.ToFrozenSet();

    /// <inheritdoc />
    protected override bool HasMissingKeySyntax
        => true;

    /// <inheritdoc />
    public override bool IsReservedTypeName(string typeName)
        => _reservedTypeNames.Contains(typeName) || Keywords.Kotlin.Contains(typeName);

    /// <inheritdoc />
    public override string ToIdentifier(string memberName)
        => (Keywords.Kotlin.Contains(memberName)) ? $"`{memberName}`" : memberName;

    /// <inheritdoc />
    public override string EscapeString(string text)
        => EscapeString(text, "\"$", static x => $@"\u{(int)x:x4}");

    /// <inheritdoc />
    protected override string ConvertMemberName(string jsonName)
    {
        var name = jsonName.ToCamelCase();
        return (name.Length is not 0 && char.IsDigit(name[0])) ? '_' + name : name;
    }

    /// <inheritdoc />
    protected override string GetTypeCode(InferredType type, string innermostName)
    {
        var typeCode = (type.Element is null)
            ? innermostName
            : $"List<{GetTypeCode(type.Element, innermostName)}>";

        return (type.IsNullable)
            ? typeCode + '?'
            : typeCode;
    }
}
