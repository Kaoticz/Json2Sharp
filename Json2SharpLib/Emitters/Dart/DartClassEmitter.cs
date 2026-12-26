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
    /// Gets the code that adds the generated mixin to a class.
    /// </summary>
    /// <param name="type">The class.</param>
    /// <returns>The code that comes after the name of the class. It is empty if there is no mixin.</returns>
    protected virtual string GetClassMixin(InferredObject type)
        => string.Empty;

    /// <summary>
    /// Gets the reason why a class cannot have the field of a member. It is written as a comment in the place of the field.
    /// </summary>
    /// <param name="member">The member the field would represent.</param>
    /// <returns>The reason or <see langword="null"/> if the class can have the field.</returns>
    protected virtual string? GetOmissionReason(InferredMember member)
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

        stringBuilder.AppendLine($"class {type.Name}{GetClassMixin(type)} {{");

        AppendFields(stringBuilder, members);
        AppendConstructor(stringBuilder, type, [.. members.Where(x => GetOmissionReason(x.Member) is null)]);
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
            if (GetOmissionReason(member) is { } omissionReason)
            {
                if (hasAnnotation)
                    stringBuilder.AppendLine();

                stringBuilder.AppendIndentedLine($"// {omissionReason}", IndentationPadding, 1);
                hasAnnotation = true;
                continue;
            }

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
    /// <param name="members">The members that have a field and their identifiers.</param>
    private void AppendConstructor(StringBuilder stringBuilder, InferredObject type, IReadOnlyList<(InferredMember Member, string Identifier)> members)
    {
        var modifier = (IsMutable) ? string.Empty : "const ";

        // Empty lists of named parameters are not valid.
        if (members.Count is 0)
        {
            stringBuilder.AppendIndentedLine($"{modifier}{type.Name}();", IndentationPadding, 1);
            return;
        }

        stringBuilder.AppendIndentedLine($"{modifier}{type.Name}({{", IndentationPadding, 1);

        foreach (var (member, identifier) in members)
            stringBuilder.AppendIndentedLine($"{((member.CanBeMissing) ? string.Empty : "required ")}this.{identifier},", IndentationPadding, 2);

        stringBuilder.AppendIndentedLine("});", IndentationPadding, 1);
    }
}
