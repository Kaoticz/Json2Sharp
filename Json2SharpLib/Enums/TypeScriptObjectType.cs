namespace Json2SharpLib.Enums;

/// <summary>
/// Represents the possible object types in the TypeScript language.
/// </summary>
public enum TypeScriptObjectType : byte
{
    /// <summary>
    /// An interface.
    /// </summary>
    Interface,

    /// <summary>
    /// A type alias.
    /// </summary>
    TypeAlias,

    /// <summary>
    /// A Zod schema and the type inferred from it. The generated code needs Zod 4.
    /// </summary>
    Zod
}
