namespace Json2SharpLib.Enums;

/// <summary>
/// Represents the level of accessibility the generated C# types can have.
/// </summary>
/// <remarks>The other levels of the language are not valid for types that are not inside of another type.</remarks>
public enum CSharpAccessibilityLevel : byte
{
    /// <summary>
    /// Access is not restricted.
    /// </summary>
    Public,

    /// <summary>
    /// Access is limited to the current assembly.
    /// </summary>
    Internal
}
