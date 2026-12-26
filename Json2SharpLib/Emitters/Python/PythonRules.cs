using Json2SharpLib.Common;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions.Abstractions;
using System.Collections.Frozen;
using System.Text;
using System.Text.RegularExpressions;

namespace Json2SharpLib.Emitters.Python;

/// <summary>
/// Defines how Python represents inferred types and names.
/// </summary>
/// <param name="options">The parsing options.</param>
/// <param name="useOptional">Whether nullable types should use "Optional".</param>
/// <param name="isPydantic">Whether the members are fields of a Pydantic model.</param>
/// <param name="reservedMemberNames">The member names that are not keywords, but would break the generated code.</param>
internal sealed partial class PythonRules(BaseLanguageOptions options, bool useOptional, bool isPydantic, FrozenSet<string> reservedMemberNames)
    : AliasedLanguageRules(Language.Python, options, false)
{
    /// <summary>
    /// The names that would hide something used by the generated code. <br />
    /// The lowercase names can only be produced by custom type name handlers.
    /// </summary>
    private static readonly FrozenSet<string> _reservedTypeNames = new[]
    {
        "UUID", "Optional", "Any", "Self", "Annotated", "BaseModel", "Field",
        "str", "int", "float", "bool", "object", "list", "dict", "datetime", "timedelta", "dataclass", "classmethod"
    }.ToFrozenSet();

    /// <summary>
    /// The scalar type of dates.
    /// </summary>
    public const string DateTime = "datetime";

    /// <summary>
    /// The scalar type of UUIDs.
    /// </summary>
    public const string Uuid = "UUID";

    private readonly bool _useOptional = useOptional;
    private readonly bool _isPydantic = isPydantic;
    private readonly FrozenSet<string> _reservedMemberNames = reservedMemberNames;

    /// <summary>
    /// The text that comes before names that start with a digit. <br />
    /// Pydantic treats names that start with an underscore as private attributes, which are not read from the JSON data.
    /// </summary>
    private readonly string _digitPrefix = (isPydantic) ? "field_" : "_";

    /// <inheritdoc />
    protected override bool HasMissingKeySyntax
        => true;

    /// <inheritdoc />
    public override bool IsReservedTypeName(string typeName)
        => _reservedTypeNames.Contains(typeName) || Keywords.Python.Contains(typeName);

    /// <inheritdoc />
    public override bool IsReservedNestedTypeName(string typeName)
        => base.IsReservedNestedTypeName(typeName) || (!_isPydantic && LocalVariableRegex().IsMatch(typeName));

    /// <inheritdoc />
    public override string NormalizeTypeName(string typeName)
        => typeName.Normalize(NormalizationForm.FormKC);

    /// <inheritdoc />
    public override string GetNumberedMemberPrefix(string memberName)
        => memberName.TrimEnd('_') + '_';

    /// <inheritdoc />
    public override Func<InferredMember, string, bool> GetMemberNameValidator(InferredObject parent)
    {
        if (!_isPydantic)
            return base.GetMemberNameValidator(parent);

        // Fields whose key can be missing are class attributes with a default value.
        // Class attributes hide the types with the same name in the type hints of the class.
        var typeNames = parent.Members
            .SelectMany(x => IdentifierRegex().Matches(GetTypeCode(x.Type)))
            .Select(x => x.Value)
            .ToHashSet(StringComparer.Ordinal);

        return (member, name) => !member.CanBeMissing || !typeNames.Contains(name);
    }

    /// <inheritdoc />
    public override string EscapeString(string text)
        => EscapeString(text, "'", static x => $@"\u{(int)x:x4}");

    /// <inheritdoc />
    protected override string ConvertMemberName(string jsonName)
    {
        // Python normalizes identifiers, but not the keys used to call the constructor.
        var name = jsonName.ToSnakeCase().Normalize(NormalizationForm.FormKC);

        return (Keywords.Python.Contains(name) || _reservedMemberNames.Contains(name)) ? name + '_'
            : (name.Length is not 0 && char.IsDigit(name[0])) ? _digitPrefix + name
            : name;
    }

    /// <inheritdoc />
    protected override string GetTypeCode(InferredType type, string innermostName)
    {
        var typeCode = (type.Element is null)
            ? innermostName
            : (type.IsDictionary) ? $"dict[str, {GetTypeCode(type.Element, innermostName)}]"
            : $"list[{GetTypeCode(type.Element, innermostName)}]";

        return (!type.IsNullable) ? typeCode
            : (_useOptional) ? $"Optional[{typeCode}]"
            : $"{typeCode} | None";
    }

    /// <summary>
    /// Matches the identifiers in a type hint.
    /// </summary>
    [GeneratedRegex(@"\w+")]
    private static partial Regex IdentifierRegex();

    /// <summary>
    /// Matches the variables of the from_json() method, which would hide the types it uses.
    /// </summary>
    [GeneratedRegex(@"\A(?:cls|json_dict|data|(?:item|key|value)[0-9]*)\z")]
    private static partial Regex LocalVariableRegex();
}
