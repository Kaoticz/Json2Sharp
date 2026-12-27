using Json2SharpApp.Common;
using Json2SharpApp.Extensions;
using Json2SharpApp.Handlers;
using Json2SharpLib.Enums;

namespace Json2SharpTests.CliTests;

public sealed class HelpHandlerTests
{
    private const string _sharedTitle = "Options of all languages:";
    private static readonly IReadOnlyList<string> _generalHelp = HelpHandler.GetHelp([]);

    public static TheoryData<Language> Languages
        => new(Enum.GetValues<Language>());

    [Theory]
    [MemberData(nameof(Languages))]
    internal void LanguageHelpTest(Language language)
    {
        var groups = SharedStatics.LanguageGroups[language];
        var languageTokens = SharedStatics.Languages.Tokens
            .Where(x => SharedStatics.Languages.GetValue([x]) == language)
            .ToArray();

        Assert.NotEmpty(languageTokens);

        foreach (var token in languageTokens)
        {
            var help = HelpHandler.GetHelp([token.ToUpperInvariant()]);

            Assert.Equal($"Valid options for {language.GetDisplayName()}:", help[0]);
            Assert.Equal(groups.Count, help.Count - 1);

            foreach (var (group, line) in groups.Zip(help.Skip(1)))
            {
                Assert.StartsWith($"  {group.Name}: ", line);
                Assert.Contains("default", (group == SharedStatics.DictionaryNames) ? "default" : line);
                Assert.NotEmpty(group.Tokens);
                Assert.All(group.Tokens, x => Assert.True(group.Contains(x)));
                Assert.All(group.Tokens, x => Assert.Contains(x, line[$"  {group.Name}: ".Length..].Split([' ', ',', ';', '('])));
            }
        }
    }

    [Theory]
    [MemberData(nameof(Languages))]
    internal void InvalidOptionTest(Language language)
    {
        var token = SharedStatics.Languages.Tokens.First(x => SharedStatics.Languages.GetValue([x]) == language);

        Assert.False(ConfigHandler.Handle([token, "bogus"], out _, out var errors));
        Assert.Equal(HelpHandler.GetHelp([token]), errors.Skip(1));
    }

    [Fact]
    internal void SharedOptionsTest()
    {
        var lines = _generalHelp
            .SkipWhile(x => x is not _sharedTitle)
            .Skip(1)
            .TakeWhile(x => x.Length is not 0)
            .ToArray();

        var sharedTokens = SharedStatics.LanguageGroups.Values
            .Select(x => x.SelectMany(y => y.Tokens))
            .Aggregate((x, y) => x.Intersect(y))
            .Except(SharedStatics.Languages.Tokens)
            .ToArray();

        var groups = SharedStatics.LanguageGroups[Language.CSharp]
            .Where(x => lines.Any(y => y.StartsWith($"  {x.Name}: ", StringComparison.Ordinal)))
            .ToArray();

        // No option is missing from a language, and no option that all languages have is missing from the help.
        Assert.Equal(lines.Length, groups.Length);
        Assert.Equal(sharedTokens.Order(), groups.SelectMany(x => x.Tokens).Order());

        // The languages with another default are mentioned.
        foreach (var (group, line) in groups.Zip(lines))
        {
            foreach (var (language, languageGroups) in SharedStatics.LanguageGroups)
            {
                var hasSameDefault = languageGroups.First(x => x.Name == group.Name).Description == group.Description;
                var languages = line.Split("; different default in ").ElementAtOrDefault(1)?.Split(", ") ?? [];

                Assert.Equal(!hasSameDefault, languages.Contains(language.GetDisplayName()));
            }
        }
    }

    [Fact]
    internal void GeneralHelpTest()
    {
        Assert.Contains($"  Language: {SharedStatics.Languages.Description}", _generalHelp);

        // The examples must be valid.
        var configs = _generalHelp
            .Select(x => x.Split("--config \"").ElementAtOrDefault(1)?.TrimEnd('"'))
            .OfType<string>()
            .ToArray();

        Assert.NotEmpty(configs);
        Assert.All(configs, x => Assert.True(ConfigHandler.Handle(x.Split(' '), out _, out _)));
    }

    [Theory]
    [InlineData("bogus")]
    [InlineData("kotlin bogus")]
    [InlineData("kotlin java")]
    internal void GeneralFallbackTest(string config)
        => Assert.Equal(_generalHelp, HelpHandler.GetHelp(config.Split(' ')));

    [Theory]
    [InlineData("class", "C#")]
    [InlineData("nodate ind:2", "C#")]
    [InlineData("kotlin class", "Kotlin")]
    [InlineData("ind:x go", "Go")]
    [InlineData("java JAVA", "Java")]
    internal void LanguageSelectionTest(string config, string expectedLanguage)
        => Assert.Equal($"Valid options for {expectedLanguage}:", HelpHandler.GetHelp(config.Split(' '))[0]);

    [Theory]
    [InlineData("cs", "  Implicit usings: nousings (default); usings")]
    [InlineData("cs", "  Namespace: namespace: followed by the name of the namespace, case-sensitive (default: no namespace)")]
    [InlineData("java", "  Package name: package: followed by the name of the package, case-sensitive (default: no package)")]
    [InlineData("kt", "  Package name: package: followed by the name of the package, case-sensitive (default: no package)")]
    internal void DefaultsTest(string token, string expectedLine)
        => Assert.Contains(expectedLine, HelpHandler.GetHelp([token]));
}
