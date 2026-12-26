using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.Dart;

/// <summary>
/// Parses JSON data into Dart classes that use the <c>json_serializable</c> package.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class DartJsonSerializableEmitter(Json2SharpDartOptions options) : DartClassEmitter(options)
{
    /// <inheritdoc />
    protected override string LibraryImport
        => "package:json_annotation/json_annotation.dart";

    /// <inheritdoc />
    protected override IReadOnlyList<string> PartExtensions { get; } = [".g.dart"];

    /// <inheritdoc />
    protected override string GetClassAnnotation(InferredObject type)
        => GetJsonSerializableAnnotation(type);

    /// <inheritdoc />
    protected override string GetFieldAnnotation(InferredMember member)
        => $"@JsonKey(name: '{Rules.EscapeString(member.JsonName)}')";

    /// <inheritdoc />
    protected override void AppendMethods(StringBuilder stringBuilder, InferredObject type, IReadOnlyList<(InferredMember Member, string Identifier)> members)
    {
        stringBuilder.AppendLine();
        AppendJsonSerializableMethods(stringBuilder, type, true);
    }
}
