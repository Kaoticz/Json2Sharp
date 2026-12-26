using Json2SharpLib.Enums;

namespace Json2SharpLib.Models;

/// <summary>
/// Describes a generated type that needs a name.
/// </summary>
public sealed record TypeNameContext
{
    /// <summary>
    /// The original JSON key. If the type is used by an array or a dictionary, it is the key of the outermost one.
    /// </summary>
    public string JsonName { get; }

    /// <summary>
    /// Where the JSON objects of the type were found. If they are inside of several arrays or dictionaries, it is defined by the innermost one.
    /// </summary>
    public TypeNameKind Kind { get; }

    /// <summary>
    /// The JSON keys of the parents of <see cref="JsonName"/>, from the root to the direct parent. <br />
    /// It is empty for the direct members of the root. Arrays and the keys of dictionaries are not included.
    /// </summary>
    public IReadOnlyList<string> Parents { get; }

    /// <summary>
    /// The name the type has by default: <see cref="JsonName"/> in the language's default naming convention,
    /// followed by "Item" if <see cref="Kind"/> is not <see cref="TypeNameKind.Object"/>.
    /// </summary>
    public string DefaultName { get; }

    /// <summary>
    /// Creates the description of a generated type.
    /// </summary>
    /// <param name="jsonName">The original JSON key.</param>
    /// <param name="kind">Where the JSON objects of the type were found.</param>
    /// <param name="parents">The JSON keys of the parents, from the root to the direct parent.</param>
    /// <param name="defaultName">The name the type has by default.</param>
    internal TypeNameContext(string jsonName, TypeNameKind kind, IReadOnlyList<string> parents, string defaultName)
    {
        JsonName = jsonName;
        Kind = kind;
        Parents = parents;
        DefaultName = defaultName;
    }
}
