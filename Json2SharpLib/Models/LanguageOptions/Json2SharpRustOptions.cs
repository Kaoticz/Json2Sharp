using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions.Abstractions;

namespace Json2SharpLib.Models.LanguageOptions;

/// <summary>
/// The parsing options for Rust types.
/// </summary>
public sealed record Json2SharpRustOptions : BaseLanguageOptions
{
    /// <summary>
    /// The visibility of the generated structs. Fields are always public. <br />
    /// Default is <see cref="RustVisibility.Public"/>.
    /// </summary>
    public RustVisibility Visibility { get; init; } = RustVisibility.Public;

    /// <summary>
    /// The framework used to serialize the generated structs. It also defines the types of unknown values, dates, GUIDs and large integers. <br />
    /// Default is <see cref="RustSerializationFramework.Serde"/>.
    /// </summary>
    public RustSerializationFramework SerializationFramework { get; init; } = RustSerializationFramework.Serde;

    /// <summary>
    /// The traits the generated structs should derive, in addition to the <c>Serialize</c> and <c>Deserialize</c> traits of the
    /// <see cref="SerializationFramework"/>, if there is one. Traits are omitted from the structs that cannot support them. <br />
    /// Default is <see cref="RustDerives.Debug"/>, <see cref="RustDerives.Clone"/> and <see cref="RustDerives.PartialEq"/>.
    /// </summary>
    public RustDerives Derives { get; init; } = RustDerives.Debug | RustDerives.Clone | RustDerives.PartialEq;
}
