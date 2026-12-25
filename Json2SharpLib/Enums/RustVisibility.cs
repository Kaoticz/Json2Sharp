namespace Json2SharpLib.Enums;

/// <summary>
/// Represents the visibility a Rust struct can have.
/// </summary>
public enum RustVisibility : byte
{
    /// <summary>
    /// Access is not restricted (<c>pub</c>).
    /// </summary>
    Public,

    /// <summary>
    /// Access is limited to the current crate (<c>pub(crate)</c>).
    /// </summary>
    Crate,

    /// <summary>
    /// Access is limited to the current module and its descendants.
    /// </summary>
    Private
}
