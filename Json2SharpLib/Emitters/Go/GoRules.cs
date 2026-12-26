using Json2SharpLib.Common;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Models.LanguageOptions;
using System.Buffers;
using System.Collections.Frozen;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpLib.Emitters.Go;

/// <summary>
/// Defines how Go represents inferred types and names.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed partial class GoRules(Json2SharpGoOptions options) : LanguageRules(options)
{
    public const string Time = "time.Time";
    public const string Uuid = "uuid.UUID";

    /// <summary>
    /// The names, besides the keywords, that generated types cannot have: the predeclared identifiers, the blank identifier,
    /// the functions with a special meaning, and the packages used by the generated code.
    /// </summary>
    private static readonly FrozenSet<string> _reservedTypeNames = new[]
    {
        "any", "bool", "byte", "comparable", "complex64", "complex128", "error", "float32", "float64", "int", "int8", "int16", "int32",
        "int64", "rune", "string", "uint", "uint8", "uint16", "uint32", "uint64", "uintptr", "true", "false", "iota", "nil", "append",
        "cap", "clear", "close", "complex", "copy", "delete", "imag", "len", "make", "max", "min", "new", "panic", "print", "println",
        "real", "recover",
        "_", "init", "main",
        "time", "uuid"
    }.ToFrozenSet();

    /// <summary>
    /// The characters that struct tags cannot have in the name of a key, even if they are escaped.
    /// </summary>
    private static readonly SearchValues<char> _invalidTagCharacters = SearchValues.Create("\"'`\\,");

    /// <inheritdoc />
    public override string LanguageName
        => "Go";

    /// <inheritdoc />
    public override string BoolType
        => "bool";

    /// <inheritdoc />
    public override string TextType
        => "string";

    /// <inheritdoc />
    public override string UnknownType
        => "any";

    /// <inheritdoc />
    protected override string BlankMemberName
        => "Field";

    /// <inheritdoc />
    protected override bool HasMissingKeySyntax
        => true;

    /// <summary>
    /// Checks if a struct tag can represent the specified JSON key.
    /// </summary>
    /// <param name="jsonName">The JSON key.</param>
    /// <returns><see langword="true"/> if the key can be in a tag, <see langword="false"/> otherwise.</returns>
    public static bool IsTagName(string jsonName)
        => jsonName.Length is not 0 && !jsonName.AsSpan().ContainsAny(_invalidTagCharacters);

    /// <inheritdoc />
    public override string GetTextType(JsonElement jsonElement)
    {
        if (DetectGuids && jsonElement.TryGetGuid(out _))
            return Uuid;

        return (DetectDates
            && TimestampRegex().Match(jsonElement.GetString()!) is { Success: true } match
            && DateOnly.TryParseExact(match.Groups["date"].ValueSpan, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                ? Time
                : TextType;
    }

    /// <inheritdoc />
    public override string GetNumberType(NumberSamples numbers)
    {
        // Unlike signed integers, unsigned ones cannot be read from "-0".
        return (numbers.HasFraction) ? "float64"
            : (numbers.FitsRange(long.MinValue, long.MaxValue)) ? "int"
            : (numbers.FitsRange(ulong.MinValue, ulong.MaxValue) && !numbers.HasNegativeZero) ? "uint64"
            : "float64";
    }

    /// <inheritdoc />
    public override bool IsReservedTypeName(string typeName)
        => _reservedTypeNames.Contains(typeName) || Keywords.Go.Contains(typeName);

    /// <inheritdoc />
    public override string EscapeString(string text)
        => EscapeString(text, "\"", static x => $@"\u{(int)x:x4}");

    /// <inheritdoc />
    public override string GetDefaultTypeName(string text, string suffix = "")
    {
        var name = GoNaming.ToPascalCase(text) + suffix;
        return (name.Length is 0) ? name : GoNaming.ToExported(name);
    }

    /// <inheritdoc />
    public override string AddTypeNamePrefix(string prefix, string typeName)
        => ((GoNaming.IsExported(typeName)) ? GoNaming.ToExported(prefix) : prefix) + typeName;

    /// <inheritdoc />
    protected override string ConvertMemberName(string jsonName)
        => GetDefaultTypeName(jsonName);

    /// <inheritdoc />
    protected override string GetTypeCode(InferredType type, string innermostName)
    {
        if (type.Element is not null)
            return ((type.IsDictionary) ? "map[string]" : "[]") + GetTypeCode(type.Element, innermostName);

        // Slices, maps and "any" can already be nil.
        return (type.IsNullable && type.Scalar != UnknownType)
            ? '*' + innermostName
            : innermostName;
    }

    /// <inheritdoc />
    protected override bool IsIdentifierStart(Rune character)
        => character.Value is '_' || Rune.IsLetter(character);

    /// <inheritdoc />
    protected override bool IsIdentifierPart(Rune character)
        => IsIdentifierStart(character) || Rune.IsDigit(character);

    /// <summary>
    /// Matches the timestamps that both versions of Go's JSON package can read.
    /// </summary>
    [GeneratedRegex(
        @"\A(?<date>[0-9]{4}-[0-9]{2}-[0-9]{2})T(?:[01][0-9]|2[0-3]):[0-5][0-9]:[0-5][0-9](?:\.[0-9]{1,9})?(?:Z|[+-](?:[01][0-9]|2[0-3]):[0-5][0-9])\z",
        RegexOptions.CultureInvariant
    )]
    private static partial Regex TimestampRegex();
}
