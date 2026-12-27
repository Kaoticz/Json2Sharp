using Json2SharpLib.Common;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions.Abstractions;
using System.Numerics;
using System.Text.Json;

namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Defines how a language represents inferred types and names, using the aliases of the BCL types.
/// </summary>
/// <param name="language">The target language.</param>
/// <param name="options">The parsing options.</param>
/// <param name="detectDurations">Whether text that represents a duration should have a duration type.</param>
internal abstract class AliasedLanguageRules(Language language, BaseLanguageOptions options, bool detectDurations) : LanguageRules(options)
{
    /// <summary>
    /// The integer types, in order of preference.
    /// </summary>
    private static readonly (Type Type, BigInteger Min, BigInteger Max)[] _integerTypes =
    [
        (typeof(int), int.MinValue, int.MaxValue),
        (typeof(uint), uint.MinValue, uint.MaxValue),
        (typeof(long), long.MinValue, long.MaxValue),
        (typeof(ulong), ulong.MinValue, ulong.MaxValue)
    ];

    private readonly Language _language = language;
    private readonly bool _detectDurations = detectDurations;

    /// <inheritdoc />
    public override string LanguageName
        => (_language is Language.CSharp) ? "C#" : _language.ToString();

    /// <inheritdoc />
    public override string BoolType
        => J2SUtils.GetAliasName(typeof(bool), _language);

    /// <inheritdoc />
    public override string TextType
        => J2SUtils.GetAliasName(typeof(string), _language);

    /// <inheritdoc />
    public override string UnknownType
        => J2SUtils.GetAliasName(typeof(object), _language);

    /// <inheritdoc />
    public override string GetTextType(JsonElement jsonElement)
    {
        var type = GetTextBclType(jsonElement);

        var isTextType = (type == typeof(Guid)) ? !DetectGuids
            : (type == typeof(DateTimeOffset) || type == typeof(DateTime) || type == typeof(DateOnly)) ? !DetectDates
            : type == typeof(TimeSpan) && !_detectDurations;

        return (isTextType) ? TextType : J2SUtils.GetAliasName(type, _language);
    }

    /// <inheritdoc />
    public override string GetNumberType(NumberSamples numbers)
    {
        var type = (numbers.HasFraction)
            ? (numbers.RequiresDecimal) ? typeof(decimal) : typeof(double)
            : _integerTypes.FirstOrDefault(x => numbers.FitsRange(x.Min, x.Max)).Type ?? typeof(BigInteger);

        return J2SUtils.GetAliasName(type, _language);
    }

    /// <summary>
    /// Gets the BCL type whose alias represents the specified JSON string, regardless of which kinds of text should be detected.
    /// </summary>
    /// <param name="jsonElement">The JSON string.</param>
    /// <returns>The BCL type.</returns>
    protected virtual Type GetTextBclType(JsonElement jsonElement)
        => jsonElement.ToBclType();
}
