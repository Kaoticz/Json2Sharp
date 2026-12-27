using System.Globalization;

namespace Json2SharpApp.Models;

/// <summary>
/// Represents the tokens that define the amount of indentation characters.
/// </summary>
/// <param name="defaultAmount">The amount to use when the user does not provide any token of this group.</param>
/// <param name="defaultNote">The text that comes after the default amount in the description.</param>
internal sealed class IndentationAmountGroup(int defaultAmount, string defaultNote = "") : ConfigGroup<int>("Indentation amount", defaultAmount)
{
    private const string _prefix = "ind:";
    private const int _maxAmount = 16;

    /// <inheritdoc />
    public override string Description { get; } = $"{_prefix} followed by a number from 0 to {_maxAmount} (default: {_prefix}{defaultAmount}{defaultNote})";

    /// <inheritdoc />
    public override IReadOnlyList<string> Tokens { get; } = [_prefix];

    /// <inheritdoc />
    public override bool Contains(string token)
        => token.StartsWith(_prefix, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    protected override int Parse(string token, ICollection<string> errors)
    {
        // "NumberStyles.None" only accepts digits.
        if (!int.TryParse(token.AsSpan(_prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var amount) || amount > _maxAmount)
            errors.Add($"Error: invalid indentation \"{token}\". The amount must be a whole number from 0 to {_maxAmount}.");

        return amount;
    }
}
