using Json2SharpLib.Emitters.TypeScript;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpLib.Emitters.JavaScript;

/// <summary>
/// Parses JSON data into an ES module with Zod schemas and the JSDoc type definitions inferred from them.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class JavaScriptZodEmitter(Json2SharpJavaScriptOptions options)
    : TypeScriptZodEmitter(options, new JavaScriptZodRules(options), options.IsExported, options.IsReadOnly)
{
    /// <inheritdoc />
    protected override string GetInferredTypeCode(string name)
        => $"/** @typedef {{z.infer<typeof {name}>}} {name} */";
}
