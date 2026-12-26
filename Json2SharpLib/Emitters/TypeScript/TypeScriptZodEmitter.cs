using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.TypeScript;

/// <summary>
/// Parses JSON data into Zod schemas and the types inferred from them.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class TypeScriptZodEmitter(Json2SharpTypeScriptOptions options) : TypeScriptEmitter(options, new TypeScriptZodRules(options))
{
    private readonly string _exportModifier = (options.IsExported) ? "export " : string.Empty;
    private readonly string _objectModifier = (options.IsReadOnly) ? TypeScriptZodRules.ReadOnlyModifier : string.Empty;

    /// <inheritdoc />
    protected override string Emit(IReadOnlyList<InferredObject> types)
    {
        // Schemas are values, so they have to be declared before they are used.
        return $"import {{ z }} from \"zod\";{Environment.NewLine}{Environment.NewLine}{base.Emit(TypeSorting.SortByDependency(types))}";
    }

    /// <inheritdoc />
    protected override void AppendType(StringBuilder stringBuilder, InferredObject type)
    {
        stringBuilder.AppendLine($"{_exportModifier}const {type.Name} = z.object({{");

        foreach (var member in type.Members)
        {
            var optionalModifier = (member.CanBeMissing) ? ".optional()" : string.Empty;

            stringBuilder.AppendIndentedLine($"{GetKeyCode(member)}: {Rules.GetTypeCode(member.Type)}{optionalModifier},", IndentationPadding, 1);
        }

        stringBuilder.AppendLine($"}}){_objectModifier};");
        stringBuilder.AppendLine($"{_exportModifier}type {type.Name} = z.infer<typeof {type.Name}>;");
    }
}
