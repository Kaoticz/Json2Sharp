namespace Json2SharpApp.Models;

/// <summary>
/// Represents the tokens that define the name of what contains the generated types, such as a package. The name is case-sensitive.
/// </summary>
/// <param name="name">The name of the group.</param>
/// <param name="kind">What the name belongs to, in lowercase.</param>
/// <param name="validator">Checks if a name is valid.</param>
/// <param name="errorFactory">Creates the message that explains why a name is not valid.</param>
/// <param name="defaultValue">
/// The name to use when the user does not provide any token of this group or <see langword="null"/> if there should be none.
/// </param>
internal sealed class NameGroup(string name, string kind, Func<string, bool> validator, Func<string, string> errorFactory, string? defaultValue = null) : ConfigGroup(name)
{
    private readonly string _prefix = $"{kind}:";

    /// <inheritdoc />
    public override string Description { get; } = $"{kind}: followed by the name of the {kind}, case-sensitive "
        + $"(default: {((defaultValue is null) ? $"no {kind}" : $"{kind}:{defaultValue}")})";

    /// <inheritdoc />
    public override IReadOnlyList<string> Tokens { get; } = [$"{kind}:"];

    /// <inheritdoc />
    public override bool IsCaseSensitive
        => true;

    /// <inheritdoc />
    public override bool Contains(string token)
        => token.StartsWith(_prefix, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    public override IReadOnlyList<string> GetTokenErrors(string token)
    {
        var name = GetName(token);

        return (name.Length is 0) ? [$"Error: \"{token}\" has no name. It must have the name of a {kind}, such as \"{_prefix}models\"."]
            : (validator(name)) ? []
            : [$"Error: {errorFactory(name)}"];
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
    public string? GetValue(IReadOnlyList<string> tokens)
        => (tokens.FirstOrDefault(Contains) is { } token) ? GetName(token) : defaultValue;

    /// <summary>
    /// Gets the name defined by a token of this group.
    /// </summary>
    /// <param name="token">The token.</param>
    /// <returns>The name, which may not be valid.</returns>
    private string GetName(string token)
        => token[_prefix.Length..];
}
