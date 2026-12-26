namespace Json2SharpLib.Enums;

/// <summary>
/// Represents the visibility a Go struct can have. It is defined by the first letter of its name.
/// </summary>
public enum GoVisibility : byte
{
    /// <summary>
    /// The struct is visible to other packages. Its name starts with an uppercase letter.
    /// </summary>
    Exported,

    /// <summary>
    /// The struct is only visible to its own package. Its name does not start with an uppercase letter.
    /// </summary>
    Unexported
}
