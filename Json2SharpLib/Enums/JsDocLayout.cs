namespace Json2SharpLib.Enums;

/// <summary>
/// Represents how JSDoc type definitions declare their members.
/// </summary>
public enum JsDocLayout : byte
{
    /// <summary>
    /// The type definition has an inline object type, with one member per line.
    /// </summary>
    Inline,

    /// <summary>
    /// The type definition is followed by one <c>@property</c> tag per member. Types with at least one key that the tag cannot
    /// express use <see cref="Inline"/> instead.
    /// </summary>
    Property
}
