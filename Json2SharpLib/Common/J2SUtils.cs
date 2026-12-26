using Json2SharpLib.Enums;
using System.Collections.Frozen;

namespace Json2SharpLib.Common;

/// <summary>
/// Json2Sharp utility methods.
/// </summary>
internal static class J2SUtils
{
    private static readonly FrozenDictionary<Type, string> _emptyAliasTypes = new Dictionary<Type, string>(0).ToFrozenDictionary();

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
            Language.Dart => TypeAliases.DartAliasTypes,
            _ => _emptyAliasTypes
        };

        return (aliases.TryGetValue(type, out var aliasName))
            ? aliasName
            : throw new InvalidOperationException($"There is no alias associated with the {type.Name} BCL type for the {language} language.");
    }
}