using Json2SharpLib.Common;
using System.Collections.Frozen;
using System.Globalization;
using System.Text;

namespace Json2SharpLib.Emitters.Go;

/// <summary>
/// Contains methods that create names in the naming convention of Go.
/// </summary>
internal static class GoNaming
{
    /// <summary>
    /// The text that comes before names that cannot be exported on their own.
    /// </summary>
    private const char _exportedPrefix = 'X';

    /// <summary>
    /// The text that comes before names that cannot be unexported on their own.
    /// </summary>
    private const char _unexportedPrefix = '_';

    /// <summary>
    /// The words that are always written in capitals.
    /// </summary>
    private static readonly FrozenSet<string> _initialisms = new[]
    {
        "ACL", "API", "ASCII", "CPU", "CSS", "DNS", "EOF", "GUID", "HTML", "HTTP", "HTTPS", "ID", "IP", "JSON", "LHS", "QPS", "RAM",
        "RHS", "RPC", "SLA", "SMTP", "SQL", "SSH", "TCP", "TLS", "TTL", "UDP", "UI", "UID", "UUID", "URI", "URL", "UTF8", "VM", "XML",
        "XMPP", "XSRF", "XSS"
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>
    /// Converts text to PascalCase, with initialisms in capitals.
    /// </summary>
    /// <param name="text">The text, which can have any character.</param>
    /// <returns>The converted text. It is empty if none of the characters can be used and it may not be an exported name.</returns>
    public static string ToPascalCase(string text)
        => string.Concat(GetWords(text).Select(Capitalize));

    /// <summary>
    /// Checks if a name is visible to other packages.
    /// </summary>
    /// <param name="name">The name. It cannot be empty.</param>
    /// <returns><see langword="true"/> if the name starts with an uppercase letter, <see langword="false"/> otherwise.</returns>
    public static bool IsExported(string name)
        => Rune.TryGetRuneAt(name, 0, out var first) && Rune.IsUpper(first);

    /// <summary>
    /// Converts a name to one that is visible to other packages.
    /// </summary>
    /// <param name="name">The name. It cannot be empty.</param>
    /// <returns>The exported name.</returns>
    public static string ToExported(string name)
    {
        if (IsExported(name))
            return name;

        var exportedName = CapitalizeStart(name);

        // Digits, underscores and the letters of several alphabets have no uppercase form.
        return (IsExported(exportedName))
            ? exportedName
            : _exportedPrefix + name;
    }

    /// <summary>
    /// Converts a name to one that is only visible to its own package. An initialism at the start is converted as a whole.
    /// </summary>
    /// <param name="name">The name. It cannot be empty.</param>
    /// <returns>The unexported name.</returns>
    public static string ToUnexported(string name)
    {
        var length = GetInitialismLength(name);
        var unexportedName = (length is 0)
            ? ChangeFirst(name, Rune.ToLowerInvariant)
            : name[..length].ToLowerInvariant() + name[length..];

        // A few uppercase letters have no lowercase form, and digits cannot be the first character of an identifier.
        return (IsExported(unexportedName) || char.IsDigit(unexportedName[0]))
            ? _unexportedPrefix + unexportedName
            : unexportedName;
    }

    /// <summary>
    /// Changes the start of a name to uppercase, so it can be placed after another one. An initialism at the start is converted as a whole.
    /// </summary>
    /// <param name="name">The name. It cannot be empty.</param>
    /// <returns>The name, which is not exported if its first character has no uppercase form.</returns>
    public static string CapitalizeStart(string name)
    {
        var length = GetInitialismLength(name);

        return (length is 0)
            ? ChangeFirst(name, Rune.ToUpperInvariant)
            : name[..length].ToUpperInvariant() + name[length..];
    }

    /// <summary>
    /// Checks if a character is a letter in the specification of Go.
    /// </summary>
    /// <param name="character">The character.</param>
    /// <returns><see langword="true"/> if an identifier can start with the character, <see langword="false"/> otherwise.</returns>
    public static bool IsIdentifierStart(Rune character)
        => character.Value is '_' || Rune.IsLetter(character);

    /// <summary>
    /// Checks if a package can have the specified name.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns><see langword="true"/> if the name is valid, <see langword="false"/> otherwise.</returns>
    public static bool IsPackageName(string? name)
    {
        return name is { Length: > 0 }
            && name is not "_"
            && !Keywords.Go.Contains(name)
            && IsIdentifierStart(name.EnumerateRunes().First())
            && name.EnumerateRunes().All(x => IsIdentifierStart(x) || Rune.IsDigit(x));
    }

    /// <summary>
    /// Gets the message that explains why a package name is not valid.
    /// </summary>
    /// <param name="name">The name of the package.</param>
    /// <returns>The error message.</returns>
    public static string GetInvalidPackageNameMessage(string? name)
        => $"\"{name}\" is not a valid package name in Go. It must be an identifier that is neither a keyword nor \"_\".";

    /// <summary>
    /// Splits text into words. Everything that is not a letter or a digit is removed.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The words, with their original casing.</returns>
    private static IEnumerable<string> GetWords(string text)
    {
        // Marks are not separators, but they are not valid in identifiers unless they are part of a letter.
        var characters = text.Normalize()
            .EnumerateRunes()
            .Where(x => !IsMark(x))
            .ToArray();

        var start = 0;

        for (var index = 0; index <= characters.Length; index++)
        {
            var isSeparator = index == characters.Length || !Rune.IsLetterOrDigit(characters[index]);

            if (!isSeparator && (index == start || !IsWordStart(characters, index)))
                continue;

            if (index != start)
                yield return string.Concat(characters[start..index]);

            start = (isSeparator) ? index + 1 : index;
        }
    }

    /// <summary>
    /// Checks if a character that comes after another one is the start of a new word because of its casing.
    /// </summary>
    /// <param name="characters">The characters.</param>
    /// <param name="index">The position of the character. It cannot be the first one.</param>
    /// <returns><see langword="true"/> if the character starts a word, <see langword="false"/> otherwise.</returns>
    private static bool IsWordStart(Rune[] characters, int index)
    {
        // The last letter of a sequence of capitals belongs to the next word, such as in "HTTPServer".
        return Rune.IsUpper(characters[index])
            && (!Rune.IsUpper(characters[index - 1]) || (index + 1 < characters.Length && Rune.IsLower(characters[index + 1])));
    }

    /// <summary>
    /// Capitalizes a word.
    /// </summary>
    /// <param name="word">The word.</param>
    /// <returns>The word in capitals if it is an initialism, or with only its first letter in capitals otherwise.</returns>
    private static string Capitalize(string word)
    {
        var upperWord = word.ToUpperInvariant();

        // Numbers are not separated from the word before them, such as in "userID2".
        return (_initialisms.Contains(upperWord) || _initialisms.Contains(upperWord.TrimEnd([.. "0123456789"])))
            ? upperWord
            : ChangeFirst(word.ToLowerInvariant(), Rune.ToUpperInvariant);
    }

    /// <summary>
    /// Gets the length of the initialism at the start of a name, regardless of its casing.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns>The length of the initialism or zero if the first word is not one.</returns>
    private static int GetInitialismLength(string name)
    {
        // "HTTPServer" starts with "HTTP", even though it also has the letters of "HTTPS".
        return _initialisms
            .Where(x => name.StartsWith(x, StringComparison.OrdinalIgnoreCase) && (name.Length == x.Length || !Rune.TryGetRuneAt(name, x.Length, out var next) || !Rune.IsLower(next)))
            .Select(x => x.Length)
            .DefaultIfEmpty()
            .Max();
    }

    /// <summary>
    /// Changes the first character of a name.
    /// </summary>
    /// <param name="name">The name. It cannot be empty.</param>
    /// <param name="converter">Converts the character.</param>
    /// <returns>The changed name.</returns>
    private static string ChangeFirst(string name, Func<Rune, Rune> converter)
    {
        return (Rune.TryGetRuneAt(name, 0, out var first))
            ? converter(first) + name[first.Utf16SequenceLength..]
            : name;
    }

    /// <summary>
    /// Checks if a character modifies the one before it.
    /// </summary>
    /// <param name="character">The character.</param>
    /// <returns><see langword="true"/> if the character is a mark, <see langword="false"/> otherwise.</returns>
    private static bool IsMark(Rune character)
        => Rune.GetUnicodeCategory(character) is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark or UnicodeCategory.EnclosingMark;
}
