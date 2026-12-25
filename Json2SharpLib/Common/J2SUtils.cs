using Json2SharpLib.Enums;
using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Json2SharpLib.Common;

/// <summary>
/// Json2Sharp utility methods.
/// </summary>
internal static class J2SUtils
{
    private static readonly FrozenDictionary<Type, string> _emptyAliasTypes = new Dictionary<Type, string>(0).ToFrozenDictionary();

    /// <summary>
    /// Removes illegal characters from an object name.
    /// </summary>
    /// <param name="objectName">The name of the object.</param>
    /// <param name="replacement">The string to replace bad characters with.</param>
    /// <returns>The sanitized object name.</returns>
    /// <exception cref="ArgumentNullException">Occurs when <paramref name="replacement"/> is <see langword="null"/>.</exception>
    [return: NotNullIfNotNull(nameof(objectName))]
    public static string? SanitizeObjectName(string? objectName, string replacement = "")
    {
        ArgumentNullException.ThrowIfNull(replacement, nameof(replacement));

        if (string.IsNullOrWhiteSpace(objectName))
            return objectName;

        var stringBuilder = new StringBuilder();
        var hasInvalidChar = false;

        foreach (var letter in objectName.AsSpan())
        {
            if (char.IsLetterOrDigit(letter))
                stringBuilder.Append(letter);
            else
            {
                hasInvalidChar = true;
                stringBuilder.Append(replacement);
            }
        }

        if (hasInvalidChar)
            return stringBuilder.ToStringAndClear();

        stringBuilder.Clear();
        return objectName;
    }

    /// <summary>
    /// Gets the alias for the given <paramref name="type"/>.
    /// </summary>
    /// <param name="type">The type to get the alias name from.</param>
    /// <param name="language">The programming language to get the alias from.</param>
    /// <returns>The alias name of <paramref name="type"/>.</returns>
    /// <exception cref="InvalidOperationException">Occurs when the alias is not found.</exception>
    public static string GetAliasName(Type type, Language language)
    {
        var aliases = language switch
        {
            Language.CSharp => TypeAliases.CSharpAliasTypes,
            Language.Python => TypeAliases.PythonAliasTypes,
            Language.Java => TypeAliases.JavaAliasTypes,
            Language.Kotlin => TypeAliases.KotlinAliasTypes,
            _ => _emptyAliasTypes
        };

        return (aliases.TryGetValue(type, out var aliasName))
            ? aliasName
            : throw new InvalidOperationException($"There is no alias associated with the {type.Name} BCL type for the {language} language.");
    }
}