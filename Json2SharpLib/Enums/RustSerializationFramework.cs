namespace Json2SharpLib.Enums;

/// <summary>
/// Represents the Rust serialization frameworks supported by Json2Sharp. <br />
/// Regardless of the framework, dictionaries only need the standard library.
/// </summary>
public enum RustSerializationFramework : byte
{
    /// <summary>
    /// The <c>serde</c> framework. <br />
    /// It needs the <c>serde</c> crate with the <c>derive</c> feature, and <c>serde_json</c> for values of unknown type.
    /// Dates need <c>chrono</c> and GUIDs need <c>uuid</c>, both with the <c>serde</c> feature.
    /// </summary>
    Serde,

    /// <summary>
    /// The <c>miniserde</c> framework. It only needs the <c>miniserde</c> crate. <br />
    /// Dates and GUIDs are always strings, so the options that detect them have no effect.
    /// Integers that don't fit in 64 bits are <c>f64</c>, so they lose precision.
    /// </summary>
    Miniserde,

    /// <summary>
    /// No framework. The structs cannot be serialized and the original JSON keys of renamed fields are discarded. <br />
    /// Dates need the <c>chrono</c> crate and GUIDs need <c>uuid</c>. Values of unknown type only need the standard library.
    /// </summary>
    None
}
