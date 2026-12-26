using Json2SharpApp.Models;
using Json2SharpLib.Enums;

namespace Json2SharpApp.Common;

/// <summary>
/// Contains <see langword="static"/> data related to Dart classes.
/// </summary>
internal static class DartStatics
{
    /// <summary>
    /// Defines CLI options for serialization libraries.
    /// </summary>
    public static ChoiceGroup<DartSerializationLibrary> SerializationLibraries { get; } = new(
        "Serialization",
        (DartSerializationLibrary.JsonSerializable, ["jsonserializable", "json_serializable"]),
        (DartSerializationLibrary.DartConvert, ["convert", "dartconvert"]),
        (DartSerializationLibrary.Freezed, ["freezed"]),
        (DartSerializationLibrary.DartMappable, ["dartmappable", "dart_mappable"]),
        (DartSerializationLibrary.None, ["noann", "noannotation"])
    );

    /// <summary>
    /// Defines CLI options for the class styles of freezed.
    /// </summary>
    public static ChoiceGroup<DartFreezedClassStyle> FreezedClassStyles { get; } = new(
        "Class style of freezed",
        (DartFreezedClassStyle.PrimaryConstructor, ["primary"]),
        (DartFreezedClassStyle.FactoryConstructor, ["factory"])
    );

    /// <summary>
    /// Defines CLI options for whether fields are mutable.
    /// </summary>
    public static ChoiceGroup<bool> Mutabilities { get; } = new(
        "Mutability",
        (false, ["final"]),
        (true, ["mutable"])
    );

    /// <summary>
    /// Defines the CLI option for the amount of indentation characters.
    /// </summary>
    public static IndentationAmountGroup IndentationAmount { get; } = new(2, " with spaces, ind:1 with tabs");

    /// <summary>
    /// Defines all option groups that are specific to Dart, except for the ones that replace shared groups.
    /// </summary>
    public static IReadOnlyList<ConfigGroup> Groups { get; } = [SerializationLibraries, FreezedClassStyles, Mutabilities];
}
