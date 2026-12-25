using Json2SharpApp.Models;
using Json2SharpLib.Enums;
using System.Collections.Frozen;

namespace Json2SharpApp.Common;

/// <summary>
/// Contains <see langword="static"/> data related to the options shared by all languages.
/// </summary>
internal static class SharedStatics
{
    /// <summary>
    /// Defines CLI options for the target language.
    /// </summary>
    public static ChoiceGroup<Language> Languages { get; } = new(
        "Language",
        (Language.CSharp, ["cs", "csharp"]),
        (Language.Java, ["java"]),
        (Language.Kotlin, ["kt", "kotlin"]),
        (Language.Python, ["py", "python"]),
        (Language.Rust, ["rs", "rust"])
    );

    /// <summary>
    /// Defines CLI options for the indentation character.
    /// </summary>
    public static ChoiceGroup<IndentationCharacterType> IndentationCharacters { get; } = new(
        "Indentation character",
        (IndentationCharacterType.Space, ["space"]),
        (IndentationCharacterType.Tab, ["tab"])
    );

    /// <summary>
    /// Defines the CLI option for the amount of indentation characters.
    /// </summary>
    public static IndentationAmountGroup IndentationAmount { get; } = new();

    /// <summary>
    /// Defines all option groups accepted by each language.
    /// </summary>
    public static FrozenDictionary<Language, IReadOnlyList<ConfigGroup>> LanguageGroups { get; } = new Dictionary<Language, IReadOnlyList<ConfigGroup>>()
    {
        [Language.CSharp] = [Languages, .. CSharpStatics.Groups, IndentationCharacters, IndentationAmount],
        [Language.Java] = [Languages, .. JavaStatics.Groups, IndentationCharacters, IndentationAmount],
        [Language.Kotlin] = [Languages, .. KotlinStatics.Groups, IndentationCharacters, IndentationAmount],
        [Language.Python] = [Languages, .. PythonStatics.Groups, IndentationCharacters, IndentationAmount],
        [Language.Rust] = [Languages, .. RustStatics.Groups, IndentationCharacters, IndentationAmount]
    }.ToFrozenDictionary();
}
