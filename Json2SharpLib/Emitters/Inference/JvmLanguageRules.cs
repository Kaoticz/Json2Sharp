using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions.Abstractions;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Defines how the languages that use the Java standard library represent inferred types and names.
/// </summary>
/// <param name="language">The target language.</param>
/// <param name="options">The parsing options.</param>
/// <param name="detectDurations">Whether text that represents a duration should have a duration type.</param>
/// <remarks>Dates and durations are only detected if the default parser of their <c>java.time</c> type accepts them.</remarks>
internal abstract partial class JvmLanguageRules(Language language, BaseLanguageOptions options, bool detectDurations)
    : AliasedLanguageRules(language, options, detectDurations)
{
    /// <inheritdoc />
    protected override Type GetTextBclType(JsonElement jsonElement)
    {
        if (jsonElement.TryGetGuid(out _))
            return typeof(Guid);

        var text = jsonElement.GetString()!;

        if (DurationRegex().IsMatch(text))
            return typeof(TimeSpan);

        var match = DateRegex().Match(text);

        return (!match.Success || !DateOnly.TryParseExact(match.Groups["date"].ValueSpan, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)) ? typeof(string)
            : (match.Groups["offset"].Success) ? typeof(DateTimeOffset)
            : (match.Groups["time"].Success) ? typeof(DateTime)
            : typeof(DateOnly);
    }

    /// <summary>
    /// Matches dates, with or without time and offset. The days have to be checked separately. <br />
    /// The fraction has at most 9 digits and the offset is at most 18 hours, which are the limits of <c>java.time</c>.
    /// </summary>
    [GeneratedRegex(
        """
        \A(?<date>[0-9]{4}-[0-9]{2}-[0-9]{2})
        (?:
            (?<time>T(?:[01][0-9]|2[0-3]):[0-5][0-9](?::[0-5][0-9](?:\.[0-9]{1,9})?)?)
            (?<offset>Z|[+-](?:(?:0[0-9]|1[0-7]):[0-5][0-9]|18:00))?
        )?\z
        """,
        RegexOptions.CultureInvariant | RegexOptions.IgnorePatternWhitespace
    )]
    private static partial Regex DateRegex();

    /// <summary>
    /// Matches ISO 8601 durations with at least one amount of days, hours, minutes or seconds. <br />
    /// The amounts have at most 14 digits, so that their sum always fits in <c>java.time.Duration</c>.
    /// </summary>
    [GeneratedRegex(
        """
        \A[+-]?P(?=[0-9T+-])
        (?:[+-]?[0-9]{1,14}D)?
        (?:T(?=[0-9+-])
            (?:[+-]?[0-9]{1,14}H)?
            (?:[+-]?[0-9]{1,14}M)?
            (?:[+-]?[0-9]{1,14}(?:[.,][0-9]{1,9})?S)?
        )?\z
        """,
        RegexOptions.CultureInvariant | RegexOptions.IgnorePatternWhitespace
    )]
    private static partial Regex DurationRegex();
}
