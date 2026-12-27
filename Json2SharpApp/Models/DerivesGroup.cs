using Json2SharpLib.Enums;
using System.Collections.Frozen;

namespace Json2SharpApp.Models;

/// <summary>
/// Represents the tokens that define the traits Rust structs should derive.
/// </summary>
/// <param name="traits">The names of the traits and their values.</param>
/// <param name="defaultValue">The traits to derive when the user does not provide any token of this group.</param>
internal sealed class DerivesGroup(FrozenDictionary<string, RustDerives> traits, RustDerives defaultValue) : ConfigGroup<RustDerives>("Derives", defaultValue)
{
    private const string _prefix = "derive:";

    /// <inheritdoc />
    public override string Description { get; } = $"{_prefix} followed by comma-separated traits: {JoinNames(traits, ", ")} "
        + $"(default: {_prefix}{JoinNames(traits.Where(x => defaultValue.HasFlag(x.Value)), ",")})";

    /// <inheritdoc />
    public override IReadOnlyList<string> Tokens { get; } = [_prefix];

    /// <inheritdoc />
    public override bool Contains(string token)
        => token.StartsWith(_prefix, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    protected override RustDerives Parse(string token, ICollection<string> errors)
    {
        var result = RustDerives.None;
        var traitNames = token[_prefix.Length..]
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase);

        foreach (var traitName in traitNames)
        {
            if (traits.TryGetValue(traitName, out var derive))
                result |= derive;
            else
                errors.Add($"Error: unknown Rust trait \"{traitName}\". Valid traits are: {JoinNames(traits, ", ")}.");
        }

        return result;
    }

    /// <summary>
    /// Joins the names of the specified traits in a stable order.
    /// </summary>
    /// <param name="traits">The names of the traits and their values.</param>
    /// <param name="separator">The text to put between the names.</param>
    /// <returns>The joined names.</returns>
    private static string JoinNames(IEnumerable<KeyValuePair<string, RustDerives>> traits, string separator)
        => string.Join(separator, traits.OrderBy(x => x.Value).Select(x => x.Key));
}
