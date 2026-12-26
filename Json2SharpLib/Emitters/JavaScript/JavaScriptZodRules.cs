using Json2SharpLib.Emitters.TypeScript;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpLib.Emitters.JavaScript;

/// <summary>
/// Defines how Zod represents inferred types and names in JavaScript. The schemas are the same as the ones of TypeScript.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed class JavaScriptZodRules(Json2SharpJavaScriptOptions options)
    : TypeScriptZodRules(options, options.IsReadOnly, options.UseAny, options.ZodDateHandling)
{
    /// <inheritdoc />
    public override string LanguageName
        => "JavaScript";
}
