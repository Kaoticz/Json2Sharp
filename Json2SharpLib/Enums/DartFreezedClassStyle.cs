namespace Json2SharpLib.Enums;

/// <summary>
/// Represents the ways to declare the classes of the <c>freezed</c> package.
/// </summary>
public enum DartFreezedClassStyle : byte
{
    /// <summary>
    /// Classes with a primary constructor. They need Dart 3.13 and freezed 4, or later versions.
    /// </summary>
    PrimaryConstructor,

    /// <summary>
    /// Abstract classes with a factory constructor. They also support older versions of Dart, and freezed 3.
    /// </summary>
    FactoryConstructor
}
