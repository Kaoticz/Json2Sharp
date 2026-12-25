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
    private readonly List<ObjectKey> _keys = [];
    private readonly Dictionary<string, ObjectKey> _keysByName = new(StringComparer.Ordinal);

    private Kinds _kinds;
    private string? _textType;
    private JsonShape? _elements;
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
    {
        if (_keys.Count is 0)
            return null;

        var members = _keys
            .Select(x => new InferredMember(x.JsonName, x.Shape.ToType(x.JsonName, false, x.ObjectAmount < _objectAmount), x.ObjectAmount < _objectAmount))
            .ToArray();

        return new(name, members, _rules);
    }

    /// <summary>
    /// Gets the type that fits all values added to this shape.
    /// </summary>
    /// <param name="jsonName">The JSON key the values belong to.</param>
    /// <param name="isArrayElement">Whether the values are elements of an array.</param>
    /// <param name="canBeMissing">Whether the value can be missing.</param>
    /// <returns>The type.</returns>
    private InferredType ToType(string jsonName, bool isArrayElement, bool canBeMissing)
    {
        var isNullable = canBeMissing || _kinds.HasFlag(Kinds.Null);

        return (_kinds & ~Kinds.Null) switch
        {
            Kinds.Bool => new(_rules.BoolType, null, null, isNullable),
            Kinds.Number => new(_rules.GetNumberType(_numbers), null, null, isNullable),
            Kinds.Text => new(_textType, null, null, isNullable),
            Kinds.Array => new(null, null, _elements!.ToType(jsonName, true, false), isNullable),
            Kinds.Object when _keys.Count is not 0 => new(null, ToObject(_rules.GetRequestedTypeName(jsonName, isArrayElement)), null, isNullable),
            _ => new(_rules.UnknownType, null, null, isNullable)    // No type, empty objects, or values of different kinds
        };
    }

    /// <summary>
    /// Adds the keys of a JSON object to this shape.
    /// </summary>
    /// <param name="jsonElement">The JSON object.</param>
    private void AddObject(JsonElement jsonElement)
    {
        _objectAmount++;

        foreach (var property in jsonElement.EnumerateObject())
        {
            if (!_keysByName.TryGetValue(property.Name, out var key))
            {
                key = new(property.Name, new(_rules));
                _keys.Add(key);
                _keysByName.Add(property.Name, key);
            }

            // The same key may be repeated in a single object.
            if (key.LastObject != _objectAmount)
            {
                key.LastObject = _objectAmount;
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
