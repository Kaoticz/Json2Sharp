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
    /// The traits the generated structs should derive, in addition to <c>Serialize</c> and <c>Deserialize</c>. <br />
    /// Default is <see cref="RustDerives.Debug"/>, <see cref="RustDerives.Clone"/> and <see cref="RustDerives.PartialEq"/>.
    /// </summary>
    public RustDerives Derives { get; init; } = RustDerives.Debug | RustDerives.Clone | RustDerives.PartialEq;

    /// <inheritdoc />
    public override Func<string, string> TypeNameHandler { get; init; } = static propertyName => propertyName.ToPascalCase();
}
