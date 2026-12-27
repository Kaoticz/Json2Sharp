using Json2SharpLib;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;

namespace Json2SharpTests.ExpectedOutputTests;

/// <summary>
/// Compares the output of all languages with the files in the "TestData" folder. See the README of this project.
/// </summary>
public sealed class OutputFileTests
{
    /// <summary>
    /// The name of the files that contain the expected outputs and the options used to generate them.
    /// They are the default options of each language, except for the structure.
    /// </summary>
    public static IReadOnlyDictionary<string, Func<Func<TypeNameContext, string>, Json2SharpOptions>> TargetOptions { get; } = new Dictionary<string, Func<Func<TypeNameContext, string>, Json2SharpOptions>>()
    {
        ["CSharpRecord.cs"] = static x => new() { CSharpOptions = new() { TypeNameHandler = x, TargetType = CSharpObjectType.Record } },
        ["CSharpClass.cs"] = static x => new() { CSharpOptions = new() { TypeNameHandler = x, TargetType = CSharpObjectType.Class } },
        ["CSharpStruct.cs"] = static x => new() { CSharpOptions = new() { TypeNameHandler = x, TargetType = CSharpObjectType.Struct } },
        ["JavaRecord.java"] = static x => new() { TargetLanguage = Language.Java, JavaOptions = new() { TypeNameHandler = x, UseRecord = true } },
        ["JavaClass.java"] = static x => new() { TargetLanguage = Language.Java, JavaOptions = new() { TypeNameHandler = x, UseRecord = false } },
        ["KotlinDataClass.kt"] = static x => new() { TargetLanguage = Language.Kotlin, KotlinOptions = new() { TypeNameHandler = x } },
        ["PythonClass.py"] = static x => new() { TargetLanguage = Language.Python, PythonOptions = new() { TypeNameHandler = x, TargetType = PythonObjectType.Class } },
        ["PythonDataClass.py"] = static x => new() { TargetLanguage = Language.Python, PythonOptions = new() { TypeNameHandler = x, TargetType = PythonObjectType.DataClass } },
        ["PythonPydantic.py"] = static x => new() { TargetLanguage = Language.Python, PythonOptions = new() { TypeNameHandler = x, TargetType = PythonObjectType.Pydantic } },
        ["RustStruct.rs"] = static x => new() { TargetLanguage = Language.Rust, RustOptions = new() { TypeNameHandler = x } },
        ["TypeScriptInterface.ts"] = static x => new() { TargetLanguage = Language.TypeScript, TypeScriptOptions = new() { TypeNameHandler = x, TargetType = TypeScriptObjectType.Interface } },
        ["TypeScriptTypeAlias.ts"] = static x => new() { TargetLanguage = Language.TypeScript, TypeScriptOptions = new() { TypeNameHandler = x, TargetType = TypeScriptObjectType.TypeAlias } },
        ["TypeScriptZod.ts"] = static x => new() { TargetLanguage = Language.TypeScript, TypeScriptOptions = new() { TypeNameHandler = x, TargetType = TypeScriptObjectType.Zod } },
        ["GoStruct.go"] = static x => new() { TargetLanguage = Language.Go, GoOptions = new() { TypeNameHandler = x } },
        ["DartJsonSerializable.dart"] = static x => new() { TargetLanguage = Language.Dart, DartOptions = new() { TypeNameHandler = x } },
        ["DartConvert.dart"] = static x => new() { TargetLanguage = Language.Dart, DartOptions = new() { TypeNameHandler = x, SerializationLibrary = DartSerializationLibrary.DartConvert } },
        ["DartFreezed.dart"] = static x => new() { TargetLanguage = Language.Dart, DartOptions = new() { TypeNameHandler = x, SerializationLibrary = DartSerializationLibrary.Freezed } },
        ["DartMappable.dart"] = static x => new() { TargetLanguage = Language.Dart, DartOptions = new() { TypeNameHandler = x, SerializationLibrary = DartSerializationLibrary.DartMappable } },
        ["DartPlain.dart"] = static x => new() { TargetLanguage = Language.Dart, DartOptions = new() { TypeNameHandler = x, SerializationLibrary = DartSerializationLibrary.None } },
        ["JavaScriptJsDocInline.js"] = static x => new() { TargetLanguage = Language.JavaScript, JavaScriptOptions = new() { TypeNameHandler = x, JsDocLayout = JsDocLayout.Inline } },
        ["JavaScriptJsDocProperty.js"] = static x => new() { TargetLanguage = Language.JavaScript, JavaScriptOptions = new() { TypeNameHandler = x, JsDocLayout = JsDocLayout.Property } },
        ["JavaScriptZod.js"] = static x => new() { TargetLanguage = Language.JavaScript, JavaScriptOptions = new() { TypeNameHandler = x, TargetType = JavaScriptObjectType.Zod } }
    };

    /// <summary>
    /// The combinations of test cases and expected files.
    /// </summary>
    public static MatrixTheoryData<string, string> Targets
        => new(Directory.EnumerateDirectories(TestCase.RootFolder).Select(x => Path.GetFileName(x)!).Order(StringComparer.Ordinal), TargetOptions.Keys);

    [Theory]
    [MemberData(nameof(Targets))]
    internal void OutputTest(string testCaseName, string fileName)
    {
        var testCase = TestCase.Read(testCaseName);
        var output = Json2Sharp.Parse(testCase.ObjectName, testCase.Input, TargetOptions[fileName](testCase.TypeNameHandler));

        ExpectedOutput.Verify(Path.Combine(testCase.Folder, fileName), output, TestEnvironment.IsUpdatingExpected, TestEnvironment.IsContinuousIntegration);
    }

    [Fact]
    internal void UnusedFileTest()
    {
        var usedFiles = Directory.EnumerateDirectories(TestCase.RootFolder)
            .SelectMany(_ => TargetOptions.Keys.Append(TestCase.InputFileName), Path.Combine);

        Assert.Empty(Directory.EnumerateFiles(TestCase.RootFolder, "*", SearchOption.AllDirectories).Except(usedFiles, StringComparer.Ordinal));
    }
}
