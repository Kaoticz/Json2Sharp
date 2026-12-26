using Json2SharpLib;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;

namespace Json2SharpTests.InferenceTests;

public sealed class TypeNameHandlerTests
{
    public static TheoryData<Language> Languages
        => new(Enum.GetValues<Language>());

    [Theory]
    [MemberData(nameof(Languages))]
    internal void ContextTest(Language language)
    {
        const string input = """
            {
                "some_object": { "inner-key": { "a": 1 } },
                "cats": [ { "toy": { "name": "a", "sizes": [ [ { "b": 1 } ], [] ] } }, { "toy": null } ],
                "!!": [ { "c": 1 } ],
                "1st": { "d": 1 },
                "empty": {},
                "mixed": [ { "e": 1 }, [ { "e": 1 } ] ]
            }
            """;

        Assert.Equal(
            [
                "some_object|Object||SomeObject",
                "inner-key|Object|some_object|InnerKey",
                "cats|ArrayElement||CatsItem",
                "toy|Object|cats|Toy",
                "sizes|ArrayElement|cats/toy|SizesItem",
                "!!|ArrayElement||Item",
                // Go also fixes the names that would not be exported, and Dart the ones that would be private.
                language switch
                {
                    Language.Go => "1st|Object||X1st",
                    Language.Dart => "1st|Object||Type1st",
                    _ => "1st|Object||1st"
                }
            ],
            GetContexts(language, input)
        );
    }

    [Theory]
    [MemberData(nameof(Languages))]
    internal void RootArrayContextTest(Language language)
        => Assert.Equal(["a|Object||A", "b|ArrayElement|a|BItem"], GetContexts(language, """[{"a":{"b":[{"c":1}]}},{"a":{"b":[{"c":2}]}}]"""));

    [Theory]
    [MemberData(nameof(Languages))]
    internal void DictionaryContextTest(Language language)
    {
        // The keys of dictionaries are not parents.
        Assert.Equal(
            ["days|DictionaryValue||DaysItem", "place|Object|days|Place", "lists|ArrayElement||ListsItem", "maps|DictionaryValue||MapsItem"],
            GetContexts(language, """{"days":{"2024-05-19":{"place":{"a":1}}},"lists":{"1":[{"b":1}]},"maps":[{"1":{"c":1}}]}""")
        );
    }

    [Theory]
    [MemberData(nameof(Languages))]
    internal void DefaultNameTest(Language language)
    {
        foreach (var testCase in TestCase.ReadAll())
        {
            Assert.Equal(
                Json2Sharp.Parse(testCase.ObjectName, testCase.Input, language),
                Json2Sharp.Parse(testCase.ObjectName, testCase.Input, CreateOptions(language, static x => x.DefaultName))
            );
        }
    }

    [Theory]
    [MemberData(nameof(Languages))]
    internal void ParentsTest(Language language)
    {
        var output = Json2Sharp.Parse(
            """{"billing":{"address":{"a":1}},"shipping":{"address":{"b":1}}}""",
            CreateOptions(language, static x => string.Join('_', x.Parents.Append(x.JsonName)))
        );

        Assert.Contains(" billing_address", output);
        Assert.Contains(" shipping_address", output);
    }

    [Theory]
    [MemberData(nameof(Languages))]
    internal void FixedResultTest(Language language)
    {
        // Dart has a type with this name, and names that start with an underscore are private.
        var prefix = (language is Language.Dart) ? "Root" : string.Empty;

        Assert.Contains($" {prefix}Type", Parse(""));
        Assert.Contains($" {prefix}Type", Parse(null!));
        Assert.Contains($" {prefix}Type", Parse("_"));
        Assert.Contains($" {prefix}_1st", Parse("1st"));
        Assert.Contains(" RootRoot", Parse("Root"));
        Assert.Contains(" Rootfor", Parse("for"));

        // Valid results are never changed.
        Assert.Contains(" my_type", Parse("my_type"));

        string Parse(string result)
            => Json2Sharp.Parse("""{"a":[{"x":1}]}""", CreateOptions(language, _ => result));
    }

    [Theory]
    [MemberData(nameof(Languages))]
    internal void InvalidResultTest(Language language)
    {
        foreach (var name in new[] { "foo bar", "foo-bar", "1 st", "a.b", " a", "List<int>", "a\n" })
        {
            var exception = Assert.Throws<InvalidOperationException>(() => Json2Sharp.Parse("""{"some-key":[{"x":1}]}""", CreateOptions(language, _ => name)));

            Assert.Contains($"\"{name}\"", exception.Message);
            Assert.Contains("\"some-key\"", exception.Message);
        }
    }

    /// <summary>
    /// Gets the descriptions of all types that were named by the handler, in order.
    /// </summary>
    private static List<string> GetContexts(Language language, string input)
    {
        var contexts = new List<string>();

        Json2Sharp.Parse(input, CreateOptions(language, x =>
        {
            contexts.Add($"{x.JsonName}|{x.Kind}|{string.Join('/', x.Parents)}|{x.DefaultName}");
            return x.DefaultName;
        }));

        return contexts;
    }

    /// <summary>
    /// Creates the options of a language with the specified handler.
    /// </summary>
    private static Json2SharpOptions CreateOptions(Language language, Func<TypeNameContext, string> handler)
    {
        return new()
        {
            TargetLanguage = language,
            CSharpOptions = new() { TypeNameHandler = handler },
            JavaOptions = new() { TypeNameHandler = handler },
            KotlinOptions = new() { TypeNameHandler = handler },
            PythonOptions = new() { TypeNameHandler = handler },
            RustOptions = new() { TypeNameHandler = handler },
            TypeScriptOptions = new() { TypeNameHandler = handler },
            GoOptions = new() { TypeNameHandler = handler },
            DartOptions = new() { TypeNameHandler = handler },
            JavaScriptOptions = new() { TypeNameHandler = handler }
        };
    }
}
