using Json2SharpApp.Models;
using Json2SharpLib.Enums;

namespace Json2SharpApp.Common;

/// <summary>
/// Contains <see langword="static"/> data related to Go structs.
/// </summary>
internal static class GoStatics
{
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
    public static IReadOnlyList<ConfigGroup> Groups { get; } = [];
}
