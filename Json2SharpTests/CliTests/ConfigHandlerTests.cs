using Json2SharpApp.Handlers;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.CliTests;

public sealed class ConfigHandlerTests
{
    [Fact]
    public void DefaultOptions()
    {
        var result = ConfigHandler.Handle([], out var options, out var exception);

        Assert.True(result);
        Assert.Null(exception);
        Assert.NotNull(options);
        Assert.Equal(Language.CSharp, options.TargetLanguage);
        Assert.Equal(CSharpObjectType.Record, options.CSharpOptions.TargetType);
        Assert.Equal(4, options.CSharpOptions.IndentationCharacterAmount);
        Assert.Equal(IndentationCharacterType.Space, options.CSharpOptions.IndentationPaddingCharacter);
    }

    [Theory]
    [InlineData("py", Language.Python)]
    [InlineData("python", Language.Python)]
    [InlineData("java", Language.Java)]
    [InlineData("kt", Language.Kotlin)]
    [InlineData("kotlin", Language.Kotlin)]
    [InlineData("rs", Language.Rust)]
    [InlineData("rust", Language.Rust)]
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
    [InlineData("rust unknown", RustVisibility.Public)]
    public void RustVisibilityParsing(string args, RustVisibility expectedVisibility)
    {
        var result = ConfigHandler.Handle(args.Split(' '), out var options, out _);

        Assert.True(result);
        Assert.NotNull(options);
        Assert.Equal(expectedVisibility, options.RustOptions.Visibility);
    }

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
        var result = ConfigHandler.Handle(["rust", $"derive:debug,{traitName}"], out var options, out var exception);

        Assert.False(result);
        Assert.Null(options);
        Assert.NotNull(exception);
        Assert.Contains($"\"{traitName}\"", exception.Message);

        foreach (var validName in new[] { "debug", "clone", "partialeq", "eq", "hash", "default" })
            Assert.Contains(validName, exception.Message);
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
    [InlineData("cs")]
    [InlineData("py")]
    [InlineData("java")]
    [InlineData("kotlin")]
    public void RustOptionsAreIgnoredByOtherLanguages(string language)
    {
        var result = ConfigHandler.Handle([language, "crate", "derive:invalid"], out var options, out _);

        Assert.True(result);
        Assert.NotNull(options);
        Assert.Equal(new(), options.RustOptions with { TypeNameHandler = new Json2SharpRustOptions().TypeNameHandler });
    }
}
