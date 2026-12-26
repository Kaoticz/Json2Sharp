using Json2SharpLib.Common;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpLib.Emitters.Rust;

/// <summary>
/// Defines how Rust represents inferred types and names.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed partial class RustRules(Json2SharpRustOptions options) : LanguageRules(options)
{
    public const string Float64 = "f64";
    public const string Uuid = "Uuid";
    public const string DateTime = "DateTime<FixedOffset>";
    public const string NaiveDateTime = "NaiveDateTime";
    public const string NaiveDate = "NaiveDate";

    private const string _rawIdentifierPrefix = "r#";

    /// <summary>
    /// The integer types, in order of preference.
    /// </summary>
    private static readonly (string Name, BigInteger Min, BigInteger Max)[] _integerTypes =
    [
        ("i32", int.MinValue, int.MaxValue),
        ("u32", uint.MinValue, uint.MaxValue),
        ("i64", long.MinValue, long.MaxValue),
        ("u64", ulong.MinValue, ulong.MaxValue),
        ("u128", UInt128.MinValue, UInt128.MaxValue),
        ("i128", Int128.MinValue, Int128.MaxValue)
    ];

    /// <summary>
    /// The keywords that cannot be used as raw identifiers and can be produced by snake_case conversion.
    /// </summary>
    private static readonly FrozenSet<string> _nonRawKeywords = new[] { "self", "super", "crate" }.ToFrozenSet();

    /// <summary>
    /// The names that would hide a type or crate used by the generated code. <br />
    /// The lowercase names can only be produced by custom type name handlers.
    /// </summary>
    private static readonly FrozenSet<string> _reservedTypeNames = new[]
    {
        "Self", "String", "Vec", "HashMap", "Option", "Serialize", "Deserialize",
        "DateTime", "FixedOffset", "NaiveDateTime", "NaiveDate", "Uuid",
        "bool", "i32", "u32", "i64", "u64", "i128", "u128", "f32", "f64",
        "serde", "serde_json", "chrono", "uuid", "std",
        "_"
    }.ToFrozenSet();

    private readonly RustSerializationFramework _serializationFramework = options.SerializationFramework;

    /// <inheritdoc />
    public override string LanguageName
        => "Rust";

    /// <inheritdoc />
    public override string BoolType
        => "bool";

    /// <inheritdoc />
    public override string TextType
        => "String";

    /// <inheritdoc />
    public override string UnknownType
    {
        get
        {
            return _serializationFramework switch
            {
                RustSerializationFramework.Miniserde => "miniserde::json::Value",
                RustSerializationFramework.None => "Box<dyn std::any::Any>",
                _ => "serde_json::Value"
            };
        }
    }

    /// <summary>
    /// Gets the name serialization frameworks give to the specified field.
    /// </summary>
    /// <param name="identifier">The identifier of the field.</param>
    /// <returns>The name of the field in the serialized data.</returns>
    public static string GetSerializedName(string identifier)
    {
        return (identifier.StartsWith(_rawIdentifierPrefix, StringComparison.Ordinal))
            ? identifier[_rawIdentifierPrefix.Length..]
            : identifier;
    }

    /// <inheritdoc />
    public override string GetTextType(JsonElement jsonElement)
    {
        // miniserde does not support any crate that has these types.
        if (_serializationFramework is RustSerializationFramework.Miniserde)
            return TextType;

        if (DetectGuids && jsonElement.TryGetGuid(out _))
            return Uuid;

        if (!DetectDates)
            return TextType;

        var match = DateRegex().Match(jsonElement.GetString()!);

        if (!match.Success || !DateOnly.TryParseExact(match.Groups["date"].ValueSpan, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            return TextType;

        return (match.Groups["offset"].Success) ? DateTime
            : (match.Groups["time"].Success) ? NaiveDateTime
            : NaiveDate;
    }

    /// <inheritdoc />
    public override string GetNumberType(NumberSamples numbers)
    {
        // serde_json reads "-0" as a floating point number and refuses to convert it to an integer.
        // miniserde only refuses to convert it to unsigned integers.
        return (numbers.HasFraction || numbers.HasNegativeZero)
            ? Float64
            : _integerTypes.FirstOrDefault(x => IsSupportedInteger(x.Max) && numbers.FitsRange(x.Min, x.Max)).Name ?? Float64;
    }

    /// <inheritdoc />
    public override bool IsReservedTypeName(string typeName)
    {
        return _reservedTypeNames.Contains(typeName)
            || Keywords.Rust.Contains(typeName)
            || (_serializationFramework is RustSerializationFramework.Miniserde && typeName is "miniserde")
            || (_serializationFramework is RustSerializationFramework.None && typeName is "Box");
    }

    /// <inheritdoc />
    public override string NormalizeTypeName(string typeName)
        => typeName.Normalize();

    /// <inheritdoc />
    public override string GetNumberedMemberPrefix(string memberName)
        => memberName.TrimEnd('_') + '_';

    /// <inheritdoc />
    public override string ToIdentifier(string memberName)
        => (Keywords.Rust.Contains(memberName)) ? _rawIdentifierPrefix + memberName : memberName;

    /// <inheritdoc />
    public override string EscapeString(string text)
        => EscapeString(text, "\"", static x => $$"""\u{{{(int)x:x}}}""");

    /// <inheritdoc />
    protected override string ConvertMemberName(string jsonName)
    {
        // Rust normalizes identifiers.
        var name = jsonName.ToSnakeCase().Normalize();

        return (name.Length is not 0 && char.IsDigit(name[0])) ? '_' + name
            : (_nonRawKeywords.Contains(name)) ? name + '_'
            : name;
    }

    /// <inheritdoc />
    protected override string GetTypeCode(InferredType type, string innermostName)
    {
        var typeCode = (type.Element is null)
            ? innermostName
            : (type.IsDictionary) ? $"HashMap<String, {GetTypeCode(type.Element, innermostName)}>"
            : $"Vec<{GetTypeCode(type.Element, innermostName)}>";

        return (type.IsNullable)
            ? $"Option<{typeCode}>"
            : typeCode;
    }

    /// <summary>
    /// Checks if the serialization framework supports an integer type. miniserde has no support for 128-bit integers.
    /// </summary>
    /// <param name="max">The highest value of the integer type.</param>
    /// <returns><see langword="true"/> if the integer type is supported, <see langword="false"/> otherwise.</returns>
    private bool IsSupportedInteger(BigInteger max)
        => _serializationFramework is not RustSerializationFramework.Miniserde || max <= ulong.MaxValue;

    /// <summary>
    /// Matches the date formats supported by chrono's implementation of serde.
    /// </summary>
    [GeneratedRegex(
        @"\A(?<date>[0-9]{4}-[0-9]{2}-[0-9]{2})(?<time>T(?:[01][0-9]|2[0-3]):[0-5][0-9]:[0-5][0-9](?:\.[0-9]{1,9})?(?<offset>Z|[+-](?:[01][0-9]|2[0-3]):[0-5][0-9])?)?\z",
        RegexOptions.CultureInvariant
    )]
    private static partial Regex DateRegex();
}
