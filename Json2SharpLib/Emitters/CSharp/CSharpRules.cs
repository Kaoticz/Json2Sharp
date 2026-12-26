using Json2SharpLib.Common;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Text;

namespace Json2SharpLib.Emitters.CSharp;

/// <summary>
/// Defines how C# represents inferred types and names.
/// </summary>
/// <param name="options">The parsing options.</param>
/// <param name="hasMissingKeySyntax">Whether members whose key can be missing are declared differently from nullable members.</param>
/// <param name="reservedMemberNames">The member names that are not keywords, but would break the generated code.</param>
internal sealed class CSharpRules(Json2SharpCSharpOptions options, bool hasMissingKeySyntax, FrozenSet<string> reservedMemberNames)
    : AliasedLanguageRules(Language.CSharp, options, options.DetectDurations)
{
    /// <summary>
    /// The names that would hide something used by the generated code, common BCL names,
    /// and the contextual keywords that are not valid type names.
    /// </summary>
    private static readonly FrozenSet<string> _reservedTypeNames = new[]
    {
        "String", "Object", "DateTime", "DateTimeOffset", "TimeSpan", "Guid", "BigInteger", "Dictionary",
        "JsonPropertyName", "JsonPropertyNameAttribute", "JsonProperty", "JsonPropertyAttribute",
        "System", "Newtonsoft",
        "record", "required", "file", "scoped", "extension", "closed", "union"
    }.ToFrozenSet();

    private readonly FrozenSet<string> _reservedMemberNames = reservedMemberNames;

    /// <inheritdoc />
    protected override bool HasMissingKeySyntax { get; } = hasMissingKeySyntax;

    /// <inheritdoc />
    protected override string BlankMemberName
        => "Field";

    /// <inheritdoc />
    public override bool IsReservedTypeName(string typeName)
        => _reservedTypeNames.Contains(typeName) || Keywords.CSharp.Contains(typeName);

    /// <inheritdoc />
    public override Func<InferredMember, string, bool> GetMemberNameValidator(InferredObject parent)
        => (_, name) => !name.Equals(parent.Name, StringComparison.Ordinal);

    /// <inheritdoc />
    public override string EscapeString(string text)
        => EscapeString(text, "\"", static x => $@"\u{(int)x:x4}");

    /// <inheritdoc />
    protected override bool IsIdentifierStart(Rune character)
        => character.IsBmp && base.IsIdentifierStart(character);

    /// <inheritdoc />
    protected override bool IsIdentifierPart(Rune character)
        => character.IsBmp && base.IsIdentifierPart(character);

    /// <inheritdoc />
    protected override string ConvertMemberName(string jsonName)
    {
        var name = jsonName.ToPascalCase();

        return (name.Length is not 0 && (Keywords.CSharp.Contains(name) || _reservedMemberNames.Contains(name) || char.IsDigit(name[0])))
            ? '_' + name
            : name;
    }

    /// <inheritdoc />
    protected override string GetTypeCode(InferredType type, string innermostName)
    {
        var typeCode = (type.Element is null)
            ? innermostName
            : (type.IsDictionary) ? $"Dictionary<string, {GetTypeCode(type.Element, innermostName)}>"
            : GetTypeCode(type.Element, innermostName) + "[]";

        return (type.IsNullable)
            ? typeCode + '?'
            : typeCode;
    }
}
