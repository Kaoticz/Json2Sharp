using System.Globalization;
using System.Numerics;
using System.Text.Json;

namespace Json2SharpTests;

/// <summary>
/// Compares JSON data with the data written by generated types.
/// </summary>
internal static class JsonComparison
{
    /// <summary>
    /// Compares JSON data by its meaning. The order of the keys and the format of the values are ignored.
    /// </summary>
    /// <param name="expected">The original data.</param>
    /// <param name="actual">The data written by the generated types.</param>
    /// <param name="keys">The keys that can be written as <see langword="null"/> by objects that don't have them.</param>
    /// <param name="path">The location of the data.</param>
    /// <param name="areDatesInstants">Whether text that represents the same instant is equal, even if it is written differently.</param>
    /// <returns>The differences.</returns>
    public static IEnumerable<string> GetDifferences(JsonElement expected, JsonElement actual, IReadOnlySet<string> keys, string path, bool areDatesInstants = true)
    {
        if (expected.ValueKind is JsonValueKind.Object && actual.ValueKind is JsonValueKind.Object)
        {
            foreach (var property in expected.EnumerateObject())
            {
                if (!actual.TryGetProperty(property.Name, out var value))
                    yield return $"{path}: the key \"{property.Name}\" is missing.";
                else
                {
                    foreach (var difference in GetDifferences(property.Value, value, keys, $"{path}.{property.Name}", areDatesInstants))
                        yield return difference;
                }
            }

            foreach (var property in actual.EnumerateObject().Where(x => !expected.TryGetProperty(x.Name, out _)))
            {
                if (property.Value.ValueKind is not JsonValueKind.Null || !keys.Contains(property.Name))
                    yield return $"{path}: the key \"{property.Name}\" was added.";
            }
        }
        else if (expected.ValueKind is JsonValueKind.Array && actual.ValueKind is JsonValueKind.Array && expected.GetArrayLength() == actual.GetArrayLength())
        {
            foreach (var difference in expected.EnumerateArray().Zip(actual.EnumerateArray()).SelectMany((x, y) => GetDifferences(x.First, x.Second, keys, $"{path}[{y}]", areDatesInstants)))
                yield return difference;
        }
        else if (!IsSameValue(expected, actual, areDatesInstants))
            yield return $"{path}: expected {expected.GetRawText()}, but got {actual.GetRawText()}.";
    }

    /// <summary>
    /// Checks if two plain values are the same. Numbers are compared by value.
    /// </summary>
    private static bool IsSameValue(JsonElement expected, JsonElement actual, bool areDatesInstants)
    {
        if (expected.ValueKind != actual.ValueKind)
            return false;

        return expected.ValueKind switch
        {
            JsonValueKind.Number when TryGetInteger(expected, out var x) && TryGetInteger(actual, out var y) => x == y,
            JsonValueKind.Number when expected.TryGetDecimal(out var x) && actual.TryGetDecimal(out var y) => x == y,
            JsonValueKind.Number => expected.GetDouble().Equals(actual.GetDouble()),
            JsonValueKind.String when areDatesInstants && expected.TryGetDateTimeOffset(out var x) && actual.TryGetDateTimeOffset(out var y) => x == y,
            JsonValueKind.String => expected.GetString() == actual.GetString(),
            JsonValueKind.True or JsonValueKind.False or JsonValueKind.Null => true,
            _ => false
        };

        static bool TryGetInteger(JsonElement element, out BigInteger value)
            => BigInteger.TryParse(element.GetRawText(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
    }
}
