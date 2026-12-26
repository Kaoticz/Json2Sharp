using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.Dart;

/// <summary>
/// Parses JSON data into Dart classes that use the <c>freezed</c> package.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class DartFreezedEmitter(Json2SharpDartOptions options) : DartEmitter(options)
{
    private readonly DartFreezedClassStyle _classStyle = options.FreezedClassStyle;

    /// <inheritdoc />
    protected override string LibraryImport
        => "package:freezed_annotation/freezed_annotation.dart";

    /// <inheritdoc />
    protected override IReadOnlyList<string> PartExtensions { get; } = [".freezed.dart", ".g.dart"];

    /// <inheritdoc />
    protected override void AppendClass(StringBuilder stringBuilder, InferredObject type)
    {
        stringBuilder.AppendLine((IsMutable) ? "@unfreezed" : "@freezed");

        if (_classStyle is DartFreezedClassStyle.PrimaryConstructor)
            AppendPrimaryConstructorClass(stringBuilder, type);
        else
            AppendFactoryConstructorClass(stringBuilder, type);

        stringBuilder.AppendLine("}");
    }

    /// <summary>
    /// Appends a class with a primary constructor, except for its last line. <br />
    /// The library does not add the support for JSON to these classes, so it has to be explicit.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the class to.</param>
    /// <param name="type">The type to be appended.</param>
    private void AppendPrimaryConstructorClass(StringBuilder stringBuilder, InferredObject type)
    {
        var (classModifier, fieldModifier) = (IsMutable) ? (string.Empty, "var ") : ("const ", "final ");

        stringBuilder.AppendLine(GetJsonSerializableAnnotation(type));
        stringBuilder.AppendLine($"class {classModifier}{type.Name}({{");
        AppendParameters(stringBuilder, type, fieldModifier, 1);
        stringBuilder.AppendLine($"}}) with _${type.Name} {{");
        AppendJsonSerializableMethods(stringBuilder, type, true);
    }

    /// <summary>
    /// Appends a class with a factory constructor, except for its last line.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the class to.</param>
    /// <param name="type">The type to be appended.</param>
    private void AppendFactoryConstructorClass(StringBuilder stringBuilder, InferredObject type)
    {
        var constructorModifier = (IsMutable) ? string.Empty : "const ";

        stringBuilder.AppendLine($"abstract class {type.Name} with _${type.Name} {{");

        // The library adds the annotation by itself, but not with the option needed by nested types. It copies this one to the class it generates.
        if (type.Dependencies.Any())
        {
            stringBuilder.AppendIndentedLine("// ignore: invalid_annotation_target", IndentationPadding, 1);
            stringBuilder.AppendIndentedLine(GetJsonSerializableAnnotation(type), IndentationPadding, 1);
        }

        stringBuilder.AppendIndentedLine($"{constructorModifier}factory {type.Name}({{", IndentationPadding, 1);
        AppendParameters(stringBuilder, type, string.Empty, 2);
        stringBuilder.AppendIndentedLine($"}}) = _{type.Name};", IndentationPadding, 1);
        stringBuilder.AppendLine();
        AppendJsonSerializableMethods(stringBuilder, type, false);
    }

    /// <summary>
    /// Appends the parameters that declare the fields of a class.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the parameters to.</param>
    /// <param name="type">The class.</param>
    /// <param name="modifier">The text that comes before the types.</param>
    /// <param name="level">The indentation level.</param>
    private void AppendParameters(StringBuilder stringBuilder, InferredObject type, string modifier, int level)
    {
        foreach (var (member, identifier) in GetMembers(type))
        {
            var requirement = (member.CanBeMissing) ? string.Empty : "required ";
            stringBuilder.AppendIndentedLine($"{GetJsonKeyAnnotation(member)} {requirement}{modifier}{Rules.GetTypeCode(member.Type)} {identifier},", IndentationPadding, level);
        }
    }
}
