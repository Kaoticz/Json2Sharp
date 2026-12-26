using Json2SharpApp.Models;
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
    public static ChoiceGroup<RustVisibility> Visibilities { get; } = new(
        "Visibility",
        (RustVisibility.Public, ["pub"]),
        (RustVisibility.Crate, ["crate"]),
        (RustVisibility.Private, ["private"])
    );

    /// <summary>
    /// Defines CLI options for serialization frameworks.
    /// </summary>
    public static ChoiceGroup<RustSerializationFramework> SerializationFrameworks { get; } = new(
        "Serialization",
        (RustSerializationFramework.Serde, ["serde"]),
        (RustSerializationFramework.Miniserde, ["miniserde"]),
        (RustSerializationFramework.None, ["noann", "noannotation"])
    );

    /// <summary>
    /// Defines CLI options for the traits structs can derive.
    /// </summary>
    public static DerivesGroup Derives { get; } = new(
        new Dictionary<string, RustDerives>()
        {
            ["debug"] = RustDerives.Debug,
            ["clone"] = RustDerives.Clone,
            ["partialeq"] = RustDerives.PartialEq,
            ["eq"] = RustDerives.Eq,
            ["hash"] = RustDerives.Hash,
            ["default"] = RustDerives.Default
        }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase),
        RustDerives.Debug | RustDerives.Clone | RustDerives.PartialEq
    );

    /// <summary>
    /// Defines all option groups that are specific to Rust.
    /// </summary>
    public static IReadOnlyList<ConfigGroup> Groups { get; } = [Visibilities, SerializationFrameworks, Derives];
}
