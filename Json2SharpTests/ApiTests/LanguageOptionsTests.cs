using Json2SharpLib.Models.LanguageOptions;
using Json2SharpLib.Models.LanguageOptions.Abstractions;
using System.Reflection;

namespace Json2SharpTests.ApiTests;

public sealed class LanguageOptionsTests
{
    private static readonly Dictionary<string, Func<int, BaseLanguageOptions>> _factories = new()
    {
        ["C#"] = static x => new Json2SharpCSharpOptions() { IndentationCharacterAmount = x },
        ["Python"] = static x => new Json2SharpPythonOptions() { IndentationCharacterAmount = x },
        ["Java"] = static x => new Json2SharpJavaOptions() { IndentationCharacterAmount = x },
        ["Kotlin"] = static x => new Json2SharpKotlinOptions() { IndentationCharacterAmount = x },
        ["Rust"] = static x => new Json2SharpRustOptions() { IndentationCharacterAmount = x },
        ["TypeScript"] = static x => new Json2SharpTypeScriptOptions() { IndentationCharacterAmount = x },
        ["Go"] = static x => new Json2SharpGoOptions() { IndentationCharacterAmount = x },
        ["Dart"] = static x => new Json2SharpDartOptions() { IndentationCharacterAmount = x },
        ["JavaScript"] = static x => new Json2SharpJavaScriptOptions() { IndentationCharacterAmount = x }
    };

    public static TheoryData<string> Languages
        => new(_factories.Keys);

    [Theory]
    [MemberData(nameof(Languages))]
    internal void IndentationAmountTest(string language)
    {
        var factory = _factories[language];

        Assert.Equal(0, factory(0).IndentationCharacterAmount);

        foreach (var amount in new[] { -1, int.MinValue })
            Assert.Equal(nameof(BaseLanguageOptions.IndentationCharacterAmount), Assert.Throws<ArgumentOutOfRangeException>(() => factory(amount)).ParamName);
    }

    [Fact]
    internal void InheritedOptionsTest()
    {
        var baseNames = typeof(BaseLanguageOptions)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(x => x.Name)
            .ToHashSet();

        var optionTypes = typeof(BaseLanguageOptions).Assembly
            .GetTypes()
            .Where(x => x.IsSubclassOf(typeof(BaseLanguageOptions)))
            .ToArray();

        // Options that hide the inherited ones have neither their validation nor their value.
        var hiddenOptions = optionTypes
            .SelectMany(x => x.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(x => baseNames.Contains(x.Name))
            .Select(x => $"{x.DeclaringType?.Name}.{x.Name}");

        Assert.Equal(_factories.Count, optionTypes.Length);
        Assert.Empty(hiddenOptions);
    }
}