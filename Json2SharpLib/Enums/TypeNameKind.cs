namespace Json2SharpLib.Enums;

/// <summary>
/// Represents where the JSON objects of a generated type were found.
/// </summary>
public enum TypeNameKind : byte
{
    /// <summary>
    /// The object is the value of a property.
    /// </summary>
    Object,

    /// <summary>
    /// The object is an element of an array.
    /// </summary>
    ArrayElement,

    /// <summary>
    /// The object is a value of a dictionary.
    /// </summary>
    DictionaryValue
}
