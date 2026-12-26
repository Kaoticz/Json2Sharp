using Json2SharpApp.Models;
using Json2SharpLib.Enums;

namespace Json2SharpApp.Common;

/// <summary>
/// Contains <see langword="static"/> data related to Go structs.
/// </summary>
internal static class GoStatics
{
    /// <summary>
    /// Defines CLI options for struct tags.
    /// </summary>
    public static ChoiceGroup<GoStructTag> StructTags { get; } = new(
        "Tags",
        (GoStructTag.Json, ["json"]),
        (GoStructTag.None, ["noann", "noannotation"])
    );

    /// <summary>
    /// Defines CLI options for struct visibility.
    /// </summary>
    public static ChoiceGroup<GoVisibility> Visibilities { get; } = new(
        "Visibility",
        (GoVisibility.Exported, ["exported"]),
        (GoVisibility.Unexported, ["unexported"])
    );

    /// <summary>
    /// Defines the CLI option for the name of the package.
    /// </summary>
    public static PackageNameGroup PackageName { get; } = new();

    /// <summary>
    /// Defines CLI options for the indentation character. Go uses tabs by default.
    /// </summary>
    public static ChoiceGroup<IndentationCharacterType> IndentationCharacters { get; } = new(
        "Indentation character",
        (IndentationCharacterType.Tab, ["tab"]),
        (IndentationCharacterType.Space, ["space"])
    );

    /// <summary>
    /// Defines the CLI option for the amount of indentation characters.
    /// </summary>
    public static IndentationAmountGroup IndentationAmount { get; } = new(1, " with tabs, ind:4 with spaces");

    /// <summary>
    /// Defines all option groups that are specific to Go, except for the ones that replace shared groups.
    /// </summary>
    public static IReadOnlyList<ConfigGroup> Groups { get; } = [StructTags, Visibilities, PackageName];
}
