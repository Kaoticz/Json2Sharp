using Json2SharpLib.Emitters.Go;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpApp.Models;

/// <summary>
/// Represents the tokens that define the name of a Go package. The name is case-sensitive.
/// </summary>
internal sealed class PackageNameGroup() : ConfigGroup("Package name")
{
    private const string _prefix = "package:";

    /// <inheritdoc />
    public override string Description { get; } = $"{_prefix} followed by the name of the package, case-sensitive (default: {_prefix}{Json2SharpGoOptions.DefaultPackageName})";

    /// <inheritdoc />
    public override bool Contains(string token)
        => token.StartsWith(_prefix, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    public override IReadOnlyList<string> GetTokenErrors(string token)
    {
        var name = GetName(token);

        return (name.Length is 0) ? [$"Error: \"{token}\" has no name. It must have the name of a package, such as \"{_prefix}models\"."]
            : (GoNaming.IsPackageName(name)) ? []
            : [$"Error: {GoNaming.GetInvalidPackageNameMessage(name)}"];
    }

    /// <inheritdoc />
    public override IReadOnlyList<string> GetConflicts(IReadOnlyList<string> tokens)
    {
        var validTokens = Find(tokens)
            .Where(x => GetTokenErrors(x).Count is 0)
            .ToArray();

        return (validTokens.Select(GetName).Distinct(StringComparer.Ordinal).Count() > 1)
            ? validTokens
            : [];
    }

    /// <summary>
    /// Gets the name defined by the tokens of this group.
    /// </summary>
    /// <param name="tokens">All tokens provided by the user. They must be valid.</param>
    /// <returns>The name or the default if there is no token of this group.</returns>
    public string GetValue(IReadOnlyList<string> tokens)
        => (tokens.FirstOrDefault(Contains) is { } token) ? GetName(token) : Json2SharpGoOptions.DefaultPackageName;

    /// <summary>
    /// Gets the name defined by a token of this group.
    /// </summary>
    /// <param name="token">The token.</param>
    /// <returns>The name, which may not be valid.</returns>
    private static string GetName(string token)
        => token[_prefix.Length..];
}
