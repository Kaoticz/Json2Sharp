using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Text;

namespace Json2SharpLib.Emitters.Python;

/// <summary>
/// Parses JSON data into a Python Pydantic class.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class PythonPydanticEmitter(Json2SharpPythonOptions options) : PythonEmitter(options, true)
{
    /// <inheritdoc />
    protected override string LibraryImport
        => "from pydantic import BaseModel, Field";

    /// <inheritdoc />
    protected override void AppendClass(StringBuilder stringBuilder, InferredObject type)
    {
        stringBuilder.AppendLine($"class {type.Name}(BaseModel):");

        foreach (var (member, identifier) in GetMembers(type))
        {
            var defaultValue = (member.CanBeMissing)
                ? " = None"
                : string.Empty;

            stringBuilder.AppendIndentedLine(
                $"{identifier}: Annotated[{Rules.GetTypeCode(member.Type)}, Field(alias='{Rules.EscapeString(member.JsonName)}')]{defaultValue}",
                IndentationPadding,
                1
            );
        }
    }

    /// <inheritdoc />
    protected override IEnumerable<string> GetTypingImports(string classes)
        => (classes.Contains("Optional[", StringComparison.Ordinal)) ? ["Annotated", "Optional"] : ["Annotated"];
}
