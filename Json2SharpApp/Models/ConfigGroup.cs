namespace Json2SharpApp.Models;

/// <summary>
/// Represents a group of mutually exclusive configuration tokens.
/// </summary>
/// <param name="name">The name of the group.</param>
internal abstract class ConfigGroup(string name)
{
    /// <summary>
    /// The name of the group.
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// Lists the tokens of this group in a readable way.
    /// </summary>
    public abstract string Description { get; }

    /// <summary>
    /// The tokens of this group. If a token has contents, only its prefix is included.
    /// </summary>
    public abstract IReadOnlyList<string> Tokens { get; }

    /// <summary>
    /// Whether tokens of this group that only differ in their casing have different meanings.
    /// </summary>
    public virtual bool IsCaseSensitive
        => false;

    /// <summary>
    /// Checks if the specified token belongs to this group, even if its contents are malformed.
    /// </summary>
    /// <param name="token">The token to check.</param>
    /// <returns><see langword="true"/> if the token belongs to this group, <see langword="false"/> otherwise.</returns>
    public abstract bool Contains(string token);

    /// <summary>
    /// Gets the problems in the contents of a token that belongs to this group.
    /// </summary>
    /// <param name="token">The token to check.</param>
    /// <returns>The error messages or an empty collection if the token is valid.</returns>
    public abstract IReadOnlyList<string> GetTokenErrors(string token);

    /// <summary>
    /// Gets the valid tokens of this group if they do not agree on a single value.
    /// </summary>
    /// <param name="tokens">All tokens provided by the user.</param>
    /// <returns>The conflicting tokens or an empty collection if there is no conflict.</returns>
    public abstract IReadOnlyList<string> GetConflicts(IReadOnlyList<string> tokens);

    /// <summary>
    /// Gets the tokens that belong to this group.
    /// </summary>
    /// <param name="tokens">All tokens provided by the user.</param>
    /// <returns>The tokens of this group.</returns>
    public IReadOnlyList<string> Find(IReadOnlyList<string> tokens)
        => [.. tokens.Where(Contains)];
}

/// <summary>
/// Represents a group of mutually exclusive configuration tokens that define a value.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <param name="name">The name of the group.</param>
/// <param name="defaultValue">The value to use when the user does not provide any token of this group.</param>
internal abstract class ConfigGroup<T>(string name, T defaultValue) : ConfigGroup(name) where T : struct
{
    /// <summary>
    /// The value to use when the user does not provide any token of this group.
    /// </summary>
    public T DefaultValue { get; } = defaultValue;

    /// <inheritdoc />
    public override IReadOnlyList<string> GetTokenErrors(string token)
    {
        var errors = new List<string>();
        Parse(token, errors);

        return errors;
    }

    /// <inheritdoc />
    public override IReadOnlyList<string> GetConflicts(IReadOnlyList<string> tokens)
    {
        var validTokens = Find(tokens)
            .Where(x => GetTokenErrors(x).Count is 0)
            .ToArray();

        return (validTokens.Select(x => Parse(x, [])).Distinct().Count() > 1)
            ? validTokens
            : [];
    }

    /// <summary>
    /// Gets the value defined by the tokens of this group.
    /// </summary>
    /// <param name="tokens">All tokens provided by the user. They must be valid.</param>
    /// <returns>The value or the default if there is no token of this group.</returns>
    public T GetValue(IReadOnlyList<string> tokens)
    {
        return (tokens.FirstOrDefault(Contains) is { } token)
            ? Parse(token, [])
            : DefaultValue;
    }

    /// <summary>
    /// Gets the value defined by the tokens of this group, if they do not conflict.
    /// </summary>
    /// <param name="tokens">All tokens provided by the user.</param>
    /// <param name="value">The value or the default if there is no token of this group.</param>
    /// <returns><see langword="true"/> if the value could be determined, <see langword="false"/> if there is a conflict.</returns>
    public bool TryGetValue(IReadOnlyList<string> tokens, out T value)
    {
        value = GetValue(tokens);
        return GetConflicts(tokens).Count is 0;
    }

    /// <summary>
    /// Converts a token of this group to its value.
    /// </summary>
    /// <param name="token">The token to convert.</param>
    /// <param name="errors">The collection that receives the problems found in the token.</param>
    /// <returns>The value of the token. It is only meaningful if no errors were added.</returns>
    protected abstract T Parse(string token, ICollection<string> errors);
}
