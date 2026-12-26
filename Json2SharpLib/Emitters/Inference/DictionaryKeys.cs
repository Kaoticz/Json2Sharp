using System.Globalization;
using System.Text.RegularExpressions;

namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Contains methods that recognize the keys of dictionaries.
/// </summary>
internal static partial class DictionaryKeys
{
    /// <summary>
    /// Checks if a JSON key looks like data instead of the name of a property.
    /// </summary>
    /// <param name="jsonName">The JSON key.</param>
    /// <returns><see langword="true"/> if the key is a whole number, a GUID, or an ISO 8601 date with or without time, <see langword="false"/> otherwise.</returns>
    public static bool LooksLikeData(string jsonName)
    {
        var match = DataRegex().Match(jsonName);

        return match.Success
            && (!match.Groups["date"].Success || DateOnly.TryParseExact(match.Groups["date"].ValueSpan, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _));
    }

    /// <summary>
    /// Matches whole numbers, GUIDs and dates. The days of the dates have to be checked separately.
    /// </summary>
    [GeneratedRegex(
        """
        \A(?:
            -?[0-9]+
            | [0-9a-fA-F]{8}(?:-[0-9a-fA-F]{4}){3}-[0-9a-fA-F]{12}
            | (?<date>[0-9]{4}-[0-9]{2}-[0-9]{2})
                (?:T(?:[01][0-9]|2[0-3]):[0-5][0-9](?::[0-5][0-9](?:\.[0-9]+)?)?(?:Z|[+-](?:[01][0-9]|2[0-3]):[0-5][0-9])?)?
        )\z
        """,
        RegexOptions.CultureInvariant | RegexOptions.IgnorePatternWhitespace
    )]
    private static partial Regex DataRegex();
}
