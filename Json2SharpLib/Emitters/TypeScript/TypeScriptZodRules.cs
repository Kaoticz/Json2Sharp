using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpLib.Models.LanguageOptions.Abstractions;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpLib.Emitters.TypeScript;

/// <summary>
/// Defines how Zod represents inferred types and names. The code of a type is its schema. JavaScript shares these rules.
/// </summary>
/// <param name="options">The parsing options.</param>
/// <param name="isReadOnly">Whether the results of the schemas are read-only.</param>
/// <param name="useAny">Whether the type of values that cannot be inferred is "any".</param>
/// <param name="dateHandling">Defines how text that represents a date is handled.</param>
internal partial class TypeScriptZodRules(BaseLanguageOptions options, bool isReadOnly, bool useAny, ZodDateHandling dateHandling)
    : TypeScriptRules(options, isReadOnly, useAny)
{
    /// <summary>
    /// The code that makes the result of a schema read-only.
    /// </summary>
    public const string ReadOnlyModifier = ".readonly()";

    /// <summary>
    /// The largest integer that JavaScript can represent without losing precision.
    /// </summary>
    private const long _maxSafeInteger = (1L << 53) - 1;

    private readonly string _containerModifier = (isReadOnly) ? ReadOnlyModifier : string.Empty;

    private readonly string _dateTimeType = (dateHandling is ZodDateHandling.JsDate)
        ? "z.iso.datetime({ offset: true }).transform((value) => new Date(value))"
        : "z.iso.datetime({ offset: true })";

    /// <summary>
    /// Defines how Zod represents inferred types and names in TypeScript.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    public TypeScriptZodRules(Json2SharpTypeScriptOptions options) : this(options, options.IsReadOnly, options.UseAny, options.ZodDateHandling)
    {
    }

    /// <inheritdoc />
    public override string BoolType
        => "z.boolean()";

    /// <inheritdoc />
    public override string TextType
        => "z.string()";

    /// <inheritdoc />
    public override string UnknownType { get; } = (useAny) ? "z.any()" : "z.unknown()";

    /// <inheritdoc />
    public override string GetKeyCode(string jsonName)
    {
        // Without the brackets, this key would set the prototype of the object literal.
        return (jsonName is "__proto__")
            ? "[\"__proto__\"]"
            : base.GetKeyCode(jsonName);
    }

    /// <inheritdoc />
    public override string GetTextType(JsonElement jsonElement)
    {
        if (DetectGuids && jsonElement.TryGetGuid(out _))
            return "z.guid()";

        if (!DetectDates)
            return TextType;

        var match = DateRegex().Match(jsonElement.GetString()!);

        if (!match.Success || !DateOnly.TryParseExact(match.Groups["date"].ValueSpan, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            return TextType;

        return (match.Groups["offset"].Success) ? _dateTimeType
            : (match.Groups["time"].Success) ? "z.iso.datetime({ local: true })"
            : "z.iso.date()";
    }

    /// <inheritdoc />
    public override string GetNumberType(NumberSamples numbers)
    {
        return (!numbers.HasFraction && numbers.FitsRange(-_maxSafeInteger, _maxSafeInteger))
            ? "z.int()"
            : "z.number()";
    }

    /// <inheritdoc />
    protected override string GetTypeCode(InferredType type, string innermostName)
    {
        var typeCode = (type.Element is null)
            ? innermostName
            : (type.IsDictionary) ? $"z.record(z.string(), {GetTypeCode(type.Element, innermostName)}){_containerModifier}"
            : $"z.array({GetTypeCode(type.Element, innermostName)}){_containerModifier}";

        return (HasNull(type))
            ? $"{typeCode}.nullable()"
            : typeCode;
    }

    /// <summary>
    /// Matches the date formats accepted by Zod, except for times without seconds.
    /// </summary>
    [GeneratedRegex(
        @"\A(?<date>[0-9]{4}-[0-9]{2}-[0-9]{2})(?<time>T(?:[01][0-9]|2[0-3]):[0-5][0-9]:[0-5][0-9](?:\.[0-9]+)?(?<offset>Z|[+-](?:[01][0-9]|2[0-3]):[0-5][0-9])?)?\z",
        RegexOptions.CultureInvariant
    )]
    private static partial Regex DateRegex();
}
