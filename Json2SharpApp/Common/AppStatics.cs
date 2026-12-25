using Json2SharpApp.Models;
using Json2SharpLib.Enums;

namespace Json2SharpApp.Common;

/// <summary>
/// Contains <see langword="static"/> data related to C# serialization. 
/// </summary>
internal static class CSharpStatics
{
    /// <summary>
    /// Defines CLI options for object types.
    /// </summary>
    public static ChoiceGroup<CSharpObjectType> ObjectTypes { get; } = new(
        "Structure",
        (CSharpObjectType.Record, ["record"]),
        (CSharpObjectType.Class, ["class"]),
        (CSharpObjectType.Struct, ["struct"])
    );

    /// <summary>
    /// Defines CLI options for accessibility levels.
    /// </summary>
    public static ChoiceGroup<CSharpAccessibilityLevel> AccessibilityLevels { get; } = new(
        "Visibility",
        (CSharpAccessibilityLevel.Public, ["public"]),
        (CSharpAccessibilityLevel.Internal, ["internal"]),
        (CSharpAccessibilityLevel.Protected, ["protected"]),
        (CSharpAccessibilityLevel.Private, ["private"]),
        (CSharpAccessibilityLevel.ProtectedInternal, ["protectedinternal"]),
        (CSharpAccessibilityLevel.PrivateProtected, ["privateprotected"])
    );

    /// <summary>
    /// Defines CLI options for serialization attributes.
    /// </summary>
    public static ChoiceGroup<CSharpSerializationAttribute> SerializationAttributes { get; } = new(
        "Serialization",
        (CSharpSerializationAttribute.SystemTextJson, ["stj", "systemtextjson"]),
        (CSharpSerializationAttribute.NewtonsoftJson, ["ntj", "newtonsoft", "newtonsoftjson"]),
        (CSharpSerializationAttribute.NoAttribute, ["noatt", "noattribute"])
    );

    /// <summary>
    /// Defines CLI options for whether properties are required.
    /// </summary>
    public static ChoiceGroup<bool> RequiredProperties { get; } = new(
        "Required property",
        (true, ["required"]),
        (false, ["notrequired"])
    );

    /// <summary>
    /// Defines CLI options for property setters.
    /// </summary>
    public static ChoiceGroup<CSharpSetterType> SetterTypes { get; } = new(
        "Setter",
        (CSharpSetterType.Init, ["init"]),
        (CSharpSetterType.Set, ["set"])
    );

    /// <summary>
    /// Defines CLI options for whether types are sealed.
    /// </summary>
    public static ChoiceGroup<bool> SealedTypes { get; } = new(
        "Sealed",
        (true, ["sealed"]),
        (false, ["notsealed"])
    );

    /// <summary>
    /// Defines all option groups that are specific to C#.
    /// </summary>
    public static IReadOnlyList<ConfigGroup> Groups { get; } = [ObjectTypes, AccessibilityLevels, SerializationAttributes, RequiredProperties, SetterTypes, SealedTypes];
}
