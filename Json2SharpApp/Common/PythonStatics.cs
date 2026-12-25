using Json2SharpApp.Models;
using Json2SharpLib.Enums;

namespace Json2SharpApp.Common;

/// <summary>
/// Contains <see langword="static"/> data related to Python classes.
/// </summary>
internal static class PythonStatics
{
    /// <summary>
    /// Defines CLI options for object types.
    /// </summary>
    public static ChoiceGroup<PythonObjectType> ObjectTypes { get; } = new(
        "Structure",
        (PythonObjectType.DataClass, ["dc", "dataclass"]),
        (PythonObjectType.Pydantic, ["pyd", "pydantic"]),
        (PythonObjectType.Class, ["class"])
    );

    /// <summary>
    /// Defines CLI options for whether nullable types should use "Optional".
    /// </summary>
    public static ChoiceGroup<bool> OptionalTypes { get; } = new(
        "Nullability",
        (false, ["nopt", "nooptional"]),
        (true, ["opt", "optional"])
    );

    /// <summary>
    /// Defines CLI options for whether type hints should be added.
    /// </summary>
    public static ChoiceGroup<bool> TypeHints { get; } = new(
        "Type hints",
        (true, ["th", "typehints"]),
        (false, ["nth", "notypehints"])
    );

    /// <summary>
    /// Defines all option groups that are specific to Python.
    /// </summary>
    public static IReadOnlyList<ConfigGroup> Groups { get; } = [ObjectTypes, OptionalTypes, TypeHints];
}
