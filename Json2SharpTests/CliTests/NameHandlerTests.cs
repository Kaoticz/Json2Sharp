using Json2SharpApp.Handlers;
using Json2SharpLib;
using Json2SharpLib.Enums;

namespace Json2SharpTests.CliTests;

public sealed class NameHandlerTests
{
    public static TheoryData<Language> Languages
        => new(Enum.GetValues<Language>());

    [Theory]
    [MemberData(nameof(Languages))]
    internal void FileNameTest(Language language)
    {
        Assert.Equal("IsEven", GetInputName("IsEven.json"));
        Assert.Equal("MyFile", GetInputName("my-file.json"));
        Assert.Equal("MyFile", GetInputName("my file"));
        Assert.Equal("Class", GetInputName("class.json"));

        // Names that start with an underscore are not exported in Go and are private in Dart.
        var digitPrefix = language switch
        {
            Language.Go => "X",
            Language.Dart => "Type",
            _ => "_"
        };

        Assert.Equal(digitPrefix + "2024", GetInputName("2024.json"));
        Assert.Equal(digitPrefix + "1stFile", GetInputName("1st-file.json"));

        // Several dots and characters outside of ASCII
        Assert.Equal("MyDataV2", GetInputName("my.data.v2.json"));
        Assert.Equal((language is Language.Dart) ? "Cafe" : "Café日本", GetInputName("café-日本.json"));
        Assert.Equal((language is Language.Dart) ? "Cafe" : "Café", GetInputName("cafe\u0301.json"));
        Assert.Equal("AB", GetInputName("a🚀b.json"));
        Assert.Equal("AB", GetInputName("a\ud83db.json"));

        // No usable characters. Dart already has a type with this name.
        var blankName = (language is Language.Dart) ? "RootType" : "Type";
        Assert.Equal(blankName, GetInputName("---.json"));
        Assert.Equal(blankName, GetInputName(".json"));
        Assert.Equal(blankName, GetInputName("_"));

        string GetInputName(string fileName)
            => GetName(language, null, null, fileName);
    }

    [Theory]
    [InlineData(Language.CSharp, "string.json", "RootString")]
    [InlineData(Language.CSharp, "date-time.json", "RootDateTime")]
    [InlineData(Language.Java, "list.json", "RootList")]
    [InlineData(Language.Kotlin, "any.json", "RootAny")]
    [InlineData(Language.Python, "none.json", "RootNone")]
    [InlineData(Language.Python, "any.json", "RootAny")]
    [InlineData(Language.Rust, "self.json", "RootSelf")]
    [InlineData(Language.TypeScript, "record.json", "RootRecord")]
    [InlineData(Language.TypeScript, "object.json", "RootObject")]
    [InlineData(Language.JavaScript, "record.json", "RootRecord")]
    [InlineData(Language.JavaScript, "string.json", "RootString")]
    [InlineData(Language.Dart, "string.json", "RootString")]
    [InlineData(Language.Dart, "json-key.json", "RootJsonKey")]
    [InlineData(Language.Dart, "日本.json", "RootType")]
    // Only reserved in some of the languages
    [InlineData(Language.Rust, "list.json", "List")]
    [InlineData(Language.CSharp, "none.json", "None")]
    [InlineData(Language.TypeScript, "string.json", "String")]
    [InlineData(Language.JavaScript, "array.json", "Array")]
    [InlineData(Language.Go, "string.json", "String")]
    // Go has its own naming convention
    [InlineData(Language.Go, "user-id.json", "UserID")]
    [InlineData(Language.Go, "2024.json", "X2024")]
    [InlineData(Language.Go, "1st-file.json", "X1stFile")]
    [InlineData(Language.Go, "日本.json", "X日本")]
    internal void ReservedFileNameTest(Language language, string fileName, string expectedName)
        => Assert.Equal(expectedName, GetName(language, null, null, fileName));

    [Theory]
    [InlineData("my-file.json", "myFile")]
    [InlineData("url_info.json", "urlInfo")]
    [InlineData("ID.json", "id")]
    [InlineData("2024.json", "_2024")]
    [InlineData("日本.json", "日本")]
    // Reserved names
    [InlineData("string.json", "rootString")]
    [InlineData("time.json", "rootTime")]
    [InlineData("---.json", "rootType")]
    [InlineData(null, "Root")]
    internal void UnexportedFileNameTest(string? fileName, string expectedName)
    {
        var rules = ConfigHandler.GetLanguageRules(["go", "unexported"], Language.Go);
        var name = NameHandler.GetRootName(null, null, (fileName is null) ? [] : [new(fileName)], Language.Go, rules);

        Assert.Equal(expectedName, name);
        Assert.True(rules.IsValidTypeName(name));
    }

    [Theory]
    [InlineData(Language.CSharp, "folder/my-file.cs", "MyFile")]
    [InlineData(Language.CSharp, "my-file.CS", "MyFile")]
    [InlineData(Language.Python, "my-file.py", "MyFile")]
    [InlineData(Language.Python, "my-file", "MyFile")]
    [InlineData(Language.TypeScript, "my-file.ts", "MyFile")]
    [InlineData(Language.JavaScript, "my-file.js", "MyFile")]
    [InlineData(Language.Go, "my-file.go", "MyFile")]
    [InlineData(Language.Dart, "my-file.dart", "MyFile")]
    // These paths don't have the extension of the language, so it is added to them
    [InlineData(Language.CSharp, "My.Model", "MyModel")]
    [InlineData(Language.CSharp, "My.Model.cs", "MyModel")]
    internal void OutputPathTest(Language language, string outputPath, string expectedName)
        => Assert.Equal(expectedName, GetName(language, null, outputPath, "input.json"));

    [Theory]
    [MemberData(nameof(Languages))]
    internal void SourceOrderTest(Language language)
    {
        Assert.Equal("my_type", GetName(language, "my_type", "output", "input.json"));
        Assert.Equal("Output", GetName(language, null, "output", "input.json"));
        Assert.Equal("Input", GetName(language, null, null, "input.json"));
        Assert.Equal("Root", GetName(language, null, null));
    }

    [Theory]
    [MemberData(nameof(Languages))]
    internal void SeveralFilesTest(Language language)
    {
        Assert.Equal("my_type", GetName(language, "my_type", "output", "first.json", "second.json"));
        Assert.Equal("my_type", GetName(language, "my_type", null, "first.json", "second.json"));
        Assert.Equal("Output", GetName(language, null, "output", "first.json", "second.json"));
        Assert.Equal("Root", GetName(language, null, null, "first.json", "second.json"));
        Assert.Equal("Root", GetName(language, null, null, "input.json", "input.json"));
    }

    private static string GetName(Language language, string? name, string? outputPath, params string[] inputPaths)
    {
        return NameHandler.GetRootName(
            name,
            outputPath,
            [.. inputPaths.Select(x => new FileInfo(x))],
            language,
            Json2Sharp.GetLanguageRules(new() { TargetLanguage = language })
        );
    }
}
