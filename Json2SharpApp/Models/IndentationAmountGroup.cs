using System.Globalization;

namespace Json2SharpApp.Models;

/// <summary>
/// Represents the tokens that define the amount of indentation characters.
/// </summary>
internal sealed class IndentationAmountGroup() : ConfigGroup<int>("Indentation amount", _defaultAmount)
{
    private const string _prefix = "ind:";
    private const int _defaultAmount = 4;

    /// <inheritdoc />
    public override string Description { get; } = $"{_prefix} followed by a number (default: {_prefix}{_defaultAmount})";

    /// <inheritdoc />
    public override bool Contains(string token)
        => token.StartsWith(_prefix, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    protected override int Parse(string token, ICollection<string> errors)
    {
        // "NumberStyles.None" only accepts digits.
        if (!int.TryParse(token.AsSpan(_prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var amount))
            errors.Add($"Error: invalid indentation \"{token}\". The amount must be a whole number from 0 to {int.MaxValue}.");

        return amount;
    }
}
