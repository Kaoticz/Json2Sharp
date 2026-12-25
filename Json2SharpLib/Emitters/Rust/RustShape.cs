using Json2SharpLib.Extensions;
using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Json2SharpLib.Emitters.Rust;

/// <summary>
/// Accumulates JSON values that share the same position in the JSON data and determines the Rust type that fits all of them.
/// </summary>
internal sealed partial class RustShape
{
    /// <summary>
    /// The largest integer magnitude up to which <c>f32</c> represents every integer exactly.
    /// </summary>
    private const int _maxExactFloat32Integer = 16_777_216;

    /// <summary>
    /// The integer types, in order of preference.
    /// </summary>
    private static readonly (string Name, BigInteger Min, BigInteger Max)[] _integerTypes =
    [
        ("i32", int.MinValue, int.MaxValue),
        ("u32", uint.MinValue, uint.MaxValue),
        ("i64", long.MinValue, long.MaxValue),
        ("u64", ulong.MinValue, ulong.MaxValue),
        ("u128", UInt128.MinValue, UInt128.MaxValue),
        ("i128", Int128.MinValue, Int128.MaxValue)
    ];

    private Kinds _kinds;

    // Numbers
    private BigInteger? _minInteger;
    private BigInteger? _maxInteger;
    private bool _hasNegativeZero;
    private bool _hasFloat32;
    private bool _hasFloat64;

    // Strings
    private string? _textType;

    // Arrays
    private RustShape? _elements;

    // Objects
    private readonly List<ObjectField> _fields = [];
    private readonly Dictionary<string, ObjectField> _fieldsByName = new(StringComparer.Ordinal);
    private int _objectAmount;

    /// <summary>
    /// Adds a JSON value to this shape.
    /// </summary>
    /// <param name="jsonElement">The JSON value.</param>
    public void Add(JsonElement jsonElement)
    {
        switch (jsonElement.ValueKind)
        {
            case JsonValueKind.True or JsonValueKind.False:
                _kinds |= Kinds.Bool;
                break;
            case JsonValueKind.Number:
                _kinds |= Kinds.Number;
                AddNumber(jsonElement);
                break;
            case JsonValueKind.String:
                _kinds |= Kinds.Text;
                var textType = GetTextType(jsonElement);
                _textType = (_textType is null || _textType == textType) ? textType : RustType.Text;
                break;
            case JsonValueKind.Array:
                _kinds |= Kinds.Array;
                _elements ??= new();

                foreach (var element in jsonElement.EnumerateArray())
                    _elements.Add(element);

                break;
            case JsonValueKind.Object:
                _kinds |= Kinds.Object;
                AddObject(jsonElement);
                break;
            default:
                _kinds |= Kinds.Null;
                break;
        }
    }

    /// <summary>
    /// Gets the struct that fits all JSON objects added to this shape.
    /// </summary>
    /// <param name="name">The requested name of the struct.</param>
    /// <param name="typeNameHandler">Converts a JSON key into the requested name of a nested struct.</param>
    /// <returns>The struct or <see langword="null"/> if none of the objects has a key.</returns>
    public RustStruct? ToStruct(string name, Func<string, string> typeNameHandler)
    {
        if (_fields.Count is 0)
            return null;

        var fields = _fields
            .Select(x => new RustField(x.JsonName, x.Shape.ToType(x.JsonName, typeNameHandler, x.ObjectAmount < _objectAmount)))
            .ToArray();

        return new(name, fields);
    }

    /// <summary>
    /// Gets the type that fits all values added to this shape.
    /// </summary>
    /// <param name="jsonName">The JSON key the values belong to.</param>
    /// <param name="typeNameHandler">Converts a JSON key into the requested name of a nested struct.</param>
    /// <param name="isOptional">Whether the value can be missing.</param>
    /// <returns>The Rust type.</returns>
    private RustType ToType(string jsonName, Func<string, string> typeNameHandler, bool isOptional)
    {
        var type = (_kinds & ~Kinds.Null) switch
        {
            Kinds.Bool => new(RustType.Bool, null),
            Kinds.Number => new(GetNumberType(), null),
            Kinds.Text => new(_textType, null),
            Kinds.Array => _elements!.ToType(jsonName, typeNameHandler, false).WrapIn("Vec"),
            Kinds.Object when _fields.Count is not 0 => new(null, ToStruct(typeNameHandler(jsonName), typeNameHandler)),
            _ => new RustType(RustType.Value, null)     // Unknown type, empty objects, or values of different kinds
        };

        return (isOptional || _kinds.HasFlag(Kinds.Null))
            ? type.WrapIn("Option")
            : type;
    }

    /// <summary>
    /// Adds the fields of a JSON object to this shape.
    /// </summary>
    /// <param name="jsonElement">The JSON object.</param>
    private void AddObject(JsonElement jsonElement)
    {
        _objectAmount++;

        foreach (var property in jsonElement.EnumerateObject())
        {
            if (!_fieldsByName.TryGetValue(property.Name, out var field))
            {
                field = new(property.Name);
                _fields.Add(field);
                _fieldsByName.Add(property.Name, field);
            }

            // The same key may be repeated in a single object.
            if (field.LastObject != _objectAmount)
            {
                field.LastObject = _objectAmount;
                field.ObjectAmount++;
            }

            field.Shape.Add(property.Value);
        }
    }

    /// <summary>
    /// Adds a JSON number to this shape.
    /// </summary>
    /// <param name="jsonElement">The JSON number.</param>
    private void AddNumber(JsonElement jsonElement)
    {
        var rawNumber = jsonElement.GetRawText();

        if (rawNumber.AsSpan().IndexOfAny('.', 'e', 'E') is -1)
        {
            var integer = BigInteger.Parse(rawNumber, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);

            _hasNegativeZero |= integer.IsZero && rawNumber[0] is '-';
            _minInteger = BigInteger.Min(_minInteger ?? integer, integer);
            _maxInteger = BigInteger.Max(_maxInteger ?? integer, integer);
        }
        else if (jsonElement.IsSinglePrecision())
            _hasFloat32 = true;
        else
            _hasFloat64 = true;
    }

    /// <summary>
    /// Gets the type that fits all numbers added to this shape.
    /// </summary>
    /// <returns>The name of the type.</returns>
    private string GetNumberType()
    {
        if (_hasFloat64)
            return RustType.Float64;

        if (_hasFloat32)
        {
            return (_minInteger is null || (_minInteger >= -_maxExactFloat32Integer && _maxInteger <= _maxExactFloat32Integer))
                ? RustType.Float32
                : RustType.Float64;
        }

        // serde_json reads "-0" as a floating point number and refuses to convert it to an integer.
        return (_hasNegativeZero)
            ? RustType.Float64
            : _integerTypes.FirstOrDefault(x => _minInteger >= x.Min && _maxInteger <= x.Max).Name ?? RustType.Float64;
    }

    /// <summary>
    /// Gets the type that fits the specified JSON string.
    /// </summary>
    /// <param name="jsonElement">The JSON string.</param>
    /// <returns>The name of the type.</returns>
    private static string GetTextType(JsonElement jsonElement)
    {
        if (jsonElement.TryGetGuid(out _))
            return RustType.Uuid;

        var match = DateRegex().Match(jsonElement.GetString()!);

        if (!match.Success || !DateOnly.TryParseExact(match.Groups["date"].ValueSpan, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            return RustType.Text;

        return (match.Groups["offset"].Success) ? RustType.DateTime
            : (match.Groups["time"].Success) ? RustType.NaiveDateTime
            : RustType.NaiveDate;
    }

    /// <summary>
    /// Matches the date formats supported by chrono's implementation of serde.
    /// </summary>
    [GeneratedRegex(
        @"\A(?<date>[0-9]{4}-[0-9]{2}-[0-9]{2})(?<time>T(?:[01][0-9]|2[0-3]):[0-5][0-9]:[0-5][0-9](?:\.[0-9]{1,9})?(?<offset>Z|[+-](?:[01][0-9]|2[0-3]):[0-5][0-9])?)?\z",
        RegexOptions.CultureInvariant
    )]
    private static partial Regex DateRegex();

    /// <summary>
    /// The kinds of JSON values a shape can contain.
    /// </summary>
    [Flags]
    private enum Kinds : byte
    {
        None = 0,
        Null = 1 << 0,
        Bool = 1 << 1,
        Number = 1 << 2,
        Text = 1 << 3,
        Array = 1 << 4,
        Object = 1 << 5
    }

    /// <summary>
    /// Represents a key present in at least one of the JSON objects of a shape.
    /// </summary>
    /// <param name="jsonName">The JSON key.</param>
    private sealed class ObjectField(string jsonName)
    {
        /// <summary>
        /// The JSON key.
        /// </summary>
        public string JsonName { get; } = jsonName;

        /// <summary>
        /// The shape of the values associated with the key.
        /// </summary>
        public RustShape Shape { get; } = new();

        /// <summary>
        /// The amount of objects that contain the key.
        /// </summary>
        public int ObjectAmount { get; set; }

        /// <summary>
        /// The number of the last object that contained the key.
        /// </summary>
        public int LastObject { get; set; }
    }
}
