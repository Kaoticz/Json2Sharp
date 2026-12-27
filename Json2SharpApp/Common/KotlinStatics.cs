using Json2SharpApp.Models;
using Json2SharpLib.Emitters.Kotlin;
using Json2SharpLib.Enums;

namespace Json2SharpApp.Common;

/// <summary>
/// Contains <see langword="static"/> data related to Kotlin serialization.
/// </summary>
internal static class KotlinStatics
{
    /// <summary>
    /// Defines CLI options for serialization annotations.
    /// </summary>
    public static ChoiceGroup<KotlinSerializationAnnotation> SerializationAnnotations { get; } = new(
        "Serialization",
        (KotlinSerializationAnnotation.Kotlinx, ["kotlinx"]),
        (KotlinSerializationAnnotation.Jackson, ["jackson"]),
        (KotlinSerializationAnnotation.Gson, ["gson"]),
        (KotlinSerializationAnnotation.Moshi, ["moshi"]),
        (KotlinSerializationAnnotation.NoAnnotation, ["noann", "noannotation"])
    );

    /// <summary>
    /// Defines CLI options for the types kotlinx.serialization has no serializer for.
    /// </summary>
    public static ChoiceGroup<KotlinxTypeHandling> KotlinxTypeHandlings { get; } = new(
        "Kotlinx type handling",
        (KotlinxTypeHandling.Contextual, ["contextual"]),
        (KotlinxTypeHandling.BuiltIn, ["builtin"])
    );

    /// <summary>
    /// Defines the CLI option for the name of the package.
    /// </summary>
    public static NameGroup PackageName { get; } = new("Package name", "package", KotlinNaming.IsPackageName, KotlinNaming.GetInvalidPackageNameMessage);

    /// <summary>
    /// Defines all option groups that are specific to Kotlin.
    /// </summary>
    public static IReadOnlyList<ConfigGroup> Groups { get; } = [SerializationAnnotations, KotlinxTypeHandlings, PackageName];
}
