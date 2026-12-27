using Json2SharpApp.Common;
using Json2SharpApp.Extensions;
using Json2SharpApp.Models;
using Json2SharpLib;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions;
using System.Diagnostics.CodeAnalysis;

namespace Json2SharpApp.Handlers;

/// <summary>
/// Contains methods that handle parsing of <see cref="Json2SharpOptions"/>.
/// </summary>
internal sealed class ConfigHandler
{
    /// <summary>
    /// Parses configuration options into a <see cref="Json2SharpOptions"/>.
    /// </summary>
    /// <param name="options">The command-line configuration options, as they were typed.</param>
    /// <param name="result">The parsed options or <see langword="null"/> if parsing failed.</param>
    /// <param name="errors">
    /// The lines that describe all problems found in the options or an empty collection if parsing was successful.
    /// </param>
    /// <returns><see langword="true"/> if the options were parsed successfully, <see langword="false"/> otherwise.</returns>
    public static bool Handle(IReadOnlyList<string> options, [NotNullWhen(true)] out Json2SharpOptions? result, out IReadOnlyList<string> errors)
    {
        // Repeated options are allowed. Most of them are not case-sensitive.
        var tokens = options
            .DistinctBy(x => (IsCaseSensitive(x)) ? x : x.ToUpperInvariant(), StringComparer.Ordinal)
            .ToArray();

        errors = (SharedStatics.Languages.TryGetValue(tokens, out var language))
            ? GetErrors(tokens, language)
            : GetLanguageConflictErrors(tokens);

        result = (errors.Count is not 0)
            ? null
            : new Json2SharpOptions()
            {
                TargetLanguage = language,
                CSharpOptions = (language is Language.CSharp) ? ParseCSharpOptions(tokens) : new(),
                PythonOptions = (language is Language.Python) ? ParsePythonOptions(tokens) : new(),
                JavaOptions = (language is Language.Java) ? ParseJavaOptions(tokens) : new(),
                KotlinOptions = (language is Language.Kotlin) ? ParseKotlinOptions(tokens) : new(),
                RustOptions = (language is Language.Rust) ? ParseRustOptions(tokens) : new(),
                TypeScriptOptions = (language is Language.TypeScript) ? ParseTypeScriptOptions(tokens) : new(),
                GoOptions = (language is Language.Go) ? ParseGoOptions(tokens) : new(),
                DartOptions = (language is Language.Dart) ? ParseDartOptions(tokens) : new(),
                JavaScriptOptions = (language is Language.JavaScript) ? ParseJavaScriptOptions(tokens) : new(),
            };

        return result is not null;
    }

    /// <summary>
    /// Gets the rules that define which names are valid in the specified language, even if some of the options are not valid.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <param name="language">The selected language.</param>
    /// <returns>The rules of the language.</returns>
    public static LanguageRules GetLanguageRules(IReadOnlyList<string> tokens, Language language)
    {
        // Only the names of Dart, Go, JavaScript, Kotlin and Rust depend on the options.
        return Json2Sharp.GetLanguageRules(new()
        {
            TargetLanguage = language,
            KotlinOptions = new() { SerializationAnnotation = KotlinStatics.SerializationAnnotations.GetValue(tokens) },
            RustOptions = new() { SerializationFramework = RustStatics.SerializationFrameworks.GetValue(tokens) },
            GoOptions = new() { Visibility = GoStatics.Visibilities.GetValue(tokens) },
            DartOptions = new() { SerializationLibrary = DartStatics.SerializationLibraries.GetValue(tokens) },
            JavaScriptOptions = new() { TargetType = JavaScriptStatics.ObjectTypes.GetValue(tokens) }
        });
    }

    /// <summary>
    /// Gets all problems in the options of the specified language.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <param name="language">The selected language.</param>
    /// <returns>The error messages, followed by the valid options if there are options the language does not accept.</returns>
    private static List<string> GetErrors(IReadOnlyList<string> tokens, Language language)
    {
        var errors = new List<string>();
        var groups = SharedStatics.LanguageGroups[language];
        var hasInvalidToken = false;

        foreach (var token in tokens)
        {
            if (groups.FirstOrDefault(x => x.Contains(token)) is { } group)
            {
                errors.AddRange(group.GetTokenErrors(token));
                continue;
            }

            var acceptedBy = GetLanguagesThatAccept(token);
            hasInvalidToken = true;

            errors.Add(
                (acceptedBy.Count is 0)
                    ? CreateUnknownTokenError(token)
                    : $"Error: the option \"{token}\" is not valid for {language.GetDisplayName()}. It is only valid for: {string.Join(", ", acceptedBy.Select(x => x.GetDisplayName()))}."
            );
        }

        errors.AddRange(
            groups.Select(x => (x.Name, Conflicts: x.GetConflicts(tokens)))
                .Where(x => x.Conflicts.Count is not 0)
                .Select(x => CreateConflictError(x.Name, x.Conflicts))
        );

        errors.AddRange(
            language switch
            {
                Language.CSharp => GetCSharpCombinationErrors(tokens),
                Language.Dart => GetDartCombinationErrors(tokens),
                Language.JavaScript => GetJavaScriptCombinationErrors(tokens),
                Language.Kotlin => GetKotlinCombinationErrors(tokens),
                Language.Python => GetPythonCombinationErrors(tokens),
                Language.Rust => GetRustCombinationErrors(tokens),
                Language.TypeScript => GetTypeScriptCombinationErrors(tokens),
                _ => []
            }
        );

        if (hasInvalidToken)
        {
            errors.Add($"Valid options for {language.GetDisplayName()}:");
            errors.AddRange(groups.Select(x => $"  {x.Name}: {x.Description}"));
        }

        return errors;
    }

    /// <summary>
    /// Gets the problems that can be found when more than one language is selected.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The error messages.</returns>
    private static List<string> GetLanguageConflictErrors(IReadOnlyList<string> tokens)
    {
        return
        [
            CreateConflictError(SharedStatics.Languages.Name, SharedStatics.Languages.GetConflicts(tokens)),
            .. tokens.Where(x => GetLanguagesThatAccept(x).Count is 0).Select(CreateUnknownTokenError),
            .. SharedStatics.IndentationAmount.Find(tokens).SelectMany(SharedStatics.IndentationAmount.GetTokenErrors),
            .. SharedStatics.DictionaryNames.Find(tokens).SelectMany(SharedStatics.DictionaryNames.GetTokenErrors),
            .. GetNameErrors(tokens)
        ];
    }

    /// <summary>
    /// Gets the problems in the names of namespaces and packages when more than one language is selected.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The error messages of the names that are not valid in any language, preferably from one of the selected languages.</returns>
    private static IEnumerable<string> GetNameErrors(IReadOnlyList<string> tokens)
    {
        var languages = SharedStatics.Languages.Find(tokens)
            .Select(x => SharedStatics.Languages.GetValue([x]))
            .ToHashSet();

        var groups = SharedStatics.LanguageGroups
            .OrderBy(x => !languages.Contains(x.Key))
            .ThenBy(x => x.Key.GetDisplayName(), StringComparer.Ordinal)
            .SelectMany(x => x.Value.OfType<NameGroup>())
            .ToArray();

        return tokens
            .Select(x => groups.Where(y => y.Contains(x)).Select(y => y.GetTokenErrors(x)).ToArray())
            .Where(x => x.Length is not 0 && x.All(y => y.Count is not 0))
            .SelectMany(x => x[0]);
    }

    /// <summary>
    /// Gets the problems caused by C# options that have no effect when used together.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The error messages.</returns>
    private static IEnumerable<string> GetCSharpCombinationErrors(IReadOnlyList<string> tokens)
    {
        // If the structure is in conflict, there is no way to know what has no effect.
        if (!CSharpStatics.ObjectTypes.TryGetValue(tokens, out var objectType))
            yield break;

        if (objectType is CSharpObjectType.Struct
            && CSharpStatics.SealedTypes.TryGetValue(tokens, out _)
            && CSharpStatics.SealedTypes.Find(tokens) is { Count: > 0 } sealedTokens)
            yield return $"Error: {Quote(sealedTokens)} has no effect with {Quote(CSharpStatics.ObjectTypes.Find(tokens))}, because structs cannot be inherited.";

        if (objectType is CSharpObjectType.Record
            && CSharpStatics.SetterTypes.TryGetValue(tokens, out var setterType)
            && setterType is CSharpSetterType.Init
            && CSharpStatics.RequiredProperties.TryGetValue(tokens, out var isRequired)
            && !isRequired)
            yield return $"Error: {Quote(CSharpStatics.RequiredProperties.Find(tokens))} has no effect on positional records. It needs \"class\", \"struct\" or \"set\".";
    }

    /// <summary>
    /// Gets the problems caused by Dart options that have no effect when used together.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The error messages.</returns>
    private static IEnumerable<string> GetDartCombinationErrors(IReadOnlyList<string> tokens)
    {
        // If the options are in conflict, there is no way to know what has no effect.
        if (DartStatics.SerializationLibraries.TryGetValue(tokens, out var serializationLibrary)
            && serializationLibrary is not DartSerializationLibrary.Freezed
            && DartStatics.FreezedClassStyles.TryGetValue(tokens, out _)
            && DartStatics.FreezedClassStyles.Find(tokens) is { Count: > 0 } classStyleTokens)
            yield return $"Error: {Quote(classStyleTokens)} has no effect on this serialization, because it only changes the code generated for \"freezed\".";
    }

    /// <summary>
    /// Gets the problems caused by JavaScript options that have no effect when used together.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The error messages.</returns>
    private static IEnumerable<string> GetJavaScriptCombinationErrors(IReadOnlyList<string> tokens)
    {
        // If the structure is in conflict, there is no way to know what has no effect.
        if (!JavaScriptStatics.ObjectTypes.TryGetValue(tokens, out var objectType))
            yield break;

        var layoutTokens = (JavaScriptStatics.JsDocLayouts.TryGetValue(tokens, out var layout))
            ? JavaScriptStatics.JsDocLayouts.Find(tokens)
            : [];

        var dateHandlingTokens = (JavaScriptStatics.ZodDateHandlings.TryGetValue(tokens, out _))
            ? JavaScriptStatics.ZodDateHandlings.Find(tokens)
            : [];

        if (objectType is JavaScriptObjectType.Zod)
        {
            if (layoutTokens.Count is not 0)
                yield return $"Error: {Quote(layoutTokens)} has no effect on Zod schemas, because it only changes JSDoc type definitions. It needs \"jsdoc\".";

            if (dateHandlingTokens.Count is not 0 && SharedStatics.DateDetection.TryGetValue(tokens, out var detectDates) && !detectDates)
                yield return $"Error: {Quote(dateHandlingTokens)} has no effect with {Quote(SharedStatics.DateDetection.Find(tokens))}, because it only changes the dates that are detected.";

            yield break;
        }

        foreach (var group in new[] { SharedStatics.DateDetection, SharedStatics.GuidDetection })
        {
            if (group.TryGetValue(tokens, out _) && group.Find(tokens) is { Count: > 0 } detectionTokens)
                yield return $"Error: {Quote(detectionTokens)} has no effect on JSDoc type definitions, because their dates and GUIDs are always strings. It needs \"zod\".";
        }

        if (dateHandlingTokens.Count is not 0)
            yield return $"Error: {Quote(dateHandlingTokens)} has no effect on JSDoc type definitions, because it only changes Zod schemas. It needs \"zod\".";

        if (layout is JsDocLayout.Property
            && layoutTokens.Count is not 0
            && JavaScriptStatics.Mutabilities.TryGetValue(tokens, out var isReadOnly)
            && isReadOnly)
            yield return $"Error: {Quote(JavaScriptStatics.Mutabilities.Find(tokens))} cannot be used with {Quote(layoutTokens)}, because \"@property\" tags cannot be read-only. It needs \"inline\".";
    }

    /// <summary>
    /// Gets the problems caused by Kotlin options that have no effect when used together.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The error messages.</returns>
    private static IEnumerable<string> GetKotlinCombinationErrors(IReadOnlyList<string> tokens)
    {
        // If the options are in conflict, there is no way to know what has no effect.
        if (KotlinStatics.SerializationAnnotations.TryGetValue(tokens, out var serializationAnnotation)
            && serializationAnnotation is not KotlinSerializationAnnotation.Kotlinx
            && KotlinStatics.KotlinxTypeHandlings.TryGetValue(tokens, out _)
            && KotlinStatics.KotlinxTypeHandlings.Find(tokens) is { Count: > 0 } typeHandlingTokens)
            yield return $"Error: {Quote(typeHandlingTokens)} has no effect with {Quote(KotlinStatics.SerializationAnnotations.Find(tokens))}, because it only changes the code generated for \"kotlinx\".";
    }

    /// <summary>
    /// Gets the problems caused by Python options that have no effect when used together.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The error messages.</returns>
    private static IEnumerable<string> GetPythonCombinationErrors(IReadOnlyList<string> tokens)
    {
        if (!PythonStatics.TypeHints.TryGetValue(tokens, out var addTypeHints) || addTypeHints)
            yield break;

        var typeHintTokens = Quote(PythonStatics.TypeHints.Find(tokens));

        // Without an explicit structure, removing the type hints generates a regular class.
        if (PythonStatics.ObjectTypes.TryGetValue(tokens, out var objectType)
            && objectType is not PythonObjectType.Class
            && PythonStatics.ObjectTypes.Find(tokens) is { Count: > 0 } objectTypeTokens)
            yield return $"Error: {typeHintTokens} cannot be used with {Quote(objectTypeTokens)}, because this structure needs type hints.";

        if (PythonStatics.OptionalTypes.TryGetValue(tokens, out var useOptional) && useOptional)
            yield return $"Error: {Quote(PythonStatics.OptionalTypes.Find(tokens))} has no effect with {typeHintTokens}, because it only changes type hints.";
    }

    /// <summary>
    /// Gets the problems caused by Rust options that have no effect when used together.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The error messages.</returns>
    private static IEnumerable<string> GetRustCombinationErrors(IReadOnlyList<string> tokens)
    {
        // If the frameworks are in conflict, there is no way to know what has no effect.
        if (!RustStatics.SerializationFrameworks.TryGetValue(tokens, out var serializationFramework)
            || serializationFramework is not RustSerializationFramework.Miniserde)
            yield break;

        foreach (var group in new[] { SharedStatics.DateDetection, SharedStatics.GuidDetection })
        {
            if (group.TryGetValue(tokens, out _) && group.Find(tokens) is { Count: > 0 } detectionTokens)
                yield return $"Error: {Quote(detectionTokens)} has no effect with {Quote(RustStatics.SerializationFrameworks.Find(tokens))}, because its dates and GUIDs are always strings.";
        }
    }

    /// <summary>
    /// Gets the problems caused by TypeScript options that have no effect when used together.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The error messages.</returns>
    private static IEnumerable<string> GetTypeScriptCombinationErrors(IReadOnlyList<string> tokens)
    {
        // If the structure is in conflict, there is no way to know what has no effect.
        if (!TypeScriptStatics.ObjectTypes.TryGetValue(tokens, out var objectType))
            yield break;

        var dateHandlingTokens = (TypeScriptStatics.ZodDateHandlings.TryGetValue(tokens, out _))
            ? TypeScriptStatics.ZodDateHandlings.Find(tokens)
            : [];

        if (objectType is TypeScriptObjectType.Zod)
        {
            if (dateHandlingTokens.Count is not 0 && SharedStatics.DateDetection.TryGetValue(tokens, out var detectDates) && !detectDates)
                yield return $"Error: {Quote(dateHandlingTokens)} has no effect with {Quote(SharedStatics.DateDetection.Find(tokens))}, because it only changes the dates that are detected.";

            yield break;
        }

        foreach (var group in new[] { SharedStatics.DateDetection, SharedStatics.GuidDetection })
        {
            if (group.TryGetValue(tokens, out _) && group.Find(tokens) is { Count: > 0 } detectionTokens)
                yield return $"Error: {Quote(detectionTokens)} has no effect on interfaces and type aliases, because their dates and GUIDs are always strings. It needs \"zod\".";
        }

        if (dateHandlingTokens.Count is not 0)
            yield return $"Error: {Quote(dateHandlingTokens)} has no effect on interfaces and type aliases, because it only changes Zod schemas. It needs \"zod\".";
    }

    /// <summary>
    /// Checks if the casing of the specified token matters.
    /// </summary>
    /// <param name="token">The token to check.</param>
    /// <returns><see langword="true"/> if the token is case-sensitive, <see langword="false"/> otherwise.</returns>
    private static bool IsCaseSensitive(string token)
        => SharedStatics.LanguageGroups.Values.Any(x => x.Any(y => y.IsCaseSensitive && y.Contains(token)));

    /// <summary>
    /// Gets the languages that accept the specified token.
    /// </summary>
    /// <param name="token">The token to search for.</param>
    /// <returns>The languages that accept the token, sorted by name.</returns>
    private static IReadOnlyList<Language> GetLanguagesThatAccept(string token)
    {
        return
        [
            .. SharedStatics.LanguageGroups
                .Where(x => x.Value.Any(y => y.Contains(token)))
                .Select(x => x.Key)
                .OrderBy(x => x.GetDisplayName(), StringComparer.Ordinal)
        ];
    }

    /// <summary>
    /// Creates the error message for a token that no language accepts.
    /// </summary>
    /// <param name="token">The unknown token.</param>
    /// <returns>The error message.</returns>
    private static string CreateUnknownTokenError(string token)
        => $"Error: unknown option \"{token}\".";

    /// <summary>
    /// Creates the error message for tokens that contradict each other.
    /// </summary>
    /// <param name="groupName">The name of the group the tokens belong to.</param>
    /// <param name="tokens">The conflicting tokens.</param>
    /// <returns>The error message.</returns>
    private static string CreateConflictError(string groupName, IReadOnlyList<string> tokens)
        => $"Error: conflicting options for \"{groupName}\": {Quote(tokens)}. Only one of them can be used.";

    /// <summary>
    /// Lists tokens within quotation marks.
    /// </summary>
    /// <param name="tokens">The tokens to list.</param>
    /// <returns>The quoted tokens.</returns>
    private static string Quote(IReadOnlyList<string> tokens)
        => string.Join(", ", tokens.Select(x => $"\"{x}\""));

    /// <summary>
    /// Parse the C# options.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The parsed C# options.</returns>
    private static Json2SharpCSharpOptions ParseCSharpOptions(IReadOnlyList<string> tokens)
    {
        return new()
        {
            TargetType = CSharpStatics.ObjectTypes.GetValue(tokens),
            AccessibilityLevel = CSharpStatics.AccessibilityLevels.GetValue(tokens),
            SerializationAttribute = CSharpStatics.SerializationAttributes.GetValue(tokens),
            SetterType = CSharpStatics.SetterTypes.GetValue(tokens),
            IsSealed = CSharpStatics.SealedTypes.GetValue(tokens),
            IsPropertyRequired = CSharpStatics.RequiredProperties.GetValue(tokens),
            AddImplicitUsings = CSharpStatics.ImplicitUsings.GetValue(tokens),
            Namespace = CSharpStatics.Namespace.GetValue(tokens),
            MergeIdenticalTypes = SharedStatics.TypeMerging.GetValue(tokens),
            DetectDictionaries = SharedStatics.DictionaryDetection.GetValue(tokens),
            DictionaryNames = SharedStatics.DictionaryNames.GetValue(tokens),
            DetectDates = SharedStatics.DateDetection.GetValue(tokens),
            DetectGuids = SharedStatics.GuidDetection.GetValue(tokens),
            DetectDurations = SharedStatics.DurationDetection.GetValue(tokens),
            IndentationCharacterAmount = SharedStatics.IndentationAmount.GetValue(tokens),
            IndentationPaddingCharacter = SharedStatics.IndentationCharacters.GetValue(tokens)
        };
    }

    /// <summary>
    /// Parse the Python options.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The parsed Python options.</returns>
    private static Json2SharpPythonOptions ParsePythonOptions(IReadOnlyList<string> tokens)
    {
        return new()
        {
            TargetType = PythonStatics.ObjectTypes.GetValue(tokens),
            AddTypeHints = PythonStatics.TypeHints.GetValue(tokens),
            UseOptional = PythonStatics.OptionalTypes.GetValue(tokens),
            MergeIdenticalTypes = SharedStatics.TypeMerging.GetValue(tokens),
            DetectDictionaries = SharedStatics.DictionaryDetection.GetValue(tokens),
            DictionaryNames = SharedStatics.DictionaryNames.GetValue(tokens),
            DetectDates = SharedStatics.DateDetection.GetValue(tokens),
            DetectGuids = SharedStatics.GuidDetection.GetValue(tokens),
            IndentationCharacterAmount = SharedStatics.IndentationAmount.GetValue(tokens),
            IndentationPaddingCharacter = SharedStatics.IndentationCharacters.GetValue(tokens)
        };
    }

    /// <summary>
    /// Parse the Java options.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The parsed Java options.</returns>
    private static Json2SharpJavaOptions ParseJavaOptions(IReadOnlyList<string> tokens)
    {
        return new()
        {
            UseRecord = JavaStatics.RecordTypes.GetValue(tokens),
            SerializationAnnotation = JavaStatics.SerializationAnnotations.GetValue(tokens),
            NullabilityAnnotation = JavaStatics.NullabilityAnnotations.GetValue(tokens),
            PackageName = JavaStatics.PackageName.GetValue(tokens),
            MergeIdenticalTypes = SharedStatics.TypeMerging.GetValue(tokens),
            DetectDictionaries = SharedStatics.DictionaryDetection.GetValue(tokens),
            DictionaryNames = SharedStatics.DictionaryNames.GetValue(tokens),
            DetectDates = SharedStatics.DateDetection.GetValue(tokens),
            DetectGuids = SharedStatics.GuidDetection.GetValue(tokens),
            DetectDurations = SharedStatics.DurationDetection.GetValue(tokens),
            IndentationCharacterAmount = SharedStatics.IndentationAmount.GetValue(tokens),
            IndentationPaddingCharacter = SharedStatics.IndentationCharacters.GetValue(tokens)
        };
    }

    /// <summary>
    /// Parse the Kotlin options.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The parsed Kotlin options.</returns>
    private static Json2SharpKotlinOptions ParseKotlinOptions(IReadOnlyList<string> tokens)
    {
        return new()
        {
            SerializationAnnotation = KotlinStatics.SerializationAnnotations.GetValue(tokens),
            KotlinxTypeHandling = KotlinStatics.KotlinxTypeHandlings.GetValue(tokens),
            PackageName = KotlinStatics.PackageName.GetValue(tokens),
            MergeIdenticalTypes = SharedStatics.TypeMerging.GetValue(tokens),
            DetectDictionaries = SharedStatics.DictionaryDetection.GetValue(tokens),
            DictionaryNames = SharedStatics.DictionaryNames.GetValue(tokens),
            DetectDates = SharedStatics.DateDetection.GetValue(tokens),
            DetectGuids = SharedStatics.GuidDetection.GetValue(tokens),
            DetectDurations = SharedStatics.DurationDetection.GetValue(tokens),
            IndentationCharacterAmount = SharedStatics.IndentationAmount.GetValue(tokens),
            IndentationPaddingCharacter = SharedStatics.IndentationCharacters.GetValue(tokens)
        };
    }

    /// <summary>
    /// Parse the Rust options.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The parsed Rust options.</returns>
    private static Json2SharpRustOptions ParseRustOptions(IReadOnlyList<string> tokens)
    {
        return new()
        {
            Visibility = RustStatics.Visibilities.GetValue(tokens),
            SerializationFramework = RustStatics.SerializationFrameworks.GetValue(tokens),
            Derives = RustStatics.Derives.GetValue(tokens),
            MergeIdenticalTypes = SharedStatics.TypeMerging.GetValue(tokens),
            DetectDictionaries = SharedStatics.DictionaryDetection.GetValue(tokens),
            DictionaryNames = SharedStatics.DictionaryNames.GetValue(tokens),
            DetectDates = SharedStatics.DateDetection.GetValue(tokens),
            DetectGuids = SharedStatics.GuidDetection.GetValue(tokens),
            IndentationCharacterAmount = SharedStatics.IndentationAmount.GetValue(tokens),
            IndentationPaddingCharacter = SharedStatics.IndentationCharacters.GetValue(tokens)
        };
    }

    /// <summary>
    /// Parse the TypeScript options.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The parsed TypeScript options.</returns>
    private static Json2SharpTypeScriptOptions ParseTypeScriptOptions(IReadOnlyList<string> tokens)
    {
        return new()
        {
            TargetType = TypeScriptStatics.ObjectTypes.GetValue(tokens),
            IsExported = TypeScriptStatics.Exports.GetValue(tokens),
            IsReadOnly = TypeScriptStatics.Mutabilities.GetValue(tokens),
            UseAny = TypeScriptStatics.UnknownTypes.GetValue(tokens),
            ZodDateHandling = TypeScriptStatics.ZodDateHandlings.GetValue(tokens),
            MergeIdenticalTypes = SharedStatics.TypeMerging.GetValue(tokens),
            DetectDictionaries = SharedStatics.DictionaryDetection.GetValue(tokens),
            DictionaryNames = SharedStatics.DictionaryNames.GetValue(tokens),
            DetectDates = SharedStatics.DateDetection.GetValue(tokens),
            DetectGuids = SharedStatics.GuidDetection.GetValue(tokens),
            IndentationCharacterAmount = SharedStatics.IndentationAmount.GetValue(tokens),
            IndentationPaddingCharacter = SharedStatics.IndentationCharacters.GetValue(tokens)
        };
    }

    /// <summary>
    /// Parse the Go options.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The parsed Go options.</returns>
    private static Json2SharpGoOptions ParseGoOptions(IReadOnlyList<string> tokens)
    {
        var indentationCharacter = GoStatics.IndentationCharacters.GetValue(tokens);

        // The default amount is meant for tabs. A single space is never what the user wants, so it has to be explicit.
        var indentationAmount = (indentationCharacter is IndentationCharacterType.Space)
            ? SharedStatics.IndentationAmount
            : GoStatics.IndentationAmount;

        return new()
        {
            StructTag = GoStatics.StructTags.GetValue(tokens),
            Visibility = GoStatics.Visibilities.GetValue(tokens),
            PackageName = GoStatics.PackageName.GetValue(tokens)!,
            MergeIdenticalTypes = SharedStatics.TypeMerging.GetValue(tokens),
            DetectDictionaries = SharedStatics.DictionaryDetection.GetValue(tokens),
            DictionaryNames = SharedStatics.DictionaryNames.GetValue(tokens),
            DetectDates = SharedStatics.DateDetection.GetValue(tokens),
            DetectGuids = SharedStatics.GuidDetection.GetValue(tokens),
            IndentationCharacterAmount = indentationAmount.GetValue(tokens),
            IndentationPaddingCharacter = indentationCharacter
        };
    }

    /// <summary>
    /// Parse the Dart options.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The parsed Dart options.</returns>
    private static Json2SharpDartOptions ParseDartOptions(IReadOnlyList<string> tokens)
    {
        var indentationCharacter = SharedStatics.IndentationCharacters.GetValue(tokens);

        // The default amount is meant for spaces. Two tabs are never what the user wants, so they have to be explicit.
        var indentationAmount = (indentationCharacter is IndentationCharacterType.Tab && SharedStatics.IndentationAmount.Find(tokens).Count is 0)
            ? 1
            : DartStatics.IndentationAmount.GetValue(tokens);

        return new()
        {
            SerializationLibrary = DartStatics.SerializationLibraries.GetValue(tokens),
            FreezedClassStyle = DartStatics.FreezedClassStyles.GetValue(tokens),
            IsMutable = DartStatics.Mutabilities.GetValue(tokens),
            MergeIdenticalTypes = SharedStatics.TypeMerging.GetValue(tokens),
            DetectDictionaries = SharedStatics.DictionaryDetection.GetValue(tokens),
            DictionaryNames = SharedStatics.DictionaryNames.GetValue(tokens),
            DetectDates = SharedStatics.DateDetection.GetValue(tokens),
            IndentationCharacterAmount = indentationAmount,
            IndentationPaddingCharacter = indentationCharacter
        };
    }

    /// <summary>
    /// Parse the JavaScript options.
    /// </summary>
    /// <param name="tokens">The command-line configuration options.</param>
    /// <returns>The parsed JavaScript options.</returns>
    private static Json2SharpJavaScriptOptions ParseJavaScriptOptions(IReadOnlyList<string> tokens)
    {
        return new()
        {
            TargetType = JavaScriptStatics.ObjectTypes.GetValue(tokens),
            JsDocLayout = JavaScriptStatics.JsDocLayouts.GetValue(tokens),
            IsExported = JavaScriptStatics.Exports.GetValue(tokens),
            IsReadOnly = JavaScriptStatics.Mutabilities.GetValue(tokens),
            UseAny = JavaScriptStatics.UnknownTypes.GetValue(tokens),
            ZodDateHandling = JavaScriptStatics.ZodDateHandlings.GetValue(tokens),
            MergeIdenticalTypes = SharedStatics.TypeMerging.GetValue(tokens),
            DetectDictionaries = SharedStatics.DictionaryDetection.GetValue(tokens),
            DictionaryNames = SharedStatics.DictionaryNames.GetValue(tokens),
            DetectDates = SharedStatics.DateDetection.GetValue(tokens),
            DetectGuids = SharedStatics.GuidDetection.GetValue(tokens),
            IndentationCharacterAmount = SharedStatics.IndentationAmount.GetValue(tokens),
            IndentationPaddingCharacter = SharedStatics.IndentationCharacters.GetValue(tokens)
        };
    }
}
