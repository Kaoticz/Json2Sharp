namespace Json2SharpLib.Enums;

/// <summary>
/// Represents the optional traits a Rust struct can derive. <br />
/// <c>Serialize</c> and <c>Deserialize</c> are not listed because they are always derived.
/// </summary>
[Flags]
public enum RustDerives : byte
{
    /// <summary>
    /// No optional traits.
    /// </summary>
    None = 0,

    /// <summary>
    /// The <c>Debug</c> trait.
    /// </summary>
    Debug = 1 << 0,

    /// <summary>
    /// The <c>Clone</c> trait.
    /// </summary>
    Clone = 1 << 1,

    /// <summary>
    /// The <c>PartialEq</c> trait.
    /// </summary>
    PartialEq = 1 << 2,

    /// <summary>
    /// The <c>Eq</c> trait. It is omitted from structs that contain floating point numbers.
    /// Structs that derive it also derive <c>PartialEq</c>.
    /// </summary>
    Eq = 1 << 3,

    /// <summary>
    /// The <c>Hash</c> trait. It is omitted from structs that contain floating point numbers.
    /// </summary>
    Hash = 1 << 4,

    /// <summary>
    /// The <c>Default</c> trait.
    /// </summary>
    Default = 1 << 5
}
