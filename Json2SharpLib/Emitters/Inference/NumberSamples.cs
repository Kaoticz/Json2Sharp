using Json2SharpLib.Extensions;
using System.Globalization;
using System.Numerics;
using System.Text.Json;

namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Accumulates JSON numbers and describes what a type needs to fit all of them.
/// </summary>
internal sealed class NumberSamples
{
    private BigInteger? _minInteger;
    private BigInteger? _maxInteger;
    private bool _exceedsDouble;
    private bool _exceedsDecimal;

    /// <summary>
    /// Whether any of the numbers has a fraction or an exponent.
    /// </summary>
    public bool HasFraction { get; private set; }

    /// <summary>
    /// Whether any of the numbers is a zero with a minus sign and no fraction.
    /// </summary>
    public bool HasNegativeZero { get; private set; }

    /// <summary>
    /// Whether there are fractions and only a <see langword="decimal"/> preserves the value of all numbers, including the integers.
    /// </summary>
    public bool RequiresDecimal
        => HasFraction && _exceedsDouble && !_exceedsDecimal;

    /// <summary>
    /// Adds a JSON number.
    /// </summary>
    /// <param name="jsonElement">The JSON number.</param>
    public void Add(JsonElement jsonElement)
    {
        _exceedsDouble |= !jsonElement.IsPreservedByDouble();
        _exceedsDecimal |= !jsonElement.IsPreservedByDecimal();

        if (jsonElement.IsInteger())
        {
            var rawNumber = jsonElement.GetRawText();
            var integer = BigInteger.Parse(rawNumber, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);

            HasNegativeZero |= integer.IsZero && rawNumber[0] is '-';
            _minInteger = BigInteger.Min(_minInteger ?? integer, integer);
            _maxInteger = BigInteger.Max(_maxInteger ?? integer, integer);

            return;
        }

        HasFraction = true;
    }

    /// <summary>
    /// Checks if all integers are within the specified range.
    /// </summary>
    /// <param name="min">The lowest value in the range.</param>
    /// <param name="max">The highest value in the range.</param>
    /// <returns><see langword="true"/> if the integers are within the range or there are none, <see langword="false"/> otherwise.</returns>
    public bool FitsRange(BigInteger min, BigInteger max)
        => _minInteger is null || (_minInteger >= min && _maxInteger <= max);
}
