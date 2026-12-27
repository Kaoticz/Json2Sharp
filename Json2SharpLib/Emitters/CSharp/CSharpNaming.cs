using Json2SharpLib.Common;
using System.Collections.Frozen;

namespace Json2SharpLib.Emitters.CSharp;

/// <summary>
/// Contains methods that validate the names of C# namespaces.
/// </summary>
internal static class CSharpNaming
{
    /// <summary>
    /// The names used by the generated code. A namespace with one of them would hide what they refer to.
    /// </summary>
    private static readonly FrozenSet<string> _usedNames = new[]
    {
        "DateTime", "DateTimeOffset", "TimeSpan", "Guid", "BigInteger", "Dictionary", "JsonPropertyNameAttribute", "JsonPropertyAttribute"
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>
    /// The rules that define what an identifier is. They don't depend on the options.
    /// </summary>
    private static readonly CSharpRules _rules = new(new(), false, FrozenSet<string>.Empty);

    /// <summary>
    /// Checks if the specified text can be the name of the namespace of the generated types.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns><see langword="true"/> if the name is valid, <see langword="false"/> otherwise.</returns>
    public static bool IsNamespace(string? name)
        => name is not null && name.Split('.').All(x => _rules.IsIdentifier(x) && !Keywords.CSharp.Contains(x) && !_usedNames.Contains(x));

    /// <summary>
    /// Gets the message that explains why a namespace is not valid.
    /// </summary>
    /// <param name="name">The name of the namespace.</param>
    /// <returns>The error message.</returns>
    public static string GetInvalidNamespaceMessage(string? name)
    {
        var usedName = name?.Split('.').FirstOrDefault(_usedNames.Contains);

        return $"\"{name}\" is not a valid namespace in C#. " + (
            (usedName is null)
                ? "It must have one or more identifiers separated by periods, and none of them can be a keyword."
                : $"\"{usedName}\" would hide a name used by the generated code."
        );
    }
}
