using Json2SharpApp.Models;
using Json2SharpLib.Emitters.Java;
using Json2SharpLib.Enums;

namespace Json2SharpApp.Common;

/// <summary>
/// Contains <see langword="static"/> data related to Java serialization.
/// </summary>
internal static class JavaStatics
{
    /// <summary>
    /// Defines CLI options for whether records should be used instead of classes.
    /// </summary>
    public static ChoiceGroup<bool> RecordTypes { get; } = new(
        "Structure",
        (true, ["record"]),
        (false, ["class"])
    );

    /// <summary>
    /// Defines CLI options for serialization annotations.
    /// </summary>
    public static ChoiceGroup<JavaSerializationAnnotation> SerializationAnnotations { get; } = new(
        "Serialization",
        (JavaSerializationAnnotation.Jackson, ["jackson"]),
        (JavaSerializationAnnotation.Gson, ["gson"]),
        (JavaSerializationAnnotation.Moshi, ["moshi"]),
        (JavaSerializationAnnotation.NoAnnotation, ["noann", "noannotation"])
    );

    /// <summary>
    /// Defines CLI options for nullability annotations.
    /// </summary>
    public static ChoiceGroup<JavaNullabilityAnnotation> NullabilityAnnotations { get; } = new(
        "Nullability",
        (JavaNullabilityAnnotation.NoAnnotation, ["nonull", "nonullability"]),
        (JavaNullabilityAnnotation.Jakarta, ["jakarta"]),
        (JavaNullabilityAnnotation.JSpecify, ["jspecify"]),
        (JavaNullabilityAnnotation.JetBrains, ["jetbrains"]),
        (JavaNullabilityAnnotation.Lombok, ["lombok"]),
        (JavaNullabilityAnnotation.FindBugs, ["findbugs"])
    );

    /// <summary>
    /// Defines the CLI option for the name of the package.
    /// </summary>
    public static NameGroup PackageName { get; } = new("Package name", "package", JavaNaming.IsPackageName, JavaNaming.GetInvalidPackageNameMessage);

    /// <summary>
    /// Defines all option groups that are specific to Java.
    /// </summary>
    public static IReadOnlyList<ConfigGroup> Groups { get; } = [RecordTypes, SerializationAnnotations, NullabilityAnnotations, PackageName];
}
