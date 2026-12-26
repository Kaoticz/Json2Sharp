using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Text;

namespace Json2SharpLib.Emitters.CSharp;

/// <summary>
/// Parses JSON data into a C# record using a primary constructor.
/// </summary>
internal sealed class CSharpRecordEmitter : CSharpEmitter
{
    /// <summary>
    /// The members of records and objects that cannot be hidden by the parameters of a primary constructor.
    /// </summary>
    private static readonly FrozenSet<string> _reservedMemberNames = new[]
    {
        "Clone", "Deconstruct", "EqualityContract", "Equals", "GetHashCode", "GetType",
        "MemberwiseClone", "PrintMembers", "ReferenceEquals", "ToString"
    }.ToFrozenSet();

    private readonly string _accessibility;
    private readonly string _serializationAttribute;

    /// <summary>
    /// Creates an object that parses JSON data into a C# record using a primary constructor.
    /// </summary>
    /// <param name="options">The parsing options.</param>
    internal CSharpRecordEmitter(Json2SharpCSharpOptions options) : base(options, false, _reservedMemberNames)
    {
        _accessibility = options.AccessibilityLevel.ToCode() + (options.IsSealed ? " sealed" : string.Empty);

        // Without the "property" target, the attribute only applies to the parameter and the original name is not used for writing.
        _serializationAttribute = (options.SerializationAttribute is CSharpSerializationAttribute.NoAttribute)
            ? string.Empty
            : "property: " + options.SerializationAttribute.ToCode();
    }

    /// <inheritdoc />
    protected override void AppendType(StringBuilder stringBuilder, InferredObject type)
    {
        var parameters = GetMembers(type).Select(x => IndentationPadding + CreateParameter(x.Member, x.Identifier));

        stringBuilder.AppendLine($"{_accessibility} record {type.Name}(");
        stringBuilder.AppendJoin(',' + Environment.NewLine, parameters);
        stringBuilder.AppendLine();
        stringBuilder.Append(");");
    }

    /// <summary>
    /// Creates a parameter of a primary constructor.
    /// </summary>
    /// <param name="member">The member the parameter represents.</param>
    /// <param name="identifier">The C# name of the member.</param>
    /// <remarks>Example: [property: JsonProperty("prop_name")] int PropName</remarks>
    /// <returns>The parameter.</returns>
    private string CreateParameter(InferredMember member, string identifier)
    {
        var parameter = $"{Rules.GetTypeCode(member.Type)} {identifier}";

        return (string.IsNullOrWhiteSpace(_serializationAttribute))
            ? parameter
            : $"[{_serializationAttribute}(\"{Rules.EscapeString(member.JsonName)}\")] {parameter}";
    }
}
