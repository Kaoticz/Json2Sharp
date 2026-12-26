namespace Json2SharpLib.Enums;

/// <summary>
/// Represents the tags the fields of a Go struct can have.
/// </summary>
public enum GoStructTag : byte
{
    /// <summary>
    /// The <c>json</c> tag. It works with both <c>encoding/json</c> and <c>encoding/json/v2</c>. <br />
    /// The tags of keys that can be missing have the <c>omitzero</c> option, which needs Go 1.24 or later.
    /// </summary>
    /// <remarks>
    /// Tags cannot represent empty keys, or keys that contain a quotation mark, apostrophe, backtick, backslash or comma. Their fields are
    /// excluded from the JSON data and have a comment with the original key.
    /// </remarks>
    Json,

    /// <summary>
    /// No tags. The original JSON keys are discarded.
    /// </summary>
    None
}
