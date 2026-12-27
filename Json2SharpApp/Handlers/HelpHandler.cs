using Json2SharpApp.Common;
using Json2SharpApp.Extensions;
using Json2SharpApp.Models;
using Json2SharpLib.Enums;

namespace Json2SharpApp.Handlers;

/// <summary>
/// Contains methods that describe the conversion options.
/// </summary>
internal static class HelpHandler
{
    /// <summary>
    /// Gets the help about the conversion options.
    /// </summary>
    /// <param name="tokens">The conversion options provided along with the request for help.</param>
    /// <returns>The lines with the options of the selected language or with the general help if there is no such language.</returns>
    public static IReadOnlyList<string> GetHelp(IReadOnlyList<string> tokens)
    {
        return (tokens.Count is not 0
            && tokens.All(x => ConfigHandler.GetLanguagesThatAccept(x).Count is not 0)
            && SharedStatics.Languages.TryGetValue(tokens, out var language))
                ? GetLanguageOptions(language)
                : GetGeneralHelp();
    }

    /// <summary>
    /// Lists all options of a language.
    /// </summary>
    /// <param name="language">The language.</param>
    /// <returns>The lines with a title and the options.</returns>
    public static IReadOnlyList<string> GetLanguageOptions(Language language)
        => [$"Valid options for {language.GetDisplayName()}:", .. SharedStatics.LanguageGroups[language].Select(x => Format(x, x.Description))];

    /// <summary>
    /// Explains the format of the conversion options and lists the ones that all languages have.
    /// </summary>
    /// <returns>The lines of the help.</returns>
    private static IReadOnlyList<string> GetGeneralHelp()
    {
        return
        [
            "Conversion options:",
            "  The value of \"--config\" is a list of options separated by spaces, in any order. Use quotation marks if there is more than one.",
            "  Most groups accept a single option. Groups without an option use the default.",
            string.Empty,
            Format(SharedStatics.Languages, SharedStatics.Languages.Description),
            string.Empty,
            "Options of all languages:",
            .. GetSharedGroups(),
            string.Empty,
            "Examples:",
            "  json2sharp --input person.json --config \"java class merge\"",
            "  json2sharp --input first.json --input second.json --name Person",
            "  json2sharp --input person.json --output Person.kt --config \"kotlin package:com.example.models ind:2\"",
            string.Empty,
            "To see all options of a language, use \"--help\" with it:",
            "  json2sharp --help --config kotlin"
        ];
    }

    /// <summary>
    /// Lists the groups whose tokens are valid in all languages, except for the languages themselves.
    /// </summary>
    /// <returns>The lines with the groups.</returns>
    private static IEnumerable<string> GetSharedGroups()
    {
        return SharedStatics.LanguageGroups[SharedStatics.Languages.DefaultValue]
            .Where(x => x != SharedStatics.Languages)
            .Select(x => (Group: x, Others: SharedStatics.LanguageGroups
                .OrderBy(y => y.Key.GetDisplayName(), StringComparer.Ordinal)
                .Select(y => (Language: y.Key, Group: y.Value.FirstOrDefault(z => z.Name == x.Name && z.Tokens.ToHashSet().SetEquals(x.Tokens))))
                .ToArray()))
            .Where(x => x.Others.All(y => y.Group is not null))
            .Select(x =>
            {
                // Some languages have the same tokens with another default.
                var differences = x.Others
                    .Where(y => y.Group!.Description != x.Group.Description)
                    .Select(y => y.Language.GetDisplayName())
                    .ToArray();

                return Format(x.Group, x.Group.Description + ((differences.Length is 0) ? string.Empty : $"; different default in {string.Join(", ", differences)}"));
            });
    }

    /// <summary>
    /// Formats a group as a line of a list.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="description">The description of the group.</param>
    /// <returns>The line.</returns>
    private static string Format(ConfigGroup group, string description)
        => $"  {group.Name}: {description}";
}
