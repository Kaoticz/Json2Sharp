using Json2SharpLib.Enums;
using System.Numerics;
using System.Text.Json;

namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Accumulates JSON values that share the same position in the JSON data and determines the type that fits all of them.
/// </summary>
/// <param name="rules">The rules of the target language.</param>
internal sealed class JsonShape(LanguageRules rules)
{
    private readonly LanguageRules _rules = rules;
    private readonly NumberSamples _numbers = new();
    private readonly List<JsonElement> _objects = [];
    private readonly List<ObjectKey> _keys = [];
    private readonly Dictionary<string, ObjectKey> _keysByName = new(StringComparer.Ordinal);

    private Kinds _kinds;
    private string? _textType;
    private JsonShape? _elements;

    /// <summary>
    /// Whether all values are of the same kind, except for the ones that are null. It is not enough for all of them to be null.
    /// </summary>
    private bool HasSingleKind
        => BitOperations.IsPow2((int)(_kinds & ~Kinds.Null));

    /// <summary>
    /// Whether any of the values is null.
    /// </summary>
    private bool HasNull
        => _kinds.HasFlag(Kinds.Null);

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
                _numbers.Add(jsonElement);
                break;
            case JsonValueKind.String:
                _kinds |= Kinds.Text;
                var textType = _rules.GetTextType(jsonElement);
                _textType = (_textType is null || _textType == textType) ? textType : _rules.TextType;
                break;
            case JsonValueKind.Array:
                _kinds |= Kinds.Array;
                _elements ??= new(_rules);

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
    /// Gets the type definition that fits all JSON objects added to this shape.
    /// </summary>
    /// <param name="name">The requested name of the type.</param>
    /// <returns>The type definition or <see langword="null"/> if none of the objects has a key.</returns>
    public InferredObject? ToObject(string name)
        => ToObject(name, []);

    /// <summary>
    /// Gets the type definition that fits all JSON objects added to this shape.
    /// </summary>
    /// <param name="name">The requested name of the type.</param>
    /// <param name="parents">The JSON keys that lead to the type, from the root to the one the type belongs to.</param>
    /// <returns>The type definition or <see langword="null"/> if none of the objects has a key.</returns>
    private InferredObject? ToObject(string name, IReadOnlyList<string> parents)
    {
        if (_keys.Count is 0)
            return null;

        var members = _keys
            .Select(x => (Key: x, CanBeMissing: x.ObjectAmount < _objects.Count))
            .Select(x => new InferredMember(
                x.Key.JsonName,
                x.Key.Shape.ToType(x.Key.JsonName, TypeNameKind.Object, parents, x.CanBeMissing && !_rules.SeparatesMissingAndNull),
                x.CanBeMissing,
                x.Key.Shape.HasNull
            ))
            .ToArray();

        return new(name, members, _rules);
    }

    /// <summary>
    /// Gets the type that fits all values added to this shape.
    /// </summary>
    /// <param name="jsonName">The JSON key the values belong to.</param>
    /// <param name="kind">Where the values were found.</param>
    /// <param name="parents">The JSON keys of the parents, from the root to the direct parent.</param>
    /// <param name="isAlwaysNullable">Whether the type should be nullable even if none of the values is null.</param>
    /// <returns>The type.</returns>
    private InferredType ToType(string jsonName, TypeNameKind kind, IReadOnlyList<string> parents, bool isAlwaysNullable)
    {
        var isNullable = isAlwaysNullable || HasNull;

        return (_kinds & ~Kinds.Null) switch
        {
            Kinds.Bool => new(_rules.BoolType, null, null, isNullable),
            Kinds.Number => new(_rules.GetNumberType(_numbers), null, null, isNullable),
            Kinds.Text => new(_textType, null, null, isNullable),
            Kinds.Array => new(null, null, _elements!.ToType(jsonName, TypeNameKind.ArrayElement, parents, false), isNullable),
            Kinds.Object when GetDictionaryValues(jsonName, kind) is { } values
                => new(null, null, values.ToType(jsonName, TypeNameKind.DictionaryValue, parents, false), isNullable, true),
            Kinds.Object when _keys.Count is not 0 => new(null, ToObject(_rules.GetRequestedTypeName(jsonName, kind, parents), [.. parents, jsonName]), null, isNullable),
            _ => new(_rules.UnknownType, null, null, isNullable)    // No type, empty objects, or values of different kinds
        };
    }

    /// <summary>
    /// Gets the shape of the values of all JSON objects added to this shape, if the objects are dictionaries.
    /// </summary>
    /// <param name="jsonName">The JSON key the objects belong to.</param>
    /// <param name="kind">Where the objects were found.</param>
    /// <returns>The shape of the values or <see langword="null"/> if the objects are not dictionaries.</returns>
    private JsonShape? GetDictionaryValues(string jsonName, TypeNameKind kind)
    {
        // The elements of arrays and the values of dictionaries have the key of their container, but it doesn't refer to them.
        var isRequested = kind is TypeNameKind.Object && _rules.IsDictionaryName(jsonName);

        if (!isRequested && (!_rules.DetectDictionaries || _keys.Count is 0 || !_keys.All(x => DictionaryKeys.LooksLikeData(x.JsonName))))
            return null;

        var values = new JsonShape(_rules);

        foreach (var property in _objects.SelectMany(x => x.EnumerateObject()))
            values.Add(property.Value);

        return (isRequested || values.HasSingleKind)
            ? values
            : null;
    }

    /// <summary>
    /// Adds the keys of a JSON object to this shape.
    /// </summary>
    /// <param name="jsonElement">The JSON object.</param>
    private void AddObject(JsonElement jsonElement)
    {
        _objects.Add(jsonElement);

        foreach (var property in jsonElement.EnumerateObject())
        {
            if (!_keysByName.TryGetValue(property.Name, out var key))
            {
                key = new(property.Name, new(_rules));
                _keys.Add(key);
                _keysByName.Add(property.Name, key);
            }

            // The same key may be repeated in a single object.
            if (key.LastObject != _objects.Count)
            {
                key.LastObject = _objects.Count;
                key.ObjectAmount++;
            }

            key.Shape.Add(property.Value);
        }
    }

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
    /// <param name="shape">The shape of the values associated with the key.</param>
    private sealed class ObjectKey(string jsonName, JsonShape shape)
    {
        /// <summary>
        /// The JSON key.
        /// </summary>
        public string JsonName { get; } = jsonName;

        /// <summary>
        /// The shape of the values associated with the key.
        /// </summary>
        public JsonShape Shape { get; } = shape;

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
