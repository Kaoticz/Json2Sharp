using Json2SharpLib.Common;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using System.Numerics;
using System.Text.Json;

namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Defines how a language represents inferred types and names, using the aliases of the BCL types.
/// </summary>
/// <param name="language">The target language.</param>
/// <param name="typeNameHandler">Converts a JSON key into the requested name of a generated type.</param>
internal abstract class AliasedLanguageRules(Language language, Func<string, string> typeNameHandler) : LanguageRules(typeNameHandler)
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
        => J2SUtils.GetAliasName(jsonElement.ToBclType(), _language);

    /// <inheritdoc />
    public override string GetNumberType(NumberSamples numbers)
    {
        var type = (numbers.HasFraction)
            ? (numbers.RequiresDecimal) ? typeof(decimal) : typeof(double)
            : _integerTypes.FirstOrDefault(x => numbers.FitsRange(x.Min, x.Max)).Type ?? typeof(BigInteger);

        return J2SUtils.GetAliasName(type, _language);
    }

    /// <inheritdoc />
    public override string GetRequestedTypeName(string jsonName, bool isArrayElement)
        => TypeNameHandler((isArrayElement) ? jsonName.ToPascalCase() : jsonName);
}
