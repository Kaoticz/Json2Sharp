using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Text;

namespace Json2SharpLib.Emitters.Java;

/// <summary>
/// Parses JSON data into a Java class.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class JavaClassEmitter(Json2SharpJavaOptions options) : JavaEmitter(options, FrozenSet<string>.Empty)
{
    /// <inheritdoc />
    protected override void AppendType(StringBuilder stringBuilder, InferredObject type, bool hasDataType)
    {
        var members = GetMembers(type).ToArray();

        if (NullabilityAnnotation is JavaNullabilityAnnotation.Lombok)
            stringBuilder.AppendLine((hasDataType) ? "@lombok.Data" : "@Data");

        stringBuilder.AppendLine($"public class {type.Name} {{");

        foreach (var (member, identifier) in members)
        {
            AppendField(stringBuilder, member, identifier);
            stringBuilder.AppendLine();
        }

        // Lombok generates the accessors.
        if (NullabilityAnnotation is not JavaNullabilityAnnotation.Lombok)
        {
            var accessorNames = GetAccessorNames(members.Select(x => x.Identifier));

            for (var index = 0; index < members.Length; index++)
            {
                AppendAccessors(stringBuilder, Rules.GetTypeCode(members[index].Member.Type), members[index].Identifier, accessorNames[index]);
                stringBuilder.AppendLine();
            }
        }

        // Remove the last blank line
        stringBuilder.Length -= Environment.NewLine.Length;
        stringBuilder.Append('}');
    }

    /// <inheritdoc />
    protected override IEnumerable<string> GetImports(IReadOnlyList<InferredObject> types)
    {
        var imports = base.GetImports(types);

        var memberTypes = types.SelectMany(x => x.Members).Select(x => x.Type).ToArray();

        if (memberTypes.Any(x => x.IsArray))
            imports = imports.Append("java.util.ArrayList");

        if (memberTypes.Any(x => x.IsDictionary))
            imports = imports.Append("java.util.HashMap");

        if (NullabilityAnnotation is JavaNullabilityAnnotation.Lombok && !types.Any(x => x.Name is "Data"))
            imports = imports.Append("lombok.Data");

        return imports;
    }

    /// <summary>
    /// Appends a field declaration.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the field to.</param>
    /// <param name="member">The member the field represents.</param>
    /// <param name="identifier">The Java name of the member.</param>
    private void AppendField(StringBuilder stringBuilder, InferredMember member, string identifier)
    {
        foreach (var annotation in GetAnnotations(member))
            stringBuilder.AppendIndentedLine(annotation, IndentationPadding, 1);

        var initializer = (member.Type.IsArray) ? " = new ArrayList<>()"
            : (member.Type.IsDictionary) ? " = new HashMap<>()"
            : string.Empty;

        stringBuilder.AppendIndentedLine($"private {Rules.GetTypeCode(member.Type)} {identifier}{initializer};", IndentationPadding, 1);
    }

    /// <summary>
    /// Appends the getter and the setter of a field.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the methods to.</param>
    /// <param name="typeCode">The type of the field.</param>
    /// <param name="identifier">The name of the field.</param>
    /// <param name="accessorName">The name of the methods, without their prefix.</param>
    private void AppendAccessors(StringBuilder stringBuilder, string typeCode, string identifier, string accessorName)
    {
        stringBuilder.AppendIndentedLine($"public {typeCode} get{accessorName}() {{", IndentationPadding, 1);
        stringBuilder.AppendIndentedLine($"return {identifier};", IndentationPadding, 2);
        stringBuilder.AppendIndentedLine("}", IndentationPadding, 1);
        stringBuilder.AppendLine();
        stringBuilder.AppendIndentedLine($"public void set{accessorName}({typeCode} {identifier}) {{", IndentationPadding, 1);
        stringBuilder.AppendIndentedLine($"this.{identifier} = {identifier};", IndentationPadding, 2);
        stringBuilder.AppendIndentedLine("}", IndentationPadding, 1);
    }

    /// <summary>
    /// Gets unique names for the accessors of the specified fields. Fields that only differ in casing can have the same accessor name.
    /// </summary>
    /// <param name="identifiers">The names of the fields.</param>
    /// <returns>The names of the accessors without their prefix, in the same order.</returns>
    private static IReadOnlyList<string> GetAccessorNames(IEnumerable<string> identifiers)
    {
        var names = identifiers.Select(x => (x.Length > 1 && x[0] is '_' && char.IsDigit(x[1])) ? x : x.ToPascalCase());

        // All objects already have a "getClass" method.
        return TypeNaming.GetUniqueNames(names, static x => x, static (_, x) => x is not "Class");
    }
}
