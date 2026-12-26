using Json2SharpLib.Emitters.TypeScript;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Text.RegularExpressions;

namespace Json2SharpLib.Emitters.JavaScript;

/// <summary>
/// Defines how JSDoc type definitions represent inferred types and names. They have the same syntax as TypeScript types.
/// </summary>
/// <param name="options">The parsing options.</param>
internal sealed partial class JavaScriptRules(Json2SharpJavaScriptOptions options) : TypeScriptRules(options, options.IsReadOnly, options.UseAny)
{
    /// <summary>
    /// The names that JSDoc comments always interpret as built-in types, even if there is a type definition with the same name. <br />
    /// The last two are only interpreted that way if the compiler allows the type "any" to be implicit.
    /// </summary>
    private static readonly FrozenSet<string> _builtInTypeNames = new[]
    {
        "String", "Number", "BigInt", "Boolean", "Void", "Undefined", "Null", "Function", "array", "promise"
    }.ToFrozenSet();

    /// <inheritdoc />
    public override string LanguageName
        => "JavaScript";

    /// <inheritdoc />
    public override bool IsReservedTypeName(string typeName)
        => _builtInTypeNames.Contains(typeName) || base.IsReservedTypeName(typeName);

    /// <inheritdoc />
    public override string GetKeyCode(string jsonName)
    {
        // The key is inside of a comment, which would end at the first "*/".
        return base.GetKeyCode(jsonName).Replace("*/", @"*\u002f", StringComparison.Ordinal);
    }

    /// <summary>
    /// Checks if a JSON key can be the name in a <c>@property</c> tag, which cannot be quoted.
    /// </summary>
    /// <param name="jsonName">The JSON key.</param>
    /// <returns><see langword="true"/> if the tag can express the key, <see langword="false"/> otherwise.</returns>
    public static bool IsPropertyTagName(string jsonName)
        => PropertyTagNameRegex().IsMatch(jsonName);

    /// <summary>
    /// Matches the keys that can be in a <c>@property</c> tag. Unlike identifiers, they can have hyphens.
    /// </summary>
    [GeneratedRegex(@"\A[A-Za-z_$][A-Za-z0-9_$-]*\z")]
    private static partial Regex PropertyTagNameRegex();
}
