using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions.Abstractions;
using System.Collections.Frozen;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Defines how a language represents inferred types and names.
/// </summary>
/// <param name="options">The parsing options.</param>
internal abstract class LanguageRules(BaseLanguageOptions options)
{
    /// <summary>
    /// The text that comes after the default name of types that are used by arrays and dictionaries.
    /// </summary>
    private const string _itemSuffix = "Item";

    private readonly Func<TypeNameContext, string> _typeNameHandler = options.TypeNameHandler;

    private readonly FrozenSet<string> _dictionaryNames = options.DictionaryNames.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>
    /// Whether objects whose keys look like data should be dictionaries.
    /// </summary>
    public bool DetectDictionaries { get; } = options.DetectDictionaries;

    /// <summary>
    /// Whether text that represents a date should have a date type.
    /// </summary>
    protected bool DetectDates { get; } = options.DetectDates;

    /// <summary>
    /// Whether text that represents a GUID should have a GUID type.
    /// </summary>
    protected bool DetectGuids { get; } = options.DetectGuids;

    /// <summary>
    /// Whether types with identical members should be merged, even if their names are different.
    /// </summary>
    public bool MergeIdenticalTypes { get; } = options.MergeIdenticalTypes;

    /// <summary>
    /// The name of the language, as it should be shown to the user.
    /// </summary>
    public abstract string LanguageName { get; }

    /// <summary>
    /// The name of the boolean type.
    /// </summary>
    public abstract string BoolType { get; }

    /// <summary>
    /// The name of the type that fits any text.
    /// </summary>
    public abstract string TextType { get; }

    /// <summary>
    /// The name of the type that fits any value.
    /// </summary>
    public abstract string UnknownType { get; }

    /// <summary>
    /// The name of members whose JSON key has no meaningful characters.
    /// </summary>
    protected virtual string BlankMemberName
        => "field";

    /// <summary>
    /// Whether the code of a member whose key can be missing is different from the code of a nullable member.
    /// </summary>
    protected virtual bool HasMissingKeySyntax
        => SeparatesMissingAndNull;

    /// <summary>
    /// Whether the language distinguishes keys that can be missing, values that can be null, and members with both.
    /// If it does not, the type of a member whose key can be missing is nullable.
    /// </summary>
    public virtual bool SeparatesMissingAndNull
        => false;

    /// <summary>
    /// Gets the most specific type that fits the specified JSON string.
    /// </summary>
    /// <param name="jsonElement">The JSON string.</param>
    /// <returns>The name of the type.</returns>
    public abstract string GetTextType(JsonElement jsonElement);

    /// <summary>
    /// Gets the type that fits all specified numbers.
    /// </summary>
    /// <param name="numbers">The numbers.</param>
    /// <returns>The name of the type.</returns>
    public abstract string GetNumberType(NumberSamples numbers);

    /// <summary>
    /// Checks if the objects of a JSON key are always dictionaries.
    /// </summary>
    /// <param name="jsonName">The JSON key.</param>
    /// <returns><see langword="true"/> if the objects are dictionaries, <see langword="false"/> if that depends on their contents.</returns>
    public bool IsDictionaryName(string jsonName)
        => _dictionaryNames.Contains(jsonName);

    /// <summary>
    /// Checks if a generated type cannot have the specified name.
    /// </summary>
    /// <param name="typeName">The name of the type.</param>
    /// <returns><see langword="true"/> if the name is a keyword or hides something used by the generated code, <see langword="false"/> otherwise.</returns>
    public abstract bool IsReservedTypeName(string typeName);

    /// <summary>
    /// Gets the names of the types that external tools create for a generated type. Other generated types cannot have them.
    /// </summary>
    /// <param name="typeName">The name of the generated type.</param>
    /// <returns>The names of the types.</returns>
    public virtual IEnumerable<string> GetDerivedTypeNames(string typeName)
        => [];

    /// <summary>
    /// Checks if a nested type cannot have the specified name. Unlike the root, nested types are used by the code of other types.
    /// </summary>
    /// <param name="typeName">The name of the type.</param>
    /// <returns><see langword="true"/> if the name is reserved, <see langword="false"/> otherwise.</returns>
    public virtual bool IsReservedNestedTypeName(string typeName)
        => IsReservedTypeName(typeName);

    /// <summary>
    /// Escapes text so it can be placed inside a string literal.
    /// </summary>
    /// <param name="text">The text to be escaped.</param>
    /// <returns>The escaped text.</returns>
    public abstract string EscapeString(string text);

    /// <summary>
    /// Converts a JSON key that has meaningful characters into the name of a member.
    /// </summary>
    /// <param name="jsonName">The JSON key.</param>
    /// <returns>The name of the member or a blank name if none of the characters can be used.</returns>
    protected abstract string ConvertMemberName(string jsonName);

    /// <summary>
    /// Gets the code of the specified type.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <param name="innermostName">The name of the type left after removing all arrays and dictionaries.</param>
    /// <returns>The code of the type.</returns>
    protected abstract string GetTypeCode(InferredType type, string innermostName);

    /// <summary>
    /// Gets the code of the specified type. Generated types must have been named beforehand.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The code of the type.</returns>
    public string GetTypeCode(InferredType type)
        => GetTypeCode(type, type.Innermost.Object?.Name ?? type.Innermost.Scalar!);

    /// <summary>
    /// Gets text that is equal for members whose generated code only differs in their names.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <returns>The signature of the member.</returns>
    public virtual string GetMemberSignature(InferredMember member)
    {
        var typeSignature = GetTypeCode(member.Type, member.Type.Innermost.Object?.Signature ?? member.Type.Innermost.Scalar!);

        return (HasMissingKeySyntax && member.CanBeMissing)
            ? typeSignature + " missing"
            : typeSignature;
    }

    /// <summary>
    /// Gets the final name of the root type. Most languages use it exactly as it was provided.
    /// </summary>
    /// <param name="typeName">The name provided by the user.</param>
    /// <returns>The name of the root type.</returns>
    public virtual string GetRootTypeName(string typeName)
        => typeName;

    /// <summary>
    /// Converts text to the default naming convention of types.
    /// </summary>
    /// <param name="text">The text, which can have any character.</param>
    /// <param name="suffix">The text that comes after the converted name.</param>
    /// <returns>The name, which can be blank, reserved or start with a digit.</returns>
    public virtual string GetDefaultTypeName(string text, string suffix = "")
        => text.ToPascalCase() + suffix;

    /// <summary>
    /// Adds the name of another type to the start of a type name that is not available.
    /// </summary>
    /// <param name="prefix">The name of the other type.</param>
    /// <param name="typeName">The name that is not available.</param>
    /// <returns>The new name.</returns>
    public virtual string AddTypeNamePrefix(string prefix, string typeName)
        => prefix + typeName;

    /// <summary>
    /// Gets the name a generated type should have if there are no clashes.
    /// </summary>
    /// <param name="jsonName">The JSON key.</param>
    /// <param name="kind">Where the JSON objects of the type were found.</param>
    /// <param name="parents">The JSON keys of the parents, from the root to the direct parent.</param>
    /// <returns>The requested name, which can be blank, reserved or start with a digit.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the type name handler returns text that cannot be fixed.</exception>
    public string GetRequestedTypeName(string jsonName, TypeNameKind kind, IReadOnlyList<string> parents)
    {
        var defaultName = GetDefaultTypeName(jsonName, (kind is TypeNameKind.Object) ? string.Empty : _itemSuffix);
        var name = _typeNameHandler(new(jsonName, kind, parents, defaultName)) ?? string.Empty;

        // Leading digits are fixed later, so only what comes after them matters.
        return (TypeNaming.IsBlank(name) || IsIdentifier((char.IsDigit(name[0])) ? '_' + name : name))
            ? name
            : throw new InvalidOperationException($"The type name handler returned \"{name}\" for the key \"{jsonName}\", which is not a valid type name in {LanguageName}.");
    }

    /// <summary>
    /// Converts a type name to the form the language uses to compare identifiers.
    /// </summary>
    /// <param name="typeName">The name of the type.</param>
    /// <returns>The normalized name.</returns>
    public virtual string NormalizeTypeName(string typeName)
        => typeName;

    /// <summary>
    /// Checks if the root type can have the specified name.
    /// </summary>
    /// <param name="typeName">The name of the type.</param>
    /// <returns><see langword="true"/> if the name is an identifier and is not reserved, <see langword="false"/> otherwise.</returns>
    public bool IsValidTypeName(string typeName)
    {
        return IsIdentifier(typeName)
            && NormalizeTypeName(typeName) is var normalizedName
            && IsIdentifier(normalizedName)
            && !IsReservedTypeName(GetRootTypeName(normalizedName));
    }

    /// <summary>
    /// Gets the message that explains why a type name is not valid.
    /// </summary>
    /// <param name="typeName">The name of the type.</param>
    /// <returns>The error message.</returns>
    public string GetInvalidTypeNameMessage(string typeName)
        => $"\"{typeName}\" is not a valid type name in {LanguageName}. It must be an identifier that is neither a keyword nor used by the generated code.";

    /// <summary>
    /// Checks if the specified text has the format of an identifier. Keywords are also identifiers.
    /// </summary>
    /// <param name="text">The text to be checked.</param>
    /// <returns><see langword="true"/> if the text is an identifier, <see langword="false"/> otherwise.</returns>
    public virtual bool IsIdentifier(string text)
        => text is { Length: > 0 } && text.EnumerateRunes().Select((x, index) => (index is 0) ? IsIdentifierStart(x) : IsIdentifierPart(x)).All(x => x);

    /// <summary>
    /// Checks if a character can be the first one of an identifier.
    /// </summary>
    /// <param name="character">The character to be checked.</param>
    /// <returns><see langword="true"/> if an identifier can start with the character, <see langword="false"/> otherwise.</returns>
    protected virtual bool IsIdentifierStart(Rune character)
        => character.Value is '_' || Rune.IsLetter(character) || Rune.GetUnicodeCategory(character) is UnicodeCategory.LetterNumber;

    /// <summary>
    /// Checks if a character can be in an identifier, after the first one.
    /// </summary>
    /// <param name="character">The character to be checked.</param>
    /// <returns><see langword="true"/> if an identifier can contain the character, <see langword="false"/> otherwise.</returns>
    protected virtual bool IsIdentifierPart(Rune character)
    {
        return IsIdentifierStart(character)
            || Rune.GetUnicodeCategory(character)
                is UnicodeCategory.DecimalDigitNumber
                or UnicodeCategory.NonSpacingMark
                or UnicodeCategory.SpacingCombiningMark
                or UnicodeCategory.ConnectorPunctuation;
    }

    /// <summary>
    /// Gets the name of a member, without taking other members into account.
    /// </summary>
    /// <param name="jsonName">The JSON key.</param>
    /// <returns>The name of the member.</returns>
    public string GetMemberName(string jsonName)
    {
        var name = ConvertMemberName(jsonName);
        return (TypeNaming.IsBlank(name)) ? BlankMemberName : name;
    }

    /// <summary>
    /// Gets the text that comes before the number of a member whose name is not available.
    /// </summary>
    /// <param name="memberName">The name of the member.</param>
    /// <returns>The text before the number.</returns>
    public virtual string GetNumberedMemberPrefix(string memberName)
        => memberName;

    /// <summary>
    /// Gets a function that checks if a member of the specified type can have a certain name, regardless of the other members.
    /// </summary>
    /// <param name="parent">The type that contains the members. It must have been named beforehand.</param>
    /// <returns>The function.</returns>
    public virtual Func<InferredMember, string, bool> GetMemberNameValidator(InferredObject parent)
        => static (_, _) => true;

    /// <summary>
    /// Gets the identifier that represents the specified member name in code.
    /// </summary>
    /// <param name="memberName">The name of the member.</param>
    /// <returns>The identifier.</returns>
    public virtual string ToIdentifier(string memberName)
        => memberName;

    /// <summary>
    /// Escapes text so it can be placed inside a string literal.
    /// </summary>
    /// <param name="text">The text to be escaped.</param>
    /// <param name="specialCharacters">The printable characters that must be preceded by a backslash, besides the backslash.</param>
    /// <param name="unicodeEscaper">Gets the escape sequence of an invisible character.</param>
    /// <returns>The escaped text.</returns>
    protected static string EscapeString(string text, string specialCharacters, Func<char, string> unicodeEscaper)
    {
        var stringBuilder = new StringBuilder(text.Length);

        foreach (var character in text)
        {
            _ = character switch
            {
                '\\' => stringBuilder.Append(@"\\"),
                '\n' => stringBuilder.Append(@"\n"),
                '\r' => stringBuilder.Append(@"\r"),
                '\t' => stringBuilder.Append(@"\t"),
                _ when specialCharacters.Contains(character) => stringBuilder.Append('\\').Append(character),
                _ when IsInvisible(character) => stringBuilder.Append(unicodeEscaper(character)),
                _ => stringBuilder.Append(character)
            };
        }

        return stringBuilder.ToString();
    }

    /// <summary>
    /// Checks if a character is a control, formatting, or line separator character. <br />
    /// Some languages reject them in string literals.
    /// </summary>
    /// <param name="character">The character to be checked.</param>
    /// <returns><see langword="true"/> if the character is invisible, <see langword="false"/> otherwise.</returns>
    private static bool IsInvisible(char character)
    {
        return char.GetUnicodeCategory(character)
            is UnicodeCategory.Control
            or UnicodeCategory.Format
            or UnicodeCategory.LineSeparator
            or UnicodeCategory.ParagraphSeparator;
    }
}
