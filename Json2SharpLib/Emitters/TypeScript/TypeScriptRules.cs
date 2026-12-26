using Json2SharpLib.Common;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpLib.Models.LanguageOptions.Abstractions;
using System.Collections.Frozen;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpLib.Emitters.TypeScript;

/// <summary>
/// Defines how interfaces and type aliases represent inferred types and names. JavaScript shares these rules.
/// </summary>
/// <param name="options">The parsing options.</param>
/// <param name="isReadOnly">Whether arrays and dictionaries are read-only.</param>
/// <param name="useAny">Whether the type of values that cannot be inferred is "any".</param>
internal partial class TypeScriptRules(BaseLanguageOptions options, bool isReadOnly, bool useAny) : LanguageRules(options)
{
    /// <summary>
    /// The names that are not keywords, but would hide something used by the generated code or are rejected by the compiler. <br />
    /// They are the same for all structures, so that the name of a type does not depend on the structure.
    /// </summary>
    private static readonly FrozenSet<string> _reservedTypeNames = new[]
    {
        // Used by the generated code
        "Record", "Readonly", "Date", "z",
        // Predefined types
        "any", "bigint", "boolean", "never", "number", "object", "string", "symbol", "undefined", "unknown",
        // Rejected in at least one kind of file. The last three cannot be values in CommonJS modules.
        "globalThis", "Object", "exports", "require"
    }.ToFrozenSet();

    private readonly bool _isReadOnly = isReadOnly;

    /// <summary>
    /// Defines how interfaces and type aliases represent inferred types and names.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    public TypeScriptRules(Json2SharpTypeScriptOptions options) : this(options, options.IsReadOnly, options.UseAny)
    {
    }

    /// <inheritdoc />
    public override string LanguageName
        => "TypeScript";

    /// <inheritdoc />
    public override string BoolType
        => "boolean";

    /// <inheritdoc />
    public override string TextType
        => "string";

    /// <inheritdoc />
    public override string UnknownType { get; } = (useAny) ? "any" : "unknown";

    /// <inheritdoc />
    public override bool SeparatesMissingAndNull
        => true;

    /// <summary>
    /// Gets the code of a JSON key. Keys are never renamed.
    /// </summary>
    /// <param name="jsonName">The JSON key.</param>
    /// <returns>The key, within quotation marks if it is not a simple identifier.</returns>
    public virtual string GetKeyCode(string jsonName)
        => (SimpleKeyRegex().IsMatch(jsonName)) ? jsonName : $"\"{EscapeString(jsonName)}\"";

    /// <inheritdoc />
    public override string GetTextType(JsonElement jsonElement)
        => TextType;

    /// <inheritdoc />
    public override string GetNumberType(NumberSamples numbers)
        => "number";

    /// <inheritdoc />
    public override bool IsReservedTypeName(string typeName)
        => _reservedTypeNames.Contains(typeName) || Keywords.TypeScript.Contains(typeName);

    /// <inheritdoc />
    public override string EscapeString(string text)
        => EscapeString(text, "\"", static x => $@"\u{(int)x:x4}");

    /// <inheritdoc />
    protected override bool IsIdentifierStart(Rune character)
        => character.Value is '$' || base.IsIdentifierStart(character);

    /// <inheritdoc />
    protected override string ConvertMemberName(string jsonName)
        => jsonName;

    /// <inheritdoc />
    protected override string GetTypeCode(InferredType type, string innermostName)
    {
        var typeCode = (type.Element is null)
            ? innermostName
            : (type.IsDictionary) ? GetDictionaryCode(GetTypeCode(type.Element, innermostName))
            : GetArrayCode(type.Element, GetTypeCode(type.Element, innermostName));

        return (HasNull(type))
            ? $"{typeCode} | null"
            : typeCode;
    }

    /// <summary>
    /// Gets the code of an array.
    /// </summary>
    /// <param name="element">The type of the elements.</param>
    /// <param name="elementCode">The code of the type of the elements.</param>
    /// <returns>The code of the array.</returns>
    private string GetArrayCode(InferredType element, string elementCode)
    {
        // The brackets have precedence over "|" and "readonly".
        var arrayCode = (HasNull(element) || (_isReadOnly && element.IsArray))
            ? $"({elementCode})[]"
            : $"{elementCode}[]";

        return (_isReadOnly)
            ? $"readonly {arrayCode}"
            : arrayCode;
    }

    /// <summary>
    /// Gets the code of a dictionary.
    /// </summary>
    /// <param name="valueCode">The code of the type of the values.</param>
    /// <returns>The code of the dictionary.</returns>
    private string GetDictionaryCode(string valueCode)
        => (_isReadOnly) ? $"Readonly<Record<string, {valueCode}>>" : $"Record<string, {valueCode}>";

    /// <summary>
    /// Checks if the code of a type has to mention null. Unknown types already accept it.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> if null has to be mentioned, <see langword="false"/> otherwise.</returns>
    protected bool HasNull(InferredType type)
        => type.IsNullable && type.Scalar != UnknownType;

    /// <summary>
    /// Matches the keys that do not need quotation marks. Keywords do not need them either.
    /// </summary>
    [GeneratedRegex(@"\A[A-Za-z_$][A-Za-z0-9_$]*\z")]
    private static partial Regex SimpleKeyRegex();
}
