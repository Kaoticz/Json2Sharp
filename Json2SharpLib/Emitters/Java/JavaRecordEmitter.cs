using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.Java;

/// <summary>
/// Parses JSON data into a Java record.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class JavaRecordEmitter(Json2SharpJavaOptions options) : JavaEmitter(options)
{
    /// <inheritdoc />
    protected override void AppendType(StringBuilder stringBuilder, InferredObject type, bool hasDataType)
    {
        var components = GetMembers(type)
            .Select(x => GetAnnotations(x.Member).Append(Rules.GetTypeCode(x.Member.Type)).Append(x.Identifier))
            .Select(x => IndentationPadding + string.Join(' ', x));

        stringBuilder.AppendLine($"public record {type.Name}(");
        stringBuilder.AppendJoin(',' + Environment.NewLine, components);
        stringBuilder.AppendLine();
        stringBuilder.Append(") {}");
    }
}
