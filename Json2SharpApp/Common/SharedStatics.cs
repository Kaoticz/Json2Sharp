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
        (Language.Dart, ["dart"]),
        (Language.Go, ["go", "golang"]),
        (Language.Java, ["java"]),
        (Language.JavaScript, ["js", "javascript"]),
        (Language.Kotlin, ["kt", "kotlin"]),
        (Language.Python, ["py", "python"]),
        (Language.Rust, ["rs", "rust"]),
        (Language.TypeScript, ["ts", "typescript"])
    );

    /// <summary>
    /// Defines CLI options for whether dates are detected.
    /// </summary>
    public static ChoiceGroup<bool> DateDetection { get; } = new(
        "Date detection",
        (true, ["date"]),
        (false, ["nodate"])
    );

    /// <summary>
    /// Defines CLI options for whether GUIDs are detected.
    /// </summary>
    public static ChoiceGroup<bool> GuidDetection { get; } = new(
        "GUID detection",
        (true, ["guid"]),
        (false, ["noguid"])
    );

    /// <summary>
    /// Defines CLI options for whether durations are detected. They are only valid for the languages that have durations.
    /// </summary>
    public static ChoiceGroup<bool> DurationDetection { get; } = new(
        "Duration detection",
        (true, ["duration"]),
        (false, ["noduration"])
    );

    /// <summary>
    /// Defines CLI options for whether identical types are merged.
    /// </summary>
    public static ChoiceGroup<bool> TypeMerging { get; } = new(
        "Identical types",
        (false, ["nomerge"]),
        (true, ["merge"])
    );

    /// <summary>
    /// Defines CLI options for whether dictionaries are detected.
    /// </summary>
    public static ChoiceGroup<bool> DictionaryDetection { get; } = new(
        "Dictionary detection",
        (true, ["dict"]),
        (false, ["nodict"])
    );

    /// <summary>
    /// Defines the CLI option for the properties that are always dictionaries.
    /// </summary>
    public static DictionaryNamesGroup DictionaryNames { get; } = new();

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
    public static IndentationAmountGroup IndentationAmount { get; } = new(4);

    /// <summary>
    /// Defines all option groups accepted by each language.
    /// </summary>
    public static FrozenDictionary<Language, IReadOnlyList<ConfigGroup>> LanguageGroups { get; } = new Dictionary<Language, IReadOnlyList<ConfigGroup>>()
    {
        [Language.CSharp] = [Languages, .. CSharpStatics.Groups, DateDetection, GuidDetection, DurationDetection, TypeMerging, DictionaryDetection, DictionaryNames, IndentationCharacters, IndentationAmount],
        [Language.Dart] = [Languages, .. DartStatics.Groups, DateDetection, TypeMerging, DictionaryDetection, DictionaryNames, IndentationCharacters, DartStatics.IndentationAmount],
        [Language.Go] = [Languages, .. GoStatics.Groups, DateDetection, GuidDetection, TypeMerging, DictionaryDetection, DictionaryNames, GoStatics.IndentationCharacters, GoStatics.IndentationAmount],
        [Language.Java] = [Languages, .. JavaStatics.Groups, DateDetection, GuidDetection, DurationDetection, TypeMerging, DictionaryDetection, DictionaryNames, IndentationCharacters, IndentationAmount],
        [Language.JavaScript] = [Languages, .. JavaScriptStatics.Groups, DateDetection, GuidDetection, TypeMerging, DictionaryDetection, DictionaryNames, IndentationCharacters, IndentationAmount],
        [Language.Kotlin] = [Languages, .. KotlinStatics.Groups, DateDetection, GuidDetection, DurationDetection, TypeMerging, DictionaryDetection, DictionaryNames, IndentationCharacters, IndentationAmount],
        [Language.Python] = [Languages, .. PythonStatics.Groups, DateDetection, GuidDetection, TypeMerging, DictionaryDetection, DictionaryNames, IndentationCharacters, IndentationAmount],
        [Language.Rust] = [Languages, .. RustStatics.Groups, DateDetection, GuidDetection, TypeMerging, DictionaryDetection, DictionaryNames, IndentationCharacters, IndentationAmount],
        [Language.TypeScript] = [Languages, .. TypeScriptStatics.Groups, DateDetection, GuidDetection, TypeMerging, DictionaryDetection, DictionaryNames, IndentationCharacters, IndentationAmount]
    }.ToFrozenDictionary();
}
