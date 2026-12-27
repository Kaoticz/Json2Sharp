using Json2SharpApp.Handlers;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;
using Json2SharpLib.Models.LanguageOptions.Abstractions;

namespace Json2SharpTests.CliTests;

public sealed class ConfigHandlerTests
{
    [Fact]
    public void DefaultOptions()
    {
        var result = ConfigHandler.Handle([], out var options, out var errors);

        Assert.True(result);
        Assert.Empty(errors);
        Assert.NotNull(options);
        Assert.Equal(Language.CSharp, options.TargetLanguage);
        Assert.Equal(CSharpObjectType.Record, options.CSharpOptions.TargetType);
        Assert.Equal(4, options.CSharpOptions.IndentationCharacterAmount);
        Assert.Equal(IndentationCharacterType.Space, options.CSharpOptions.IndentationPaddingCharacter);
    }

    [Theory]
    [InlineData("cs", Language.CSharp)]
    [InlineData("csharp", Language.CSharp)]
    [InlineData("py", Language.Python)]
    [InlineData("python", Language.Python)]
    [InlineData("java", Language.Java)]
    [InlineData("kt", Language.Kotlin)]
    [InlineData("kotlin", Language.Kotlin)]
    [InlineData("rs", Language.Rust)]
    [InlineData("rust", Language.Rust)]
    [InlineData("ts", Language.TypeScript)]
    [InlineData("typescript", Language.TypeScript)]
    [InlineData("go", Language.Go)]
    [InlineData("golang", Language.Go)]
    [InlineData("dart", Language.Dart)]
    [InlineData("js", Language.JavaScript)]
    [InlineData("JavaScript", Language.JavaScript)]
    public void LanguageParsing(string langArg, Language expectedLanguage)
    {
        var result = ConfigHandler.Handle([langArg], out var options, out _);

        Assert.True(result);
        Assert.NotNull(options);
        Assert.Equal(expectedLanguage, options.TargetLanguage);
    }

    [Theory]
    [InlineData("class", CSharpObjectType.Class)]
    [InlineData("struct", CSharpObjectType.Struct)]
    [InlineData("record", CSharpObjectType.Record)]
    public void CSharpObjectTypeParsing(string typeArg, CSharpObjectType expectedType)
    {
        var result = ConfigHandler.Handle([typeArg], out var options, out _);

        Assert.True(result);
        Assert.NotNull(options);
        Assert.Equal(expectedType, options.CSharpOptions.TargetType);
    }

    [Theory]
    [InlineData("ind:2", 2)]
    [InlineData("ind:8", 8)]
    [InlineData("ind:16", 16)]
    public void IndentationAmountParsing(string indArg, int expectedAmount)
    {
        var result = ConfigHandler.Handle([indArg], out var options, out _);

        Assert.True(result);
        Assert.NotNull(options);
        Assert.Equal(expectedAmount, options.CSharpOptions.IndentationCharacterAmount);
    }

    [Fact]
    public void TabIndentationParsing()
    {
        var result = ConfigHandler.Handle(["tab"], out var options, out _);

        Assert.True(result);
        Assert.NotNull(options);
        Assert.Equal(IndentationCharacterType.Tab, options.CSharpOptions.IndentationPaddingCharacter);
    }

    [Theory]
    [InlineData("py pyd", PythonObjectType.Pydantic)]
    [InlineData("py class", PythonObjectType.Class)]
    [InlineData("py", PythonObjectType.DataClass)]
    public void PythonObjectTypeParsing(string args, PythonObjectType expectedType)
    {
        var result = ConfigHandler.Handle(args.Split(' '), out var options, out _);

        Assert.True(result);
        Assert.NotNull(options);
        Assert.Equal(expectedType, options.PythonOptions.TargetType);
    }

    [Theory]
    [InlineData("java class", false)]
    [InlineData("java", true)]
    public void JavaUseRecordParsing(string args, bool expectedUseRecord)
    {
        var result = ConfigHandler.Handle(args.Split(' '), out var options, out _);

        Assert.True(result);
        Assert.NotNull(options);
        Assert.Equal(expectedUseRecord, options.JavaOptions.UseRecord);
    }

    [Theory]
    [InlineData("rust", RustVisibility.Public)]
    [InlineData("rust pub", RustVisibility.Public)]
    [InlineData("rust crate", RustVisibility.Crate)]
    [InlineData("rust private", RustVisibility.Private)]
    public void RustVisibilityParsing(string args, RustVisibility expectedVisibility)
    {
        var result = ConfigHandler.Handle(args.Split(' '), out var options, out _);

        Assert.True(result);
        Assert.NotNull(options);
        Assert.Equal(expectedVisibility, options.RustOptions.Visibility);
    }

    [Theory]
    [InlineData("rust", RustSerializationFramework.Serde)]
    [InlineData("rust serde", RustSerializationFramework.Serde)]
    [InlineData("rust miniserde", RustSerializationFramework.Miniserde)]
    [InlineData("rust noann", RustSerializationFramework.None)]
    [InlineData("rust noannotation", RustSerializationFramework.None)]
    public void RustSerializationFrameworkParsing(string args, RustSerializationFramework expectedFramework)
        => Assert.Equal(expectedFramework, ParseValid(args).RustOptions.SerializationFramework);

    [Theory]
    [InlineData("rust", RustDerives.Debug | RustDerives.Clone | RustDerives.PartialEq)]
    [InlineData("rust derive:", RustDerives.None)]
    [InlineData("rust derive:eq", RustDerives.Eq)]
    [InlineData("rust derive:hash,,hash,", RustDerives.Hash)]
    [InlineData(
        "rust derive:debug,clone,partialeq,eq,hash,default",
        RustDerives.Debug | RustDerives.Clone | RustDerives.PartialEq | RustDerives.Eq | RustDerives.Hash | RustDerives.Default
    )]
    public void RustDerivesParsing(string args, RustDerives expectedDerives)
    {
        var result = ConfigHandler.Handle(args.Split(' '), out var options, out _);

        Assert.True(result);
        Assert.NotNull(options);
        Assert.Equal(expectedDerives, options.RustOptions.Derives);
    }

    [Theory]
    [InlineData("copy")]
    [InlineData("serialize")]
    [InlineData("deserialize")]
    public void RustUnknownDeriveParsing(string traitName)
    {
        var result = ConfigHandler.Handle(["rust", $"derive:debug,{traitName}"], out var options, out var errors);

        Assert.False(result);
        Assert.Null(options);

        var error = Assert.Single(errors);
        Assert.Contains($"\"{traitName}\"", error);

        foreach (var validName in new[] { "debug", "clone", "partialeq", "eq", "hash", "default" })
            Assert.Contains(validName, error);
    }

    [Fact]
    public void RustIndentationParsing()
    {
        var result = ConfigHandler.Handle(["rust", "ind:1", "tab"], out var options, out _);

        Assert.True(result);
        Assert.NotNull(options);
        Assert.Equal(1, options.RustOptions.IndentationCharacterAmount);
        Assert.Equal(IndentationCharacterType.Tab, options.RustOptions.IndentationPaddingCharacter);
    }

    [Theory]
    [InlineData("record", CSharpObjectType.Record)]
    [InlineData("class", CSharpObjectType.Class)]
    [InlineData("struct", CSharpObjectType.Struct)]
    [InlineData("public", CSharpAccessibilityLevel.Public)]
    [InlineData("internal", CSharpAccessibilityLevel.Internal)]
    [InlineData("stj", CSharpSerializationAttribute.SystemTextJson)]
    [InlineData("systemtextjson", CSharpSerializationAttribute.SystemTextJson)]
    [InlineData("ntj", CSharpSerializationAttribute.NewtonsoftJson)]
    [InlineData("newtonsoft", CSharpSerializationAttribute.NewtonsoftJson)]
    [InlineData("newtonsoftjson", CSharpSerializationAttribute.NewtonsoftJson)]
    [InlineData("noatt", CSharpSerializationAttribute.NoAttribute)]
    [InlineData("noattribute", CSharpSerializationAttribute.NoAttribute)]
    [InlineData("init", CSharpSetterType.Init)]
    [InlineData("set", CSharpSetterType.Set)]
    public void CSharpTokenParsing(string token, object expected)
    {
        var options = ParseValid($"cs {token}").CSharpOptions;

        Assert.Contains(expected, new object[] { options.TargetType, options.AccessibilityLevel, options.SerializationAttribute, options.SetterType });
    }

    [Theory]
    [InlineData("cs required", true, true)]
    [InlineData("cs class notrequired", false, true)]
    [InlineData("cs sealed", true, true)]
    [InlineData("cs notsealed", true, false)]
    public void CSharpFlagParsing(string args, bool expectedRequired, bool expectedSealed)
    {
        var options = ParseValid(args).CSharpOptions;

        Assert.Equal((expectedRequired, expectedSealed), (options.IsPropertyRequired, options.IsSealed));
    }

    [Theory]
    [InlineData("jackson", JavaSerializationAnnotation.Jackson)]
    [InlineData("gson", JavaSerializationAnnotation.Gson)]
    [InlineData("moshi", JavaSerializationAnnotation.Moshi)]
    [InlineData("noann", JavaSerializationAnnotation.NoAnnotation)]
    [InlineData("noannotation", JavaSerializationAnnotation.NoAnnotation)]
    [InlineData("nonull", JavaNullabilityAnnotation.NoAnnotation)]
    [InlineData("nonullability", JavaNullabilityAnnotation.NoAnnotation)]
    [InlineData("jakarta", JavaNullabilityAnnotation.Jakarta)]
    [InlineData("jspecify", JavaNullabilityAnnotation.JSpecify)]
    [InlineData("jetbrains", JavaNullabilityAnnotation.JetBrains)]
    [InlineData("lombok", JavaNullabilityAnnotation.Lombok)]
    [InlineData("findbugs", JavaNullabilityAnnotation.FindBugs)]
    [InlineData("record", true)]
    [InlineData("class", false)]
    public void JavaTokenParsing(string token, object expected)
    {
        var options = ParseValid($"java {token}").JavaOptions;

        Assert.Contains(expected, new object[] { options.SerializationAnnotation, options.NullabilityAnnotation, options.UseRecord });
    }

    [Theory]
    [InlineData("kotlinx", KotlinSerializationAnnotation.Kotlinx)]
    [InlineData("jackson", KotlinSerializationAnnotation.Jackson)]
    [InlineData("gson", KotlinSerializationAnnotation.Gson)]
    [InlineData("moshi", KotlinSerializationAnnotation.Moshi)]
    [InlineData("noann", KotlinSerializationAnnotation.NoAnnotation)]
    [InlineData("noannotation", KotlinSerializationAnnotation.NoAnnotation)]
    public void KotlinTokenParsing(string token, KotlinSerializationAnnotation expected)
        => Assert.Equal(expected, ParseValid($"kt {token}").KotlinOptions.SerializationAnnotation);

    [Theory]
    [InlineData("kt", KotlinxTypeHandling.Contextual)]
    [InlineData("kt contextual", KotlinxTypeHandling.Contextual)]
    [InlineData("kt builtin", KotlinxTypeHandling.BuiltIn)]
    [InlineData("kt kotlinx contextual", KotlinxTypeHandling.Contextual)]
    [InlineData("kt BuiltIn kotlinx", KotlinxTypeHandling.BuiltIn)]
    public void KotlinxTypeHandlingParsing(string args, KotlinxTypeHandling expected)
    {
        var options = ParseValid(args).KotlinOptions;

        Assert.Equal((KotlinSerializationAnnotation.Kotlinx, expected), (options.SerializationAnnotation, options.KotlinxTypeHandling));
    }

    [Theory]
    [InlineData("dc", PythonObjectType.DataClass, true, false)]
    [InlineData("dataclass", PythonObjectType.DataClass, true, false)]
    [InlineData("pyd", PythonObjectType.Pydantic, true, false)]
    [InlineData("pydantic", PythonObjectType.Pydantic, true, false)]
    [InlineData("class", PythonObjectType.Class, true, false)]
    [InlineData("nopt", PythonObjectType.DataClass, true, false)]
    [InlineData("nooptional", PythonObjectType.DataClass, true, false)]
    [InlineData("opt", PythonObjectType.DataClass, true, true)]
    [InlineData("optional", PythonObjectType.DataClass, true, true)]
    [InlineData("th", PythonObjectType.DataClass, true, false)]
    [InlineData("typehints", PythonObjectType.DataClass, true, false)]
    [InlineData("nth", PythonObjectType.DataClass, false, false)]
    [InlineData("notypehints", PythonObjectType.DataClass, false, false)]
    public void PythonTokenParsing(string token, PythonObjectType expectedType, bool expectedTypeHints, bool expectedOptional)
    {
        var options = ParseValid($"py {token}").PythonOptions;

        Assert.Equal((expectedType, expectedTypeHints, expectedOptional), (options.TargetType, options.AddTypeHints, options.UseOptional));
    }

    [Theory]
    [InlineData("ts", ZodDateHandling.IsoDate, true, true)]
    [InlineData("ts zod", ZodDateHandling.IsoDate, true, true)]
    [InlineData("ts zod isodate date guid", ZodDateHandling.IsoDate, true, true)]
    [InlineData("ts zod JsDate date", ZodDateHandling.JsDate, true, true)]
    [InlineData("ts zod jsdate noguid", ZodDateHandling.JsDate, true, false)]
    [InlineData("ts zod nodate noguid", ZodDateHandling.IsoDate, false, false)]
    public void ZodTextParsing(string args, ZodDateHandling expectedHandling, bool expectedDates, bool expectedGuids)
    {
        var options = ParseValid(args).TypeScriptOptions;

        Assert.Equal((expectedHandling, expectedDates, expectedGuids), (options.ZodDateHandling, options.DetectDates, options.DetectGuids));
    }

    [Theory]
    [InlineData("ts", TypeScriptObjectType.Interface, true, false, false)]
    [InlineData("ts interface export mutable unknown", TypeScriptObjectType.Interface, true, false, false)]
    [InlineData("typescript Type", TypeScriptObjectType.TypeAlias, true, false, false)]
    [InlineData("ts zod", TypeScriptObjectType.Zod, true, false, false)]
    [InlineData("ts zod readonly any noexport", TypeScriptObjectType.Zod, false, true, true)]
    [InlineData("ts noexport", TypeScriptObjectType.Interface, false, false, false)]
    [InlineData("ts readonly", TypeScriptObjectType.Interface, true, true, false)]
    [InlineData("ts any", TypeScriptObjectType.Interface, true, false, true)]
    [InlineData("ts type any readonly noexport", TypeScriptObjectType.TypeAlias, false, true, true)]
    public void TypeScriptTokenParsing(string args, TypeScriptObjectType expectedType, bool expectedExport, bool expectedReadOnly, bool expectedAny)
    {
        var options = ParseValid(args).TypeScriptOptions;

        Assert.Equal((expectedType, expectedExport, expectedReadOnly, expectedAny), (options.TargetType, options.IsExported, options.IsReadOnly, options.UseAny));
    }

    [Theory]
    [InlineData("js", true, ZodDateHandling.IsoDate, false, true, true)]
    [InlineData("js jsdoc export", true, ZodDateHandling.IsoDate, false, true, true)]
    [InlineData("js jsdoc property noexport", false, ZodDateHandling.IsoDate, false, true, true)]
    [InlineData("js noexport readonly", false, ZodDateHandling.IsoDate, true, true, true)]
    [InlineData("js zod", true, ZodDateHandling.IsoDate, false, true, true)]
    [InlineData("js zod export isodate mutable date guid", true, ZodDateHandling.IsoDate, false, true, true)]
    [InlineData("js Zod NoExport", false, ZodDateHandling.IsoDate, false, true, true)]
    [InlineData("js zod jsdate noguid readonly", true, ZodDateHandling.JsDate, true, true, false)]
    [InlineData("js zod nodate", true, ZodDateHandling.IsoDate, false, false, true)]
    public void JavaScriptExportAndZodTokenParsing(string args, bool expectedExport, ZodDateHandling expectedHandling, bool expectedReadOnly, bool expectedDates, bool expectedGuids)
    {
        var options = ParseValid(args).JavaScriptOptions;

        Assert.Equal((args.Contains("zod", StringComparison.OrdinalIgnoreCase)) ? JavaScriptObjectType.Zod : JavaScriptObjectType.JsDoc, options.TargetType);
        Assert.Equal(
            (expectedExport, expectedHandling, expectedReadOnly, expectedDates, expectedGuids),
            (options.IsExported, options.ZodDateHandling, options.IsReadOnly, options.DetectDates, options.DetectGuids)
        );
    }

    [Theory]
    [InlineData("js", JavaScriptObjectType.JsDoc, JsDocLayout.Inline, false, false)]
    [InlineData("js jsdoc inline mutable unknown", JavaScriptObjectType.JsDoc, JsDocLayout.Inline, false, false)]
    [InlineData("javascript Property", JavaScriptObjectType.JsDoc, JsDocLayout.Property, false, false)]
    [InlineData("js property mutable any", JavaScriptObjectType.JsDoc, JsDocLayout.Property, false, true)]
    [InlineData("js readonly", JavaScriptObjectType.JsDoc, JsDocLayout.Inline, true, false)]
    [InlineData("js inline readonly any", JavaScriptObjectType.JsDoc, JsDocLayout.Inline, true, true)]
    [InlineData("js zod any readonly", JavaScriptObjectType.Zod, JsDocLayout.Inline, true, true)]
    public void JavaScriptTokenParsing(string args, JavaScriptObjectType expectedType, JsDocLayout expectedLayout, bool expectedReadOnly, bool expectedAny)
    {
        var options = ParseValid(args).JavaScriptOptions;

        Assert.Equal((expectedType, expectedLayout, expectedReadOnly, expectedAny), (options.TargetType, options.JsDocLayout, options.IsReadOnly, options.UseAny));
    }

    [Theory]
    [InlineData("cs")]
    [InlineData("java")]
    [InlineData("js")]
    [InlineData("kt")]
    [InlineData("py")]
    [InlineData("rs")]
    [InlineData("ts")]
    public void SharedTokenParsing(string language)
    {
        Assert.Equal((4, IndentationCharacterType.Space), GetIndentation(ParseValid(language)));
        Assert.Equal((4, IndentationCharacterType.Space), GetIndentation(ParseValid($"{language} space")));
        Assert.Equal((4, IndentationCharacterType.Tab), GetIndentation(ParseValid($"{language} tab")));
        Assert.Equal((0, IndentationCharacterType.Space), GetIndentation(ParseValid($"{language} ind:0")));
        Assert.Equal((2, IndentationCharacterType.Tab), GetIndentation(ParseValid($"TAB {language} IND:2")));
    }

    [Theory]
    [InlineData("go", GoStructTag.Json, GoVisibility.Exported, "main")]
    [InlineData("go json exported package:main", GoStructTag.Json, GoVisibility.Exported, "main")]
    [InlineData("go noann", GoStructTag.None, GoVisibility.Exported, "main")]
    [InlineData("go NoAnnotation", GoStructTag.None, GoVisibility.Exported, "main")]
    [InlineData("go unexported", GoStructTag.Json, GoVisibility.Unexported, "main")]
    [InlineData("go package:models", GoStructTag.Json, GoVisibility.Exported, "models")]
    [InlineData("go noann UNEXPORTED PACKAGE:myModels", GoStructTag.None, GoVisibility.Unexported, "myModels")]
    // Repeated names and names that are not keywords
    [InlineData("go package:Models Package:Models", GoStructTag.Json, GoVisibility.Exported, "Models")]
    [InlineData("go package:日本_2", GoStructTag.Json, GoVisibility.Exported, "日本_2")]
    [InlineData("go package:Type", GoStructTag.Json, GoVisibility.Exported, "Type")]
    public void GoTokenParsing(string args, GoStructTag expectedTag, GoVisibility expectedVisibility, string expectedPackage)
    {
        var options = ParseValid(args).GoOptions;
        Assert.Equal((expectedTag, expectedVisibility, expectedPackage), (options.StructTag, options.Visibility, options.PackageName));
    }

    [Theory]
    [InlineData("go package:", "Error: \"package:\" has no name.")]
    [InlineData("go Package:", "Error: \"Package:\" has no name.")]
    [InlineData("go package:my-models", "Error: \"my-models\" is not a valid package name in Go.")]
    [InlineData("go package:1a", "Error: \"1a\" is not a valid package name in Go.")]
    [InlineData("go package:_", "Error: \"_\" is not a valid package name in Go.")]
    [InlineData("go package:type", "Error: \"type\" is not a valid package name in Go.")]
    [InlineData("go package:a.b package:a", "Error: \"a.b\" is not a valid package name in Go.")]
    public void GoInvalidPackageName(string args, string expectedError)
        => Assert.StartsWith(expectedError, Assert.Single(ParseInvalid(args)));

    [Fact]
    public void GoPackageNameWithoutLanguage()
    {
        Assert.Contains(ParseInvalid("cs go package:a-b"), x => x.StartsWith("Error: \"a-b\" is not a valid package name", StringComparison.Ordinal));
        Assert.Contains("Error: the option \"package:a\" is not valid for C#. It is only valid for: Go, Java, Kotlin.", ParseInvalid("package:a"));
    }

    [Theory]
    [InlineData("cs", false, null)]
    [InlineData("nousings", false, null)]
    [InlineData("UsIngs", true, null)]
    [InlineData("namespace:App", false, "App")]
    [InlineData("cs class usings NAMESPACE:my.App_2.Models", true, "my.App_2.Models")]
    [InlineData("namespace:App.Models Namespace:App.Models", false, "App.Models")]
    public void CSharpUsingsAndNamespaceParsing(string args, bool expectedUsings, string? expectedNamespace)
    {
        var options = ParseValid(args).CSharpOptions;
        Assert.Equal((expectedUsings, expectedNamespace), (options.AddImplicitUsings, options.Namespace));
    }

    [Theory]
    [InlineData("namespace:", "Error: \"namespace:\" has no name. It must have the name of a namespace, such as \"namespace:models\".")]
    [InlineData("namespace:App..Models", "Error: \"App..Models\" is not a valid namespace in C#.")]
    [InlineData("namespace:App.class", "Error: \"App.class\" is not a valid namespace in C#.")]
    [InlineData("namespace:App.Guid namespace:App", "Error: \"App.Guid\" is not a valid namespace in C#. \"Guid\" would hide a name used by the generated code.")]
    public void CSharpInvalidNamespace(string args, string expectedError)
        => Assert.StartsWith(expectedError, Assert.Single(ParseInvalid(args)));

    [Fact]
    public void CSharpNamespaceWithSeveralLanguages()
    {
        Assert.Contains(ParseInvalid("cs go namespace:a-b"), x => x.StartsWith("Error: \"a-b\" is not a valid namespace", StringComparison.Ordinal));
        Assert.Single(ParseInvalid("cs go namespace:a.b usings"));
    }

    [Theory]
    [InlineData("java", null)]
    [InlineData("java class package:models", "models")]
    [InlineData("java PACKAGE:com.example.My_App Package:com.example.My_App", "com.example.My_App")]
    [InlineData("kt", null)]
    [InlineData("kt jackson package:com.example.data", "com.example.data")]
    [InlineData("kt PACKAGE:com.example.My_App Package:com.example.My_App", "com.example.My_App")]
    public void JvmPackageNameParsing(string args, string? expectedName)
    {
        var options = ParseValid(args);
        Assert.Equal(expectedName, (options.TargetLanguage is Language.Java) ? options.JavaOptions.PackageName : options.KotlinOptions.PackageName);
    }

    [Theory]
    [InlineData("java package:", "Error: \"package:\" has no name.")]
    [InlineData("java package:a..b", "Error: \"a..b\" is not a valid package name in Java.")]
    [InlineData("java package:a.class package:a", "Error: \"a.class\" is not a valid package name in Java.")]
    [InlineData("kt package:", "Error: \"package:\" has no name.")]
    [InlineData("kt package:a-b", "Error: \"a-b\" is not a valid package name in Kotlin.")]
    [InlineData("kt package:a.fun", "Error: \"a.fun\" is not a valid package name in Kotlin.")]
    public void JvmInvalidPackageName(string args, string expectedError)
        => Assert.StartsWith(expectedError, Assert.Single(ParseInvalid(args)));

    [Theory]
    // Valid in at least one of the languages that accept it
    [InlineData("go java package:a.b")]
    [InlineData("java kt package:a.fun")]
    [InlineData("go kt package:string package:a")]
    [InlineData("cs py package:a.b namespace:a.b")]
    // Not valid in any of them
    [InlineData("go java package:a-b", "Error: \"a-b\" is not a valid package name in Go.")]
    [InlineData("kt java package:a..b", "Error: \"a..b\" is not a valid package name in Java.")]
    [InlineData("kt cs package:a-b namespace:c-d", "Error: \"a-b\" is not a valid package name in Kotlin.", "Error: \"c-d\" is not a valid namespace in C#.")]
    [InlineData("kt java package:", "Error: \"package:\" has no name.")]
    public void NamesWithSeveralLanguages(string args, params string[] expectedErrors)
    {
        var errors = ParseInvalid(args);

        Assert.StartsWith("Error: conflicting options for \"Language\"", errors[0]);
        Assert.Equal(expectedErrors.Length, errors.Count - 1);
        Assert.All(expectedErrors.Zip(errors.Skip(1)), x => Assert.StartsWith(x.First, x.Second));
    }

    [Theory]
    [InlineData("java", "  Package name: package: followed by the name of the package, case-sensitive (default: no package)")]
    [InlineData("kt", "  Package name: package: followed by the name of the package, case-sensitive (default: no package)")]
    [InlineData("cs", "  Namespace: namespace: followed by the name of the namespace, case-sensitive (default: no namespace)")]
    public void NameDescription(string language, string expectedDescription)
        => Assert.Contains(expectedDescription, ParseInvalid($"{language} bogus"));

    [Theory]
    [InlineData("go", 1, IndentationCharacterType.Tab)]
    [InlineData("go tab", 1, IndentationCharacterType.Tab)]
    [InlineData("go ind:2", 2, IndentationCharacterType.Tab)]
    [InlineData("go ind:0", 0, IndentationCharacterType.Tab)]
    [InlineData("go space", 4, IndentationCharacterType.Space)]
    [InlineData("golang IND:1 Space", 1, IndentationCharacterType.Space)]
    public void GoIndentationParsing(string args, int expectedAmount, IndentationCharacterType expectedCharacter)
        => Assert.Equal((expectedAmount, expectedCharacter), GetIndentation(ParseValid(args)));

    [Fact]
    public void GoValidOptionsAreListed()
    {
        var errors = ParseInvalid("go bogus");

        Assert.Contains("  Language: cs, csharp (default); dart; go, golang; java; js, javascript; kt, kotlin; py, python; rs, rust; ts, typescript", errors);
        Assert.Contains("  Tags: json (default); noann, noannotation", errors);
        Assert.Contains("  Visibility: exported (default); unexported", errors);
        Assert.Contains("  Package name: package: followed by the name of the package, case-sensitive (default: package:main)", errors);
        Assert.Contains("  Indentation character: tab (default); space", errors);
        Assert.Contains("  Indentation amount: ind: followed by a number from 0 to 16 (default: ind:1 with tabs, ind:4 with spaces)", errors);
        Assert.DoesNotContain(errors, x => x.Contains("duration", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("dart", DartSerializationLibrary.JsonSerializable)]
    [InlineData("dart jsonserializable", DartSerializationLibrary.JsonSerializable)]
    [InlineData("dart Json_Serializable", DartSerializationLibrary.JsonSerializable)]
    [InlineData("dart convert", DartSerializationLibrary.DartConvert)]
    [InlineData("dart dartconvert mutable", DartSerializationLibrary.DartConvert)]
    [InlineData("dart freezed", DartSerializationLibrary.Freezed)]
    [InlineData("dart dartmappable", DartSerializationLibrary.DartMappable)]
    [InlineData("dart Dart_Mappable", DartSerializationLibrary.DartMappable)]
    [InlineData("dart noann", DartSerializationLibrary.None)]
    [InlineData("dart noannotation", DartSerializationLibrary.None)]
    public void DartSerializationLibraryParsing(string args, DartSerializationLibrary expectedLibrary)
        => Assert.Equal(expectedLibrary, ParseValid(args).DartOptions.SerializationLibrary);

    [Theory]
    [InlineData("dart freezed", DartFreezedClassStyle.PrimaryConstructor)]
    [InlineData("dart freezed primary", DartFreezedClassStyle.PrimaryConstructor)]
    [InlineData("dart Factory freezed", DartFreezedClassStyle.FactoryConstructor)]
    public void DartFreezedClassStyleParsing(string args, DartFreezedClassStyle expectedStyle)
        => Assert.Equal((DartSerializationLibrary.Freezed, expectedStyle), (ParseValid(args).DartOptions.SerializationLibrary, ParseValid(args).DartOptions.FreezedClassStyle));

    [Theory]
    [InlineData("dart", false, true)]
    [InlineData("dart final date", false, true)]
    [InlineData("dart Mutable NoDate", true, false)]
    public void DartTokenParsing(string args, bool expectedMutable, bool expectedDates)
    {
        var options = ParseValid(args).DartOptions;
        Assert.Equal((expectedMutable, expectedDates), (options.IsMutable, options.DetectDates));
    }

    [Theory]
    [InlineData("dart", 2, IndentationCharacterType.Space)]
    [InlineData("dart space", 2, IndentationCharacterType.Space)]
    [InlineData("dart ind:4", 4, IndentationCharacterType.Space)]
    [InlineData("dart ind:0", 0, IndentationCharacterType.Space)]
    [InlineData("dart tab", 1, IndentationCharacterType.Tab)]
    [InlineData("TAB dart IND:2", 2, IndentationCharacterType.Tab)]
    public void DartIndentationParsing(string args, int expectedAmount, IndentationCharacterType expectedCharacter)
        => Assert.Equal((expectedAmount, expectedCharacter), GetIndentation(ParseValid(args)));

    [Fact]
    public void DartValidOptionsAreListed()
    {
        var errors = ParseInvalid("dart bogus");

        Assert.Contains("  Serialization: jsonserializable, json_serializable (default); convert, dartconvert; freezed; dartmappable, dart_mappable; noann, noannotation", errors);
        Assert.Contains("  Class style of freezed: primary (default); factory", errors);
        Assert.Contains("  Mutability: final (default); mutable", errors);
        Assert.Contains("  Indentation character: space (default); tab", errors);
        Assert.Contains("  Indentation amount: ind: followed by a number from 0 to 16 (default: ind:2 with spaces, ind:1 with tabs)", errors);
        Assert.DoesNotContain(errors, x => x.Contains("duration", StringComparison.OrdinalIgnoreCase) || x.Contains("GUID", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("cs")]
    [InlineData("java")]
    [InlineData("kt")]
    [InlineData("py")]
    [InlineData("rs")]
    [InlineData("ts")]
    [InlineData("go")]
    [InlineData("dart")]
    [InlineData("js")]
    public void TypeMergingParsing(string language)
    {
        Assert.False(GetOptions(ParseValid(language)).MergeIdenticalTypes);
        Assert.False(GetOptions(ParseValid($"{language} nomerge")).MergeIdenticalTypes);
        Assert.True(GetOptions(ParseValid($"{language} Merge")).MergeIdenticalTypes);
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("dict", true)]
    [InlineData("NoDict", false)]
    [InlineData("dict:users", true, "users")]
    [InlineData("nodict DICT:users,Orders", false, "users", "Orders")]
    [InlineData("dict:users dict:Users", true, "users", "Users")]
    [InlineData("dict:a,b dict:b,,c dict:a,b", true, "a", "b", "c")]
    [InlineData("dict:ind:2", true, "ind:2")]
    public void DictionaryParsing(string args, bool expectedDetection, params string[] expectedNames)
    {
        foreach (var language in new[] { "cs", "java", "kt", "py", "rs", "ts", "dart", "js" })
        {
            var options = GetOptions(ParseValid($"{language} {args}".TrimEnd()));

            Assert.Equal(expectedDetection, options.DetectDictionaries);
            Assert.Equal(expectedNames, options.DictionaryNames);
        }
    }

    [Theory]
    [InlineData("dict:")]
    [InlineData("DICT:")]
    [InlineData("dict:,")]
    [InlineData("dict:a dict:")]
    [InlineData("cs java dict:")]
    public void DictionaryWithoutNames(string args)
        => Assert.Single(ParseInvalid(args), x => x.Contains("has no names", StringComparison.Ordinal));

    [Theory]
    [InlineData("", true, true, true)]
    [InlineData("date guid duration", true, true, true)]
    [InlineData("nodate", false, true, true)]
    [InlineData("noguid", true, false, true)]
    [InlineData("noduration", true, true, false)]
    [InlineData("NoDate NOGUID noduration", false, false, false)]
    public void TextDetectionParsing(string args, bool expectedDates, bool expectedGuids, bool expectedDurations)
    {
        var tokens = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var csharp = ParseValid(string.Join(' ', tokens.Append("cs"))).CSharpOptions;
        var java = ParseValid(string.Join(' ', tokens.Append("java"))).JavaOptions;
        var kotlin = ParseValid(string.Join(' ', tokens.Append("kt"))).KotlinOptions;

        Assert.Equal((expectedDates, expectedGuids, expectedDurations), (csharp.DetectDates, csharp.DetectGuids, csharp.DetectDurations));
        Assert.Equal((expectedDates, expectedGuids, expectedDurations), (java.DetectDates, java.DetectGuids, java.DetectDurations));
        Assert.Equal((expectedDates, expectedGuids, expectedDurations), (kotlin.DetectDates, kotlin.DetectGuids, kotlin.DetectDurations));

        // These languages don't have durations.
        var sharedTokens = tokens.Where(x => !x.EndsWith("duration", StringComparison.Ordinal)).ToArray();
        var python = ParseValid(string.Join(' ', sharedTokens.Append("py"))).PythonOptions;
        var rust = ParseValid(string.Join(' ', sharedTokens.Append("rs"))).RustOptions;

        Assert.Equal((expectedDates, expectedGuids), (python.DetectDates, python.DetectGuids));
        Assert.Equal((expectedDates, expectedGuids), (rust.DetectDates, rust.DetectGuids));
    }

    [Theory]
    [InlineData("cs")]
    [InlineData("java")]
    [InlineData("kt")]
    [InlineData("py")]
    [InlineData("rs")]
    [InlineData("ts")]
    [InlineData("go")]
    [InlineData("dart")]
    [InlineData("js")]
    public void DefaultsMatchLibraryDefaults(string language)
    {
        var options = ParseValid(language);
        var expected = new Json2SharpOptions();

        Assert.Equal(expected.CSharpOptions with { TypeNameHandler = options.CSharpOptions.TypeNameHandler }, options.CSharpOptions);
        Assert.Equal(expected.JavaOptions with { TypeNameHandler = options.JavaOptions.TypeNameHandler }, options.JavaOptions);
        Assert.Equal(expected.KotlinOptions with { TypeNameHandler = options.KotlinOptions.TypeNameHandler }, options.KotlinOptions);
        Assert.Equal(expected.PythonOptions with { TypeNameHandler = options.PythonOptions.TypeNameHandler }, options.PythonOptions);
        Assert.Equal(expected.RustOptions with { TypeNameHandler = options.RustOptions.TypeNameHandler }, options.RustOptions);
        Assert.Equal(expected.TypeScriptOptions with { TypeNameHandler = options.TypeScriptOptions.TypeNameHandler }, options.TypeScriptOptions);
        Assert.Equal(expected.GoOptions with { TypeNameHandler = options.GoOptions.TypeNameHandler }, options.GoOptions);
        Assert.Equal(expected.DartOptions with { TypeNameHandler = options.DartOptions.TypeNameHandler }, options.DartOptions);
        Assert.Equal(expected.JavaScriptOptions with { TypeNameHandler = options.JavaScriptOptions.TypeNameHandler }, options.JavaScriptOptions);
    }

    [Theory]
    [InlineData("class class")]
    [InlineData("class CLASS")]
    [InlineData("cs csharp")]
    [InlineData("ntj newtonsoft")]
    [InlineData("py python")]
    [InlineData("go golang")]
    [InlineData("ind:2 ind:2")]
    [InlineData("rs derive:eq,hash derive:hash,eq,")]
    [InlineData("rs derive: derive:,")]
    [InlineData("rs noann noannotation")]
    [InlineData("dart jsonserializable json_serializable")]
    [InlineData("dart dartmappable dart_mappable mutable nodate")]
    [InlineData("rs noann nodate guid")]
    [InlineData("rs serde date noguid")]
    [InlineData("rs miniserde merge nodict derive:eq")]
    [InlineData("py nth")]
    [InlineData("py nth class")]
    [InlineData("py nth nopt")]
    [InlineData("py nth nodate noguid")]
    [InlineData("py nth nooptional")]
    [InlineData("required")]
    [InlineData("record init required")]
    [InlineData("struct set")]
    [InlineData("struct notrequired")]
    [InlineData("record set")]
    [InlineData("record set notrequired")]
    [InlineData("set csharp ntj internal class")]
    public void ValidCombinations(string args)
        => ParseValid(args);

    [Theory]
    [InlineData("Bogus", "C#")]
    [InlineData("java Bogus", "Java")]
    [InlineData("kt Bogus", "Kotlin")]
    [InlineData("py Bogus", "Python")]
    [InlineData("rust Bogus", "Rust")]
    [InlineData("ts Bogus", "TypeScript")]
    [InlineData("golang Bogus", "Go")]
    [InlineData("dart Bogus", "Dart")]
    [InlineData("js Bogus", "JavaScript")]
    public void UnknownToken(string args, string languageName)
    {
        var errors = ParseInvalid(args);

        Assert.Equal("Error: unknown option \"Bogus\".", errors[0]);
        Assert.Equal($"Valid options for {languageName}:", errors[1]);
        Assert.DoesNotContain(errors.Skip(1), x => x.StartsWith("Error:", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("protected")]
    [InlineData("protectedinternal")]
    [InlineData("privateprotected")]
    public void RemovedAccessibilityLevel(string token)
    {
        var errors = ParseInvalid($"cs {token}");

        Assert.Equal($"Error: unknown option \"{token}\".", errors[0]);
        Assert.Contains("  Visibility: public (default); internal", errors);
    }

    [Fact]
    public void WikiMisspelling()
        => Assert.Contains("\"nopotional\"", ParseInvalid("py nopotional")[0]);

    [Fact]
    public void ValidOptionsAreListedOnce()
    {
        var errors = ParseInvalid("rs bogus other struct");

        Assert.Equal(3, errors.Count(x => x.StartsWith("Error:", StringComparison.Ordinal)));
        Assert.Single(errors, x => x.StartsWith("Valid options", StringComparison.Ordinal));
        Assert.Contains("  Visibility: pub (default); crate; private", errors);
        Assert.Contains("  Serialization: serde (default); miniserde; noann, noannotation", errors);
        Assert.Contains("  Derives: derive: followed by comma-separated traits: debug, clone, partialeq, eq, hash, default (default: derive:debug,clone,partialeq)", errors);
        Assert.Contains("  Indentation amount: ind: followed by a number from 0 to 16 (default: ind:4)", errors);
    }

    [Theory]
    [InlineData("pydantic", "pydantic", "C#", "Python")]
    [InlineData("cs crate", "crate", "C#", "Rust")]
    [InlineData("cs derive:invalid", "derive:invalid", "C#", "Rust")]
    [InlineData("py noduration", "noduration", "Python", "C#, Java, Kotlin")]
    [InlineData("rs noduration", "noduration", "Rust", "C#, Java, Kotlin")]
    [InlineData("rs duration", "duration", "Rust", "C#, Java, Kotlin")]
    [InlineData("java usings", "usings", "Java", "C#")]
    [InlineData("go nousings", "nousings", "Go", "C#")]
    [InlineData("kt namespace:App", "namespace:App", "Kotlin", "C#")]
    [InlineData("cs noann", "noann", "C#", "Dart, Go, Java, Kotlin, Rust")]
    [InlineData("rs unexported", "unexported", "Rust", "Go")]
    [InlineData("go pub", "pub", "Go", "Rust")]
    [InlineData("cs miniserde", "miniserde", "C#", "Rust")]
    [InlineData("kt serde", "serde", "Kotlin", "Rust")]
    [InlineData("java struct", "struct", "Java", "C#")]
    [InlineData("java private", "private", "Java", "Rust")]
    [InlineData("cs private", "private", "C#", "Rust")]
    [InlineData("kt class", "class", "Kotlin", "C#, Java, Python")]
    [InlineData("kt record", "record", "Kotlin", "C#, Java")]
    [InlineData("py jackson", "jackson", "Python", "Java, Kotlin")]
    [InlineData("rs kotlinx", "kotlinx", "Rust", "Kotlin")]
    [InlineData("rs lombok", "lombok", "Rust", "Java")]
    [InlineData("java builtin", "builtin", "Java", "Kotlin")]
    [InlineData("contextual", "contextual", "C#", "Kotlin")]
    [InlineData("ts noduration", "noduration", "TypeScript", "C#, Java, Kotlin")]
    [InlineData("ts class", "class", "TypeScript", "C#, Java, Python")]
    [InlineData("readonly", "readonly", "C#", "JavaScript, TypeScript")]
    [InlineData("kt interface", "interface", "Kotlin", "TypeScript")]
    [InlineData("go noduration", "noduration", "Go", "C#, Java, Kotlin")]
    [InlineData("go struct", "struct", "Go", "C#")]
    [InlineData("dart guid", "guid", "Dart", "C#, Go, Java, JavaScript, Kotlin, Python, Rust, TypeScript")]
    [InlineData("dart noguid", "noguid", "Dart", "C#, Go, Java, JavaScript, Kotlin, Python, Rust, TypeScript")]
    [InlineData("dart noduration", "noduration", "Dart", "C#, Java, Kotlin")]
    [InlineData("mutable", "mutable", "C#", "Dart, JavaScript, TypeScript")]
    [InlineData("ts property", "property", "TypeScript", "JavaScript")]
    [InlineData("jsdoc", "jsdoc", "C#", "JavaScript")]
    [InlineData("js interface", "interface", "JavaScript", "TypeScript")]
    [InlineData("js noduration", "noduration", "JavaScript", "C#, Java, Kotlin")]
    public void ForeignToken(string args, string token, string languageName, string acceptedBy)
    {
        var errors = ParseInvalid(args);

        Assert.Equal($"Error: the option \"{token}\" is not valid for {languageName}. It is only valid for: {acceptedBy}.", errors[0]);
        Assert.Equal($"Valid options for {languageName}:", errors[1]);
    }

    [Theory]
    [InlineData("py java", "py", "java")]
    [InlineData("record class struct", "record", "class", "struct")]
    [InlineData("public internal", "public", "internal")]
    [InlineData("stj ntj newtonsoft", "stj", "ntj", "newtonsoft")]
    [InlineData("class required notrequired", "required", "notrequired")]
    [InlineData("init set", "init", "set")]
    [InlineData("init set notrequired", "init", "set")]
    [InlineData("sealed notsealed", "sealed", "notsealed")]
    [InlineData("struct sealed notsealed", "sealed", "notsealed")]
    [InlineData("class struct sealed", "class", "struct")]
    [InlineData("class record notrequired", "class", "record")]
    [InlineData("java record class", "record", "class")]
    [InlineData("java jackson gson", "jackson", "gson")]
    [InlineData("java nonull lombok", "nonull", "lombok")]
    [InlineData("kt kotlinx moshi", "kotlinx", "moshi")]
    [InlineData("kt contextual builtin", "contextual", "builtin")]
    [InlineData("kt jackson contextual builtin", "contextual", "builtin")]
    [InlineData("kt jackson gson builtin", "jackson", "gson")]
    [InlineData("py dc class", "dc", "class")]
    [InlineData("py dc pyd nth", "dc", "pyd")]
    [InlineData("py opt nopt", "opt", "nopt")]
    [InlineData("py th nth", "th", "nth")]
    [InlineData("py th nth pyd opt", "th", "nth")]
    [InlineData("rs pub crate", "pub", "crate")]
    [InlineData("rs serde miniserde", "serde", "miniserde")]
    [InlineData("rs miniserde noann nodate guid", "miniserde", "noann")]
    [InlineData("rs miniserde date nodate", "date", "nodate")]
    [InlineData("rs derive:eq derive:hash", "derive:eq", "derive:hash")]
    [InlineData("ts interface type", "interface", "type")]
    [InlineData("ts interface type nodate", "interface", "type")]
    [InlineData("ts type zod jsdate", "type", "zod")]
    [InlineData("ts zod isodate jsdate", "isodate", "jsdate")]
    [InlineData("ts isodate jsdate", "isodate", "jsdate")]
    [InlineData("ts zod isodate jsdate nodate", "isodate", "jsdate")]
    [InlineData("ts zod jsdate date nodate", "date", "nodate")]
    [InlineData("ts date nodate", "date", "nodate")]
    [InlineData("ts export noexport", "export", "noexport")]
    [InlineData("ts mutable readonly", "mutable", "readonly")]
    [InlineData("ts unknown any", "unknown", "any")]
    [InlineData("js inline property", "inline", "property")]
    [InlineData("js inline property readonly", "inline", "property")]
    [InlineData("js jsdoc zod", "jsdoc", "zod")]
    // The conflict is the only problem
    [InlineData("js jsdoc zod property jsdate noexport", "jsdoc", "zod")]
    [InlineData("js zod inline property", "inline", "property")]
    [InlineData("js export noexport", "export", "noexport")]
    [InlineData("js zod export noexport", "export", "noexport")]
    [InlineData("js isodate jsdate", "isodate", "jsdate")]
    [InlineData("js zod isodate jsdate nodate", "isodate", "jsdate")]
    [InlineData("js property mutable readonly", "mutable", "readonly")]
    [InlineData("js unknown any", "unknown", "any")]
    [InlineData("js date nodate", "date", "nodate")]
    [InlineData("tab space", "tab", "space")]
    [InlineData("go tab space", "tab", "space")]
    [InlineData("go json noann", "json", "noann")]
    [InlineData("go exported unexported", "exported", "unexported")]
    [InlineData("go package:a package:b", "package:a", "package:b")]
    [InlineData("java package:a.b package:a", "package:a.b", "package:a")]
    [InlineData("kt package:models package:Models", "package:models", "package:Models")]
    [InlineData("go package:models package:Models", "package:models", "package:Models")]
    [InlineData("usings nousings", "usings", "nousings")]
    [InlineData("namespace:a namespace:b", "namespace:a", "namespace:b")]
    [InlineData("namespace:App namespace:app", "namespace:App", "namespace:app")]
    [InlineData("date nodate", "date", "nodate")]
    [InlineData("dart final mutable", "final", "mutable")]
    [InlineData("dart convert noann", "convert", "noann")]
    [InlineData("dart freezed primary factory", "primary", "factory")]
    // The conflict is the only problem
    [InlineData("dart convert freezed factory", "convert", "freezed")]
    [InlineData("dart convert primary factory", "primary", "factory")]
    [InlineData("dart tab space", "tab", "space")]
    [InlineData("dart ind:2 ind:8", "ind:2", "ind:8")]
    [InlineData("merge nomerge", "merge", "nomerge")]
    [InlineData("dict nodict dict:a", "dict", "nodict")]
    [InlineData("rs guid noguid", "guid", "noguid")]
    [InlineData("kt duration noduration", "duration", "noduration")]
    [InlineData("ind:2 ind:8", "ind:2", "ind:8")]
    [InlineData("go ind:2 ind:8", "ind:2", "ind:8")]
    public void GroupConflict(string args, params string[] expectedTokens)
    {
        var error = Assert.Single(ParseInvalid(args));

        Assert.StartsWith("Error: conflicting options for ", error);
        Assert.Contains(": " + string.Join(", ", expectedTokens.Select(x => $"\"{x}\"")) + ".", error);
    }

    [Theory]
    [InlineData("ind:")]
    [InlineData("ind:abc")]
    [InlineData("ind:-1")]
    [InlineData("ind:+2")]
    [InlineData("ind:2.5")]
    [InlineData("ind:17")]
    [InlineData("ind:2147483647")]
    [InlineData("ind:2147483648")]
    [InlineData("rs IND:Abc")]
    [InlineData("go ind:x")]
    [InlineData("dart ind:x")]
    [InlineData("ind:2 ind:x")]
    public void MalformedIndentation(string args)
        => Assert.StartsWith($"Error: invalid indentation \"{args.Split(' ')[^1]}\".", Assert.Single(ParseInvalid(args)));

    [Theory]
    [InlineData("cs")]
    [InlineData("java")]
    [InlineData("kt")]
    [InlineData("py")]
    [InlineData("rs")]
    [InlineData("ts")]
    [InlineData("go")]
    [InlineData("dart")]
    [InlineData("js")]
    public void IndentationLimit(string language)
    {
        Assert.Equal((16, (language is "go") ? IndentationCharacterType.Tab : IndentationCharacterType.Space), GetIndentation(ParseValid($"{language} ind:16")));
        Assert.Equal("Error: invalid indentation \"ind:17\". The amount must be a whole number from 0 to 16.", Assert.Single(ParseInvalid($"{language} ind:17")));
    }

    [Theory]
    [InlineData("struct sealed", "struct", "sealed")]
    [InlineData("struct notsealed", "struct", "notsealed")]
    [InlineData("kt jackson contextual", "contextual", "jackson")]
    [InlineData("kt jackson builtin", "builtin", "jackson")]
    [InlineData("kt gson builtin", "builtin", "gson")]
    [InlineData("kt moshi builtin", "builtin", "moshi")]
    [InlineData("kt noann contextual", "contextual", "noann")]
    [InlineData("kt noannotation builtin", "builtin", "noannotation")]
    [InlineData("py nth pyd", "nth", "pyd")]
    [InlineData("py notypehints pydantic", "notypehints", "pydantic")]
    [InlineData("py nth dc", "nth", "dc")]
    [InlineData("py nth dataclass", "nth", "dataclass")]
    [InlineData("py nth opt", "nth", "opt")]
    [InlineData("py nth class optional", "nth", "optional")]
    [InlineData("rs miniserde date", "date", "miniserde")]
    [InlineData("rs miniserde nodate", "nodate", "miniserde")]
    [InlineData("rs miniserde guid", "guid", "miniserde")]
    [InlineData("rs miniserde noguid", "noguid", "miniserde")]
    [InlineData("dart factory", "factory", "freezed")]
    [InlineData("dart primary", "primary", "freezed")]
    [InlineData("dart jsonserializable factory", "factory", "freezed")]
    [InlineData("dart convert primary mutable", "primary", "freezed")]
    [InlineData("dart noann factory", "factory", "freezed")]
    [InlineData("dart dartmappable factory", "factory", "freezed")]
    [InlineData("ts date", "date", "zod")]
    [InlineData("ts nodate", "nodate", "zod")]
    [InlineData("ts guid", "guid", "zod")]
    [InlineData("ts noguid", "noguid", "zod")]
    [InlineData("ts interface nodate", "nodate", "zod")]
    [InlineData("ts type noguid", "noguid", "zod")]
    [InlineData("ts isodate", "isodate", "zod")]
    [InlineData("ts jsdate", "jsdate", "zod")]
    [InlineData("ts interface isodate", "isodate", "zod")]
    [InlineData("ts type jsdate", "jsdate", "zod")]
    [InlineData("ts zod nodate isodate", "isodate", "nodate")]
    [InlineData("ts zod jsdate nodate", "jsdate", "nodate")]
    [InlineData("js date", "date", "zod")]
    [InlineData("js nodate", "nodate", "zod")]
    [InlineData("js jsdoc guid", "guid", "zod")]
    [InlineData("js property noguid", "noguid", "zod")]
    [InlineData("js isodate", "isodate", "zod")]
    [InlineData("js property jsdate", "jsdate", "zod")]
    [InlineData("js zod inline", "inline", "jsdoc")]
    [InlineData("js zod property", "property", "jsdoc")]
    [InlineData("js zod property readonly", "property", "jsdoc")]
    [InlineData("js zod nodate isodate", "isodate", "nodate")]
    [InlineData("js zod nodate jsdate", "jsdate", "nodate")]
    [InlineData("js property readonly", "readonly", "property", "inline")]
    [InlineData("js jsdoc readonly property any", "readonly", "property", "inline")]
    [InlineData("notrequired", "notrequired", "class", "struct", "set")]
    [InlineData("record notrequired", "notrequired", "class", "struct", "set")]
    [InlineData("record init notrequired", "notrequired", "class", "struct", "set")]
    public void CombinationWithoutEffect(string args, params string[] expectedTokens)
    {
        var error = Assert.Single(ParseInvalid(args));

        Assert.All(expectedTokens, x => Assert.Contains($"\"{x}\"", error));
    }

    [Fact]
    public void AllCombinationsAreReported()
    {
        var errors = ParseInvalid("py nth pydantic optional");

        Assert.Equal(2, errors.Count);
        Assert.Contains(errors, x => x.Contains("\"pydantic\""));
        Assert.Contains(errors, x => x.Contains("\"optional\""));

        errors = ParseInvalid("ts nodate guid jsdate");

        Assert.Equal(3, errors.Count);
        Assert.Contains(errors, x => x.Contains("\"jsdate\""));
        Assert.Contains(errors, x => x.Contains("\"nodate\""));
        Assert.Contains(errors, x => x.Contains("\"guid\""));

        errors = ParseInvalid("js zod property nodate jsdate");

        Assert.Equal(2, errors.Count);
        Assert.Contains(errors, x => x.Contains("\"property\""));
        Assert.Contains(errors, x => x.Contains("\"jsdate\""));

        errors = ParseInvalid("js property readonly nodate guid noexport jsdate");

        Assert.Equal(4, errors.Count);
        Assert.DoesNotContain(errors, x => x.Contains("\"noexport\""));
        Assert.Contains(errors, x => x.Contains("\"jsdate\""));
        Assert.Contains(errors, x => x.Contains("\"readonly\""));
        Assert.Contains(errors, x => x.Contains("\"nodate\""));
        Assert.Contains(errors, x => x.Contains("\"guid\""));

        errors = ParseInvalid("rs miniserde nodate guid");

        Assert.Equal(2, errors.Count);
        Assert.Contains(errors, x => x.Contains("\"nodate\""));
        Assert.Contains(errors, x => x.Contains("\"guid\""));
    }

    [Fact]
    public void SeveralLanguages()
    {
        var errors = ParseInvalid("py java struct bogus ind:x tab space derive:invalid");

        Assert.Equal(3, errors.Count);
        Assert.Contains("\"py\", \"java\"", errors[0]);
        Assert.Contains("\"bogus\"", errors[1]);
        Assert.Contains("\"ind:x\"", errors[2]);
    }

    [Fact]
    public void UnrelatedProblemsAreReportedTogether()
    {
        var errors = ParseInvalid("rust bogus struct ind:x derive:copy,serialize pub crate")
            .Where(x => x.StartsWith("Error:", StringComparison.Ordinal))
            .ToArray();

        Assert.Equal(6, errors.Length);

        foreach (var value in new[] { "bogus", "struct", "ind:x", "copy", "serialize", "crate" })
            Assert.Contains(errors, x => x.Contains($"\"{value}\""));
    }

    /// <summary>
    /// Parses options that are expected to be valid.
    /// </summary>
    /// <param name="args">The options, separated by a space.</param>
    /// <returns>The parsed options.</returns>
    private static Json2SharpOptions ParseValid(string args)
    {
        var result = ConfigHandler.Handle(args.Split(' '), out var options, out var errors);

        Assert.Empty(errors);
        Assert.True(result);
        Assert.NotNull(options);

        return options;
    }

    /// <summary>
    /// Parses options that are expected to be invalid.
    /// </summary>
    /// <param name="args">The options, separated by a space.</param>
    /// <returns>The error messages.</returns>
    private static IReadOnlyList<string> ParseInvalid(string args)
    {
        var result = ConfigHandler.Handle(args.Split(' '), out var options, out var errors);

        Assert.False(result);
        Assert.Null(options);
        Assert.NotEmpty(errors);

        return errors;
    }

    /// <summary>
    /// Gets the options of the target language.
    /// </summary>
    /// <param name="options">The parsed options.</param>
    /// <returns>The options of the language.</returns>
    private static BaseLanguageOptions GetOptions(Json2SharpOptions options)
    {
        return options.TargetLanguage switch
        {
            Language.Java => options.JavaOptions,
            Language.Kotlin => options.KotlinOptions,
            Language.Python => options.PythonOptions,
            Language.Rust => options.RustOptions,
            Language.TypeScript => options.TypeScriptOptions,
            Language.Go => options.GoOptions,
            Language.Dart => options.DartOptions,
            Language.JavaScript => options.JavaScriptOptions,
            _ => options.CSharpOptions
        };
    }

    /// <summary>
    /// Gets the indentation of the target language.
    /// </summary>
    /// <param name="options">The parsed options.</param>
    /// <returns>The amount of indentation characters and the character.</returns>
    private static (int Amount, IndentationCharacterType Character) GetIndentation(Json2SharpOptions options)
    {
        return options.TargetLanguage switch
        {
            // Java and Kotlin hide the properties of the base type.
            Language.Java => (options.JavaOptions.IndentationCharacterAmount, options.JavaOptions.IndentationPaddingCharacter),
            Language.Kotlin => (options.KotlinOptions.IndentationCharacterAmount, options.KotlinOptions.IndentationPaddingCharacter),
            Language.Python => (options.PythonOptions.IndentationCharacterAmount, options.PythonOptions.IndentationPaddingCharacter),
            Language.Rust => (options.RustOptions.IndentationCharacterAmount, options.RustOptions.IndentationPaddingCharacter),
            Language.TypeScript => (options.TypeScriptOptions.IndentationCharacterAmount, options.TypeScriptOptions.IndentationPaddingCharacter),
            Language.Go => (options.GoOptions.IndentationCharacterAmount, options.GoOptions.IndentationPaddingCharacter),
            Language.Dart => (options.DartOptions.IndentationCharacterAmount, options.DartOptions.IndentationPaddingCharacter),
            Language.JavaScript => (options.JavaScriptOptions.IndentationCharacterAmount, options.JavaScriptOptions.IndentationPaddingCharacter),
            _ => (options.CSharpOptions.IndentationCharacterAmount, options.CSharpOptions.IndentationPaddingCharacter)
        };
    }
}
