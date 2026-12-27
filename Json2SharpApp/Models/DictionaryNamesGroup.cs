namespace Json2SharpApp.Models;

/// <summary>
/// Represents the tokens that define which properties are always dictionaries. All tokens are combined, so they never contradict each other.
/// </summary>
internal sealed class DictionaryNamesGroup() : ConfigGroup("Dictionary names")
{
    private const string _prefix = "dict:";

    /// <inheritdoc />
    public override string Description { get; } = $"{_prefix} followed by the comma-separated names of the properties that are always dictionaries, case-sensitive";

    /// <inheritdoc />
    public override IReadOnlyList<string> Tokens { get; } = [_prefix];

    /// <inheritdoc />
    public override bool IsCaseSensitive
        => true;

    /// <inheritdoc />
    public override bool Contains(string token)
        => token.StartsWith(_prefix, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    public override IReadOnlyList<string> GetTokenErrors(string token)
    {
        return (GetNames(token).Length is 0)
            ? [$"Error: \"{token}\" has no names. It must have the name of at least one property, such as \"{_prefix}users\"."]
            : [];
    }

    /// <inheritdoc />
    public override IReadOnlyList<string> GetConflicts(IReadOnlyList<string> tokens)
        => [];

    /// <summary>
    /// Gets the names defined by the tokens of this group.
    /// </summary>
    /// <param name="tokens">All tokens provided by the user.</param>
    /// <returns>The names, without repetitions.</returns>
    public string[] GetValue(IReadOnlyList<string> tokens)
        => [.. Find(tokens).SelectMany(GetNames).Distinct(StringComparer.Ordinal)];

    /// <summary>
    /// Gets the names defined by a token of this group.
    /// </summary>
    /// <param name="token">The token.</param>
    /// <returns>The names.</returns>
    private static string[] GetNames(string token)
        => token[_prefix.Length..].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
