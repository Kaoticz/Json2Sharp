using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.Dart;

/// <summary>
/// Contains the logic shared by the emitters of Dart classes that declare their own fields and constructor.
/// </summary>
/// <param name="options">The parsing options.</param>
internal abstract class DartClassEmitter(Json2SharpDartOptions options) : DartEmitter(options)
{
    /// <summary>
    /// Gets the annotation of a class.
    /// </summary>
    /// <param name="type">The class.</param>
    /// <returns>The annotation or <see langword="null"/> if there is none.</returns>
    protected virtual string? GetClassAnnotation(InferredObject type)
        => null;

    /// <summary>
    /// Gets the annotation of a field.
    /// </summary>
    /// <param name="member">The member the field represents.</param>
    /// <returns>The annotation or <see langword="null"/> if there is none.</returns>
    protected virtual string? GetFieldAnnotation(InferredMember member)
        => null;

    /// <summary>
    /// Appends everything that comes after the constructor of a class.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the methods to.</param>
    /// <param name="type">The class.</param>
    /// <param name="members">The members of the class and their identifiers.</param>
    protected virtual void AppendMethods(StringBuilder stringBuilder, InferredObject type, IReadOnlyList<(InferredMember Member, string Identifier)> members)
    {
    }

    /// <inheritdoc />
    protected override void AppendClass(StringBuilder stringBuilder, InferredObject type)
    {
        var members = GetMembers(type).ToArray();

        if (GetClassAnnotation(type) is { } classAnnotation)
            stringBuilder.AppendLine(classAnnotation);

        stringBuilder.AppendLine($"class {type.Name} {{");

        AppendFields(stringBuilder, members);
        AppendConstructor(stringBuilder, type, members);
        AppendMethods(stringBuilder, type, members);

        stringBuilder.AppendLine("}");
    }

    /// <summary>
    /// Appends the fields of a class, with a blank line at the end.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the fields to.</param>
    /// <param name="members">The members of the class and their identifiers.</param>
    private void AppendFields(StringBuilder stringBuilder, IReadOnlyList<(InferredMember Member, string Identifier)> members)
    {
        var modifier = (IsMutable) ? string.Empty : "final ";
        var hasAnnotation = false;

        foreach (var (member, identifier) in members)
        {
            if (GetFieldAnnotation(member) is { } annotation)
            {
                // Fields with annotations have more than one line, so they are separated from each other.
                if (hasAnnotation)
                    stringBuilder.AppendLine();

                stringBuilder.AppendIndentedLine(annotation, IndentationPadding, 1);
                hasAnnotation = true;
            }

            stringBuilder.AppendIndentedLine($"{modifier}{Rules.GetTypeCode(member.Type)} {identifier};", IndentationPadding, 1);
        }

        stringBuilder.AppendLine();
    }

    /// <summary>
    /// Appends the constructor of a class.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the constructor to.</param>
    /// <param name="type">The class.</param>
    /// <param name="members">The members of the class and their identifiers.</param>
    private void AppendConstructor(StringBuilder stringBuilder, InferredObject type, IReadOnlyList<(InferredMember Member, string Identifier)> members)
    {
        var modifier = (IsMutable) ? string.Empty : "const ";

        stringBuilder.AppendIndentedLine($"{modifier}{type.Name}({{", IndentationPadding, 1);

        foreach (var (member, identifier) in members)
            stringBuilder.AppendIndentedLine($"{((member.CanBeMissing) ? string.Empty : "required ")}this.{identifier},", IndentationPadding, 2);

        stringBuilder.AppendIndentedLine("});", IndentationPadding, 1);
    }
}
