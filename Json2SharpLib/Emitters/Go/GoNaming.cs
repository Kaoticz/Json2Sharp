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
    /// <param name="name">The name.</param>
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
        var exportedName = ChangeFirst(name, Rune.ToUpperInvariant);

        // Digits, underscores and the letters of several alphabets have no uppercase form.
        return (IsExported(exportedName))
            ? exportedName
            : _exportedPrefix + name;
    }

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
    /// Changes the first character of a name.
    /// </summary>
    /// <param name="name">The name.</param>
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
