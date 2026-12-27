using System.Collections.Frozen;

namespace Json2SharpLib.Emitters.Kotlin;

/// <summary>
/// Contains methods that validate the names of Kotlin packages.
/// </summary>
internal static class KotlinNaming
{
    /// <summary>
    /// The keywords that can never be identifiers. The others are common in the names of packages, such as "data".
    /// </summary>
    private static readonly FrozenSet<string> _hardKeywords = new[]
    {
        "as", "break", "class", "continue", "do", "else", "false", "for", "fun", "if", "in", "interface", "is", "null", "object",
        "package", "return", "super", "this", "throw", "true", "try", "typealias", "typeof", "val", "var", "when", "while"
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>
    /// The rules that define what an identifier is. They don't depend on the options.
    /// </summary>
    private static readonly KotlinRules _rules = new(new(), null);

    /// <summary>
    /// Checks if a package can have the specified name.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns><see langword="true"/> if the name is valid, <see langword="false"/> otherwise.</returns>
    public static bool IsPackageName(string? name)
        => name is not null && name.Split('.').All(static x => _rules.IsIdentifier(x) && !_hardKeywords.Contains(x));

    /// <summary>
    /// Gets the message that explains why a package name is not valid.
    /// </summary>
    /// <param name="name">The name of the package.</param>
    /// <returns>The error message.</returns>
    public static string GetInvalidPackageNameMessage(string? name)
        => $"\"{name}\" is not a valid package name in Kotlin. It must have one or more identifiers separated by periods, and none of them can be a keyword or only have underscores.";
}
