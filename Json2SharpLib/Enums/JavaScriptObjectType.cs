namespace Json2SharpLib.Enums;

/// <summary>
/// Represents the possible object types in the JavaScript language.
/// </summary>
public enum JavaScriptObjectType : byte
{
    /// <summary>
    /// A type definition in a JSDoc comment. It has no effect at run time.
    /// </summary>
    JsDoc,

    /// <summary>
    /// A Zod schema and the JSDoc type definition inferred from it, in an ES module. The generated code needs Zod 4.
    /// </summary>
    Zod
}
