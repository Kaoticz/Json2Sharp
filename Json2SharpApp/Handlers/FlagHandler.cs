using Json2SharpApp.Extensions;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Json2SharpApp.Handlers;

/// <summary>
/// Contains methods that validate the command-line flags.
/// </summary>
internal static class FlagHandler
{
    /// <summary>
    /// Gets all problems in the values of the flags.
    /// </summary>
    /// <param name="inputFile">The value of the input flag or <see langword="null"/> if it was not provided.</param>
    /// <param name="outputPath">The value of the output flag or <see langword="null"/> if it was not provided.</param>
    /// <param name="rootObjectName">The value of the name flag or <see langword="null"/> if it was not provided.</param>
    /// <param name="jsonString">The value of the JSON flag or <see langword="null"/> if it was not provided.</param>
    /// <param name="configOptions">The value of the configuration flag or <see langword="null"/> if it was not provided.</param>
    /// <param name="maxDepth">The value of the maximum depth flag or <see langword="null"/> if it was not provided.</param>
    /// <param name="language">The selected language or <see langword="null"/> if it could not be determined.</param>
    /// <param name="rules">The rules of the selected language or <see langword="null"/> if it could not be determined.</param>
    /// <returns>The error messages or an empty collection if all flags are valid.</returns>
    public static IReadOnlyList<string> GetErrors(FileInfo? inputFile, string? outputPath, string? rootObjectName, string? jsonString, string? configOptions, string? maxDepth, Language? language, LanguageRules? rules)
    {
        // "FileInfo.ToString()" returns the path as it was typed by the user.
        var errors = new (string Flag, string? Value)[]
            {
                ("--input", inputFile?.ToString()),
                ("--output", outputPath),
                ("--name", rootObjectName),
                ("--json", jsonString),
                ("--config", configOptions),
                ("--max-depth", maxDepth)
            }
            .Where(x => x.Value is not null && string.IsNullOrWhiteSpace(x.Value))
            .Select(x => $"Error: the value of \"{x.Flag}\" cannot be blank.")
            .ToList();

        if (jsonString is not null && inputFile is not null)
            errors.Add("Error: \"--json\" and \"--input\" cannot be used together.");

        if (!string.IsNullOrWhiteSpace(maxDepth) && !TryParseMaxDepth(maxDepth, out _))
            errors.Add($"Error: invalid maximum depth \"{maxDepth}\". It must be a whole number from 1 to {Json2SharpOptions.HighestMaxDepth}.");

        if (language is not null
            && Path.GetExtension(outputPath) is { Length: > 0 } extension
            && LanguageExt.TryGetLanguage(extension, out var extensionLanguage)
            && extensionLanguage != language)
            errors.Add($"Error: the extension \"{extension}\" of the output path \"{outputPath}\" does not match the selected language, {language.Value.GetDisplayName()}.");

        if (rules is not null && !string.IsNullOrWhiteSpace(rootObjectName) && !rules.IsValidTypeName(rootObjectName))
            errors.Add($"Error: {rules.GetInvalidTypeNameMessage(rootObjectName)}");

        return errors;
    }

    /// <summary>
    /// Converts the value of the maximum depth flag to a number.
    /// </summary>
    /// <param name="value">The value of the flag or <see langword="null"/> if it was not provided.</param>
    /// <param name="maxDepth">The maximum depth. It is only meaningful if the value is valid.</param>
    /// <returns><see langword="true"/> if the value is a depth accepted by the library, <see langword="false"/> otherwise.</returns>
    public static bool TryParseMaxDepth([NotNullWhen(true)] string? value, out int maxDepth)
    {
        // "NumberStyles.None" only accepts digits.
        return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out maxDepth)
            && maxDepth is >= 1 and <= Json2SharpOptions.HighestMaxDepth;
    }
}
