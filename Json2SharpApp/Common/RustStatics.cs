using Json2SharpLib.Enums;
using System.Collections.Frozen;

namespace Json2SharpApp.Common;

/// <summary>
/// Contains <see langword="static"/> data related to Rust structs.
/// </summary>
internal static class RustStatics
{
    /// <summary>
    /// Defines CLI options for struct visibility.
    /// </summary>
    public static FrozenDictionary<string, RustVisibility> Visibilities { get; } = new Dictionary<string, RustVisibility>()
    {
        ["pub"] = RustVisibility.Public,
        ["crate"] = RustVisibility.Crate,
        ["private"] = RustVisibility.Private
    }.ToFrozenDictionary();

    /// <summary>
    /// Defines CLI options for the traits structs can derive.
    /// </summary>
    public static FrozenDictionary<string, RustDerives> Derives { get; } = new Dictionary<string, RustDerives>()
    {
        ["debug"] = RustDerives.Debug,
        ["clone"] = RustDerives.Clone,
        ["partialeq"] = RustDerives.PartialEq,
        ["eq"] = RustDerives.Eq,
        ["hash"] = RustDerives.Hash,
        ["default"] = RustDerives.Default
    }.ToFrozenDictionary();
}
