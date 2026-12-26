using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.TypeScript;

/// <summary>
/// Parses JSON data into TypeScript interfaces or type aliases.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class TypeScriptTypeEmitter(Json2SharpTypeScriptOptions options) : TypeScriptEmitter(options, new TypeScriptRules(options))
{
    private readonly string _exportModifier = (options.IsExported) ? "export " : string.Empty;
    private readonly bool _isInterface = options.TargetType is TypeScriptObjectType.Interface;
    private readonly string _memberModifier = (options.IsReadOnly) ? "readonly " : string.Empty;

    /// <inheritdoc />
    protected override void AppendType(StringBuilder stringBuilder, InferredObject type)
    {
        stringBuilder.AppendLine((_isInterface) ? $"{_exportModifier}interface {type.Name} {{" : $"{_exportModifier}type {type.Name} = {{");

        foreach (var member in type.Members)
        {
            var optionalMark = (member.CanBeMissing) ? "?" : string.Empty;

            stringBuilder.AppendIndentedLine($"{_memberModifier}{GetKeyCode(member)}{optionalMark}: {Rules.GetTypeCode(member.Type)};", IndentationPadding, 1);
        }

        stringBuilder.AppendLine((_isInterface) ? "}" : "};");
    }
}
