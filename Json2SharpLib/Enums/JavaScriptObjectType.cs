namespace Json2SharpLib.Enums;

/// <summary>
/// Represents the possible object types in the JavaScript language.
/// </summary>
public enum JavaScriptObjectType : byte
{
    /// <summary>
    /// A type definition in a JSDoc comment. It has no effect at run time. <br />
    /// If exports are enabled, the generated code ends with an empty export, so that it is an ES module whose types can be imported by other files.
    /// </summary>
    JsDoc,

    /// <summary>
    /// A Zod schema and the JSDoc type definition inferred from it, in an ES module. The generated code needs Zod 4.
    /// </summary>
    Zod
}
