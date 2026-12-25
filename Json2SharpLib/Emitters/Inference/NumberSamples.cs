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
    /// <summary>
    /// The largest integer magnitude up to which a single-precision floating point number represents every integer exactly.
    /// </summary>
    private const int _maxExactSingleInteger = 16_777_216;

    private static readonly BigInteger _minDecimal = new(decimal.MinValue);
    private static readonly BigInteger _maxDecimal = new(decimal.MaxValue);

    private BigInteger? _minInteger;
    private BigInteger? _maxInteger;
    private bool _hasDouble;
    private bool _hasDecimal;
    private bool _hasNonDecimal;

    /// <summary>
    /// Whether any of the numbers has a fraction or an exponent.
    /// </summary>
    public bool HasFraction { get; private set; }

    /// <summary>
    /// Whether any of the numbers is a zero with a minus sign and no fraction.
    /// </summary>
    public bool HasNegativeZero { get; private set; }

    /// <summary>
    /// Whether single precision is enough for all numbers.
    /// </summary>
    public bool FitsSingle
        => !_hasDouble && !_hasDecimal && FitsRange(-_maxExactSingleInteger, _maxExactSingleInteger);

    /// <summary>
    /// Whether any of the numbers needs the precision of a <see langword="decimal"/> and all of them fit its range.
    /// </summary>
    public bool RequiresDecimal
        => _hasDecimal && !_hasNonDecimal && FitsRange(_minDecimal, _maxDecimal);

    /// <summary>
    /// Adds a JSON number.
    /// </summary>
    /// <param name="jsonElement">The JSON number.</param>
    public void Add(JsonElement jsonElement)
    {
        if (jsonElement.IsInteger())
        {
            var rawNumber = jsonElement.GetRawText();
            var integer = BigInteger.Parse(rawNumber, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);

            HasNegativeZero |= integer.IsZero && rawNumber[0] is '-';
            _minInteger = BigInteger.Min(_minInteger ?? integer, integer);
            _maxInteger = BigInteger.Max(_maxInteger ?? integer, integer);

            return;
        }

        var type = jsonElement.ToBclType();

        HasFraction = true;
        _hasDouble |= type == typeof(double);
        _hasDecimal |= type == typeof(decimal);
        _hasNonDecimal |= !jsonElement.TryGetDecimal(out _);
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
