using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Emitters.TypeScript;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.JavaScript;

/// <summary>
/// Parses JSON data into JSDoc type definitions, in an ES module if they are exported.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class JavaScriptJsDocEmitter(Json2SharpJavaScriptOptions options) : TypeScriptEmitter(options, new JavaScriptRules(options))
{
    // The "@readonly" tag has no effect on "@property", so only inline types can be read-only.
    private readonly bool _usePropertyTags = options is { JsDocLayout: JsDocLayout.Property, IsReadOnly: false };
    // Without this, most configurations of the TypeScript compiler consider the file a global script. Its types could not be imported
    // and would clash with the ones of other files.
    private readonly string _moduleMarker = (options.IsExported) ? $"{Environment.NewLine}{Environment.NewLine}export {{}};" : string.Empty;
    private readonly string _memberModifier = (options.IsReadOnly) ? "readonly " : string.Empty;

    /// <inheritdoc />
    protected override string Emit(IReadOnlyList<InferredObject> types)
        => base.Emit(types) + _moduleMarker;

    /// <inheritdoc />
    protected override void AppendType(StringBuilder stringBuilder, InferredObject type)
    {
        stringBuilder.AppendLine("/**");

        if (_usePropertyTags && type.Members.All(x => JavaScriptRules.IsPropertyTagName(x.JsonName)))
            AppendPropertyTags(stringBuilder, type);
        else
            AppendInlineType(stringBuilder, type);

        stringBuilder.AppendLine(" */");
    }

    /// <summary>
    /// Appends a type definition whose members are in an inline object type.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the type to.</param>
    /// <param name="type">The type to be appended.</param>
    private void AppendInlineType(StringBuilder stringBuilder, InferredObject type)
    {
        stringBuilder.AppendLine(" * @typedef {{");

        foreach (var member in type.Members)
        {
            var optionalMark = (member.CanBeMissing) ? "?" : string.Empty;

            stringBuilder.AppendLine($" * {IndentationPadding}{_memberModifier}{GetKeyCode(member)}{optionalMark}: {Rules.GetTypeCode(member.Type)};");
        }

        stringBuilder.AppendLine($" * }}}} {type.Name}");
    }

    /// <summary>
    /// Appends a type definition whose members are in <c>@property</c> tags.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the type to.</param>
    /// <param name="type">The type to be appended.</param>
    private void AppendPropertyTags(StringBuilder stringBuilder, InferredObject type)
    {
        stringBuilder.AppendLine($" * @typedef {{Object}} {type.Name}");

        foreach (var member in type.Members)
        {
            var name = (member.CanBeMissing) ? $"[{member.JsonName}]" : member.JsonName;

            stringBuilder.AppendLine($" * @property {{{Rules.GetTypeCode(member.Type)}}} {name}");
        }
    }
}
