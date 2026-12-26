using Json2SharpApp.Models;
using Json2SharpLib.Enums;

namespace Json2SharpApp.Common;

/// <summary>
/// Contains <see langword="static"/> data related to TypeScript types.
/// </summary>
internal static class TypeScriptStatics
{
    /// <summary>
    /// Defines CLI options for object types.
    /// </summary>
    public static ChoiceGroup<TypeScriptObjectType> ObjectTypes { get; } = new(
        "Structure",
        (TypeScriptObjectType.Interface, ["interface"]),
        (TypeScriptObjectType.TypeAlias, ["type"]),
        (TypeScriptObjectType.Zod, ["zod"])
    );

    /// <summary>
    /// Defines CLI options for whether declarations are exported.
    /// </summary>
    public static ChoiceGroup<bool> Exports { get; } = new(
        "Export",
        (true, ["export"]),
        (false, ["noexport"])
    );

    /// <summary>
    /// Defines CLI options for whether members, arrays and dictionaries are read-only.
    /// </summary>
    public static ChoiceGroup<bool> Mutabilities { get; } = new(
        "Mutability",
        (false, ["mutable"]),
        (true, ["readonly"])
    );

    /// <summary>
    /// Defines CLI options for whether the type of values that cannot be inferred is "any".
    /// </summary>
    public static ChoiceGroup<bool> UnknownTypes { get; } = new(
        "Unknown type",
        (false, ["unknown"]),
        (true, ["any"])
    );

    /// <summary>
    /// Defines CLI options for how Zod schemas handle dates.
    /// </summary>
    public static ChoiceGroup<ZodDateHandling> ZodDateHandlings { get; } = new(
        "Zod dates",
        (ZodDateHandling.IsoDate, ["isodate"]),
        (ZodDateHandling.JsDate, ["jsdate"])
    );

    /// <summary>
    /// Defines all option groups that are specific to TypeScript.
    /// </summary>
    public static IReadOnlyList<ConfigGroup> Groups { get; } = [ObjectTypes, Exports, Mutabilities, UnknownTypes, ZodDateHandlings];
}
