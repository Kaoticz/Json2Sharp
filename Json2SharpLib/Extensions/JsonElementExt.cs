using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpLib.Extensions;

/// <summary>
/// Defines extension methods for <see cref="JsonElement"/>.
/// </summary>
internal static partial class JsonElementExt
{
    /// <summary>
    /// Gets the C# BCL type that represents the value stored in this <paramref name="jsonElement"/>.
    /// </summary>
    /// <param name="jsonElement">This JSON element.</param>
    /// <returns>The BCL type that represents this <paramref name="jsonElement"/>.</returns>
    public static Type ToBclType(this JsonElement jsonElement)
    {
        return jsonElement.ValueKind switch
        {
            JsonValueKind.Object => typeof(object),
            JsonValueKind.True or JsonValueKind.False => typeof(bool),
            JsonValueKind.Array => GetArrayType(jsonElement),
            JsonValueKind.String => GetTextType(jsonElement),
            JsonValueKind.Number => GetNumberType(jsonElement),
            _ => typeof(object)
        };
    }

    /// <summary>
    /// Checks if the number stored in this <paramref name="jsonElement"/> is the same after being read as a <see langword="double"/> and written again.
    /// </summary>
    /// <param name="jsonElement">This JSON element.</param>
    /// <returns><see langword="true"/> if the value is preserved, <see langword="false"/> otherwise.</returns>
    /// <exception cref="InvalidOperationException">Occurs when <paramref name="jsonElement"/> is not a number.</exception>
    public static bool IsPreservedByDouble(this JsonElement jsonElement)
    {
        return jsonElement.TryGetDouble(out var value)
            && double.IsFinite(value)
            && IsSameNumber(jsonElement.GetRawText(), value.ToString("R", CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Checks if the number stored in this <paramref name="jsonElement"/> is the same after being read as a <see langword="decimal"/> and written again.
    /// </summary>
    /// <param name="jsonElement">This JSON element.</param>
    /// <returns><see langword="true"/> if the value is preserved, <see langword="false"/> otherwise.</returns>
    /// <exception cref="InvalidOperationException">Occurs when <paramref name="jsonElement"/> is not a number.</exception>
    public static bool IsPreservedByDecimal(this JsonElement jsonElement)
        => jsonElement.TryGetDecimal(out var value) && IsSameNumber(jsonElement.GetRawText(), value.ToString(CultureInfo.InvariantCulture));

    /// <summary>
    /// Checks if the number stored in this <paramref name="jsonElement"/> has neither a fraction nor an exponent.
    /// </summary>
    /// <param name="jsonElement">This JSON element.</param>
    /// <returns><see langword="true"/> if the number is an integer, <see langword="false"/> otherwise.</returns>
    /// <exception cref="InvalidOperationException">Occurs when <paramref name="jsonElement"/> is not a number.</exception>
    public static bool IsInteger(this JsonElement jsonElement)
        => jsonElement.GetRawText().AsSpan().IndexOfAny('.', 'e', 'E') is -1;

    /// <summary>
    /// Gets the C# BCL array type that represents the specified <paramref name="jsonElement"/>.
    /// </summary>
    /// <param name="jsonElement">The JSON element to be processed.</param>
    /// <returns>The BCL type that represents the <paramref name="jsonElement"/>.</returns>
    /// <exception cref="InvalidOperationException">Occurs when <paramref name="jsonElement"/> is not an array.</exception>
    private static Type GetArrayType(JsonElement jsonElement)
    {
        using var jsonEnumerator = jsonElement.EnumerateArray();
        var types = jsonEnumerator
            .Select(ToBclType)
            .Distinct()
            .ToArray();

        return (types.Length is not 1)
            ? typeof(object[])
            : types[0].MakeArrayType();
    }

    /// <summary>
    /// Gets the C# BCL text type that represents the specified <paramref name="jsonElement"/>.
    /// </summary>
    /// <param name="jsonElement">The JSON element to be processed.</param>
    /// <returns>The BCL type that represents the <paramref name="jsonElement"/>.</returns>
    private static Type GetTextType(JsonElement jsonElement)
    {
        if (jsonElement.TryGetGuid(out _))
            return typeof(Guid);
        else if (jsonElement.TryGetDateTimeOffset(out _))
            return typeof(DateTimeOffset);
        else if (jsonElement.TryGetDateTime(out _))
            return typeof(DateTime);
        else if (IsDuration(jsonElement.GetString()!))
            return typeof(TimeSpan);
        else
            return typeof(string);
    }

    /// <summary>
    /// Gets the C# BCL number type that represents the specified <paramref name="jsonElement"/>.
    /// </summary>
    /// <param name="jsonElement">The JSON element to be processed.</param>
    /// <returns>The BCL type that represents the <paramref name="jsonElement"/>.</returns>
    /// <exception cref="InvalidOperationException">Occurs when <paramref name="jsonElement"/> is not a number.</exception>
    private static Type GetNumberType(JsonElement jsonElement)
    {
        if (jsonElement.TryGetInt32(out _))
            return typeof(int);
        else if (jsonElement.TryGetUInt32(out _))
            return typeof(uint);
        else if (jsonElement.TryGetInt64(out _))
            return typeof(long);
        else if (jsonElement.TryGetUInt64(out _))
            return typeof(ulong);
        else if (jsonElement.IsInteger())
            return typeof(BigInteger);
        else
            return (!jsonElement.IsPreservedByDouble() && jsonElement.IsPreservedByDecimal()) ? typeof(decimal) : typeof(double);
    }

    /// <summary>
    /// Checks if the specified <paramref name="text"/> represents a duration.
    /// </summary>
    /// <param name="text">The text to be checked.</param>
    /// <returns><see langword="true"/> if the text is a duration, <see langword="false"/> otherwise.</returns>
    /// <remarks>
    /// <see cref="TimeSpan"/> accepts text that usually has another meaning, such as "12345", "10:30" and "16:9", and reads "24:00:00" as 24 days.
    /// </remarks>
    private static bool IsDuration(string text)
        => DurationRegex().IsMatch(text) && TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out _);

    /// <summary>
    /// Checks if two numbers have the same value, regardless of how they are written.
    /// </summary>
    /// <param name="left">The first number, as valid JSON.</param>
    /// <param name="right">The second number, as valid JSON.</param>
    /// <returns><see langword="true"/> if the numbers are equal, <see langword="false"/> otherwise.</returns>
    private static bool IsSameNumber(string left, string right)
        => Normalize(left) == Normalize(right);

    /// <summary>
    /// Splits a number into its significant digits and the power of ten they are multiplied by.
    /// </summary>
    /// <param name="number">The number, as valid JSON.</param>
    /// <returns>The parts of the number, which are equal for all representations of the same value.</returns>
    private static (bool IsNegative, string Digits, BigInteger Exponent) Normalize(string number)
    {
        var exponentIndex = number.AsSpan().IndexOfAny('e', 'E');
        var exponent = (exponentIndex is -1)
            ? BigInteger.Zero
            : BigInteger.Parse(number.AsSpan(exponentIndex + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);

        var isNegative = number[0] is '-';
        var mantissa = number[((isNegative) ? 1 : 0)..((exponentIndex is -1) ? number.Length : exponentIndex)];
        var pointIndex = mantissa.IndexOf('.');
        var fractionLength = (pointIndex is -1) ? 0 : mantissa.Length - pointIndex - 1;
        var digits = mantissa.Replace(".", string.Empty).TrimStart('0');
        var significantDigits = digits.TrimEnd('0');

        return (significantDigits.Length is 0)
            ? (false, string.Empty, BigInteger.Zero)
            : (isNegative, significantDigits, exponent - fractionLength + digits.Length - significantDigits.Length);
    }

    /// <summary>
    /// Matches the constant format of <see cref="TimeSpan"/>: hours, minutes and seconds, with an optional sign, days and fraction. <br />
    /// The amount of days has to be checked separately.
    /// </summary>
    [GeneratedRegex(@"\A-?(?:[0-9]{1,8}\.)?(?:[01][0-9]|2[0-3]):[0-5][0-9]:[0-5][0-9](?:\.[0-9]{1,7})?\z", RegexOptions.CultureInvariant)]
    private static partial Regex DurationRegex();
}