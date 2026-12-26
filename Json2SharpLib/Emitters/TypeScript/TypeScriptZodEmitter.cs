using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpLib.Models.LanguageOptions.Abstractions;
using System.Text;

namespace Json2SharpLib.Emitters.TypeScript;

/// <summary>
/// Parses JSON data into Zod schemas and the types inferred from them. JavaScript only differs in how it declares these types.
/// </summary>
/// <param name="options">The parsing options.</param>
/// <param name="rules">The rules of the schemas.</param>
/// <param name="isExported">Whether the declarations are exported.</param>
/// <param name="isReadOnly">Whether the results of the schemas are read-only.</param>
internal class TypeScriptZodEmitter(BaseLanguageOptions options, TypeScriptZodRules rules, bool isExported, bool isReadOnly) : TypeScriptEmitter(options, rules)
{
    private readonly string _exportModifier = (isExported) ? "export " : string.Empty;
    private readonly string _objectModifier = (isReadOnly) ? TypeScriptZodRules.ReadOnlyModifier : string.Empty;

    /// <summary>
    /// Parses JSON data into Zod schemas and the TypeScript types inferred from them.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    public TypeScriptZodEmitter(Json2SharpTypeScriptOptions options) : this(options, new TypeScriptZodRules(options), options.IsExported, options.IsReadOnly)
    {
    }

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
        stringBuilder.AppendLine(GetInferredTypeCode(type.Name));
    }

    /// <summary>
    /// Gets the declaration of the type inferred from a schema. They have the same name.
    /// </summary>
    /// <param name="name">The name of the schema.</param>
    /// <returns>The declaration of the type.</returns>
    protected virtual string GetInferredTypeCode(string name)
        => $"{_exportModifier}type {name} = z.infer<typeof {name}>;";
}
