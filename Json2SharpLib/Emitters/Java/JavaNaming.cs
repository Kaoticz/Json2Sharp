using Json2SharpLib.Common;
using System.Collections.Frozen;

namespace Json2SharpLib.Emitters.Java;

/// <summary>
/// Contains methods that validate the names of Java packages.
/// </summary>
internal static class JavaNaming
{
    /// <summary>
    /// The rules that define what an identifier is. They don't depend on the options.
    /// </summary>
    private static readonly JavaRules _rules = new(new(), false, FrozenSet<string>.Empty);

    /// <summary>
    /// Checks if a package can have the specified name.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns><see langword="true"/> if the name is valid, <see langword="false"/> otherwise.</returns>
    public static bool IsPackageName(string? name)
        => name is not null && name.Split('.').All(static x => _rules.IsIdentifier(x) && x is not "_" && !Keywords.Java.Contains(x));

    /// <summary>
    /// Gets the message that explains why a package name is not valid.
    /// </summary>
    /// <param name="name">The name of the package.</param>
    /// <returns>The error message.</returns>
    public static string GetInvalidPackageNameMessage(string? name)
        => $"\"{name}\" is not a valid package name in Java. It must have one or more identifiers separated by periods, and none of them can be a keyword or \"_\".";
}
