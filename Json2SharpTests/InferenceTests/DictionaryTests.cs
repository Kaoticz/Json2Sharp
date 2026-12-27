using Json2SharpLib;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;

namespace Json2SharpTests.InferenceTests;

public sealed class DictionaryTests
{
    private static readonly Language[] _languages = Enum.GetValues<Language>();

    [Theory]
    [InlineData("0", true)]
    [InlineData("-12", true)]
    [InlineData("007", true)]
    [InlineData("123456789012345678901234567890", true)]
    [InlineData("6c33ac26-953b-46bf-8a5d-a34e1b99e5df", true)]
    [InlineData("6C33AC26-953B-46BF-8A5D-A34E1B99E5DF", true)]
    [InlineData("2024-05-19", true)]
    [InlineData("2024-02-29", true)]
    [InlineData("2024-05-19T01:23", true)]
    [InlineData("2024-05-19T01:23:10", true)]
    [InlineData("2024-05-19T01:23:10.1234567Z", true)]
    [InlineData("2024-05-19T01:23:10-03:00", true)]
    [InlineData("", false)]
    [InlineData("-", false)]
    [InlineData("+1", false)]
    [InlineData("1.5", false)]
    [InlineData("1e5", false)]
    [InlineData(" 1", false)]
    [InlineData("1\n", false)]
    [InlineData("\u0661", false)]
    [InlineData("a1", false)]
    [InlineData("1st", false)]
    [InlineData("6c33ac26953b46bf8a5da34e1b99e5df", false)]
    [InlineData("{6c33ac26-953b-46bf-8a5d-a34e1b99e5df}", false)]
    [InlineData("2023-02-29", false)]
    [InlineData("2024-13-01", false)]
    [InlineData("2024-05", false)]
    [InlineData("19/05/2024", false)]
    [InlineData("2024-05-19 01:23:10", false)]
    [InlineData("2024-05-19T24:00:00", false)]
    [InlineData("01:23:10", false)]
    internal void KeyTest(string key, bool looksLikeData)
        => Assert.Equal(looksLikeData, DictionaryKeys.LooksLikeData(key));

    [Theory]
    // The values are combined like the elements of an array
    [InlineData("""{"2024-05-19":{"a":1},"2024-05-20":{"a":2}}""", "Dictionary<string, VItem>", "Map<String, VItem>", "Map<String, VItem>", "dict[str, VItem]", "HashMap<String, VItem>", "Record<string, VItem>", "map[string]VItem", "Map<String, VItem>")]
    [InlineData("""{"1":1,"2":2.5}""", "Dictionary<string, double>", "Map<String, Double>", "Map<String, Double>", "dict[str, float]", "HashMap<String, f64>", "Record<string, number>", "map[string]float64", "Map<String, double>")]
    [InlineData("""{"1":true,"2":false}""", "Dictionary<string, bool>", "Map<String, Boolean>", "Map<String, Boolean>", "dict[str, bool]", "HashMap<String, bool>", "Record<string, boolean>", "map[string]bool", "Map<String, bool>")]
    [InlineData("""{"1":"a","2":null}""", "Dictionary<string, string?>", "Map<String, String>", "Map<String, String?>", "dict[str, str | None]", "HashMap<String, Option<String>>", "Record<string, string | null>", "map[string]*string", "Map<String, String?>")]
    // All kinds of keys can be used together
    [InlineData("""{"1":1,"2024-05-19":2,"6c33ac26-953b-46bf-8a5d-a34e1b99e5df":3}""", "Dictionary<string, int>", "Map<String, Integer>", "Map<String, Int>", "dict[str, int]", "HashMap<String, i32>", "Record<string, number>", "map[string]int", "Map<String, int>")]
    // Containers inside of containers
    [InlineData("""{"1":[1],"2":[]}""", "Dictionary<string, int[]>", "Map<String, List<Integer>>", "Map<String, List<Int>>", "dict[str, list[int]]", "HashMap<String, Vec<i32>>", "Record<string, number[]>", "map[string][]int", "Map<String, List<int>>")]
    [InlineData("""[{"1":1},{"2":2}]""", "Dictionary<string, int>[]", "List<Map<String, Integer>>", "List<Map<String, Int>>", "list[dict[str, int]]", "Vec<HashMap<String, i32>>", "Record<string, number>[]", "[]map[string]int", "List<Map<String, int>>")]
    [InlineData("""{"1":{"2":1},"3":{}}""", "Dictionary<string, Dictionary<string, int>>", "Map<String, Map<String, Integer>>", "Map<String, Map<String, Int>>", "dict[str, dict[str, int]]", "HashMap<String, HashMap<String, i32>>", "Record<string, Record<string, number>>", "map[string]map[string]int", "Map<String, Map<String, int>>")]
    // Special types
    [InlineData("""{"1":"6c33ac26-953b-46bf-8a5d-a34e1b99e5df"}""", "Dictionary<string, Guid>", "Map<String, UUID>", "Map<String, @Contextual UUID>", "dict[str, UUID]", "HashMap<String, Uuid>", "Record<string, string>", "map[string]uuid.UUID", "Map<String, String>")]
    // One key that does not look like data
    [InlineData("""{"1":1,"a":2}""", "V", "V", "V", "V", "V", "V", "V", "V")]
    // Values that are mixed or null
    [InlineData("""{"1":1,"2":"a"}""", "V", "V", "V", "V", "V", "V", "V", "V")]
    [InlineData("""{"1":1,"2":{"a":1}}""", "V", "V", "V", "V", "V", "V", "V", "V")]
    [InlineData("""{"1":null,"2":null}""", "V", "V", "V", "V", "V", "V", "V", "V")]
    internal void DetectionTest(string value, string csharp, string java, string kotlin, string python, string rust, string typeScript, string go, string dart)
        => AssertType(value, new(), csharp, java, kotlin, python, rust, typeScript, go, dart);

    [Theory]
    [InlineData("""{"a1":1,"b2":2}""", "Dictionary<string, int>", "Map<String, Integer>", "Map<String, Int>", "dict[str, int]", "HashMap<String, i32>", "Record<string, number>", "map[string]int", "Map<String, int>")]
    [InlineData("""{"1":1,"2":2}""", "Dictionary<string, int>", "Map<String, Integer>", "Map<String, Int>", "dict[str, int]", "HashMap<String, i32>", "Record<string, number>", "map[string]int", "Map<String, int>")]
    [InlineData("""{"a":{"x":1},"b":{"x":2}}""", "Dictionary<string, VItem>", "Map<String, VItem>", "Map<String, VItem>", "dict[str, VItem]", "HashMap<String, VItem>", "Record<string, VItem>", "map[string]VItem", "Map<String, VItem>")]
    internal void NameTest(string value, string csharp, string java, string kotlin, string python, string rust, string typeScript, string go, string dart)
    {
        // Names work even if the detection is off.
        AssertType(value, new(true, "v"), csharp, java, kotlin, python, rust, typeScript, go, dart);
        AssertType(value, new(false, "v"), csharp, java, kotlin, python, rust, typeScript, go, dart);

        // They are case-sensitive.
        AssertType(value, new(false, "V", "other"), "V", "V", "V", "V", "V", "V", "V", "V");
        AssertType(value, new(false), "V", "V", "V", "V", "V", "V", "V", "V");
    }

    [Theory]
    [InlineData("""{"a":1,"b":"c"}""")]
    [InlineData("""{"a":null}""")]
    [InlineData("{}")]
    internal void UnknownValueTest(string value)
    {
        foreach (var language in _languages)
        {
            var expected = language switch
            {
                Language.CSharp => "Dictionary<string, object",
                Language.Java => "Map<String, Object>",
                Language.Kotlin => "Map<String, @Contextual Any",
                Language.Python => "dict[str, object",
                Language.TypeScript or Language.JavaScript => "Record<string, unknown>",
                Language.Go => "map[string]any",
                Language.Dart => "Map<String, Object?>",
                _ => "serde_json::Value"
            };

            var output = Parse(language, $$"""{"v":{{value}}}""", new(true, "v"));

            Assert.Contains(expected, output);
            Assert.DoesNotContain("VItem", output);
        }
    }

    [Theory]
    [InlineData("""{"v":[{"a":1}]}""")]
    [InlineData("""{"v":1}""")]
    [InlineData("""{"v":null}""")]
    [InlineData("""{"other":{"a":1}}""")]
    [InlineData("""{"a":{"b":1}}""")]
    internal void IgnoredNameTest(string input)
        => Assert.All(_languages, x => Assert.Equal(Parse(x, input, new()), Parse(x, input, new(true, "v"))));

    [Fact]
    internal void NameDepthTest()
    {
        const string input = """{"a":[{"b":{"v":{"x":1}}}],"v":{"y":"z"}}""";
        var output = Parse(Language.CSharp, input, new(true, "v"));

        Assert.Contains("Dictionary<string, int> V", output);
        Assert.Contains("Dictionary<string, string> V", output);

        // The name refers to the property, not to the values inside of it.
        Assert.Contains("Dictionary<string, VItem> V", Parse(Language.CSharp, """{"v":{"a":{"x":1}}}""", new(true, "v")));
    }

    [Fact]
    internal void SpecialNameTest()
        => Assert.Contains("Dictionary<string, int> UserNames", Parse(Language.CSharp, """{"user, names":{"a":1}}""", new(true, "user, names")));

    [Theory]
    [InlineData("""{"1":1,"2":2}""")]
    [InlineData("""{"2024-05-19":{"a":1}}""")]
    internal void RootTest(string input)
    {
        foreach (var language in _languages)
        {
            var output = Parse(language, input, new(true, "Root"));

            Assert.Contains(" Root", output);
            Assert.DoesNotContain((language is Language.Python) ? "dict[str, int" : "Map<", output.Replace("Map<String, dynamic>", string.Empty));
            Assert.DoesNotContain("Dictionary<", output);
            Assert.DoesNotContain("Record<", output);
            Assert.DoesNotContain("map[", output);
        }
    }

    [Fact]
    internal void AddressTest()
    {
        const string input = """{"addresses":{"billing":{"street":"a"},"shipping":{"street":"b"}}}""";
        Assert.All(_languages, x => Assert.Equal(Parse(x, input, new(false)), Parse(x, input, new())));
    }

    [Fact]
    internal void SampleTest()
    {
        // All samples are considered.
        Assert.Contains("Dictionary<string, int>? V", Parse(Language.CSharp, """[{"v":{"1":1}},{"v":{"2":2}},{"v":{}},{"v":null},{}]""", new()));
        Assert.Contains(" V V", Parse(Language.CSharp, """[{"v":{"1":1}},{"v":{"a":2}}]""", new()));
        Assert.Contains(" V V", Parse(Language.CSharp, """[{"v":{"1":1}},{"v":{"2":"a"}}]""", new()));

        // An object without keys is unknown, as usual.
        Assert.Contains("object V", Parse(Language.CSharp, """{"v":{}}""", new()).Replace("object? V", "object V"));
    }

    [Fact]
    internal void DetectionSwitchesTest()
    {
        const string input = """{"v":{"2024-05-19":1,"6c33ac26-953b-46bf-8a5d-a34e1b99e5df":2}}""";
        var options = new Json2SharpOptions() { CSharpOptions = new() { DetectDates = false, DetectGuids = false } };

        Assert.Contains("Dictionary<string, int> V", Json2Sharp.Parse(input, options));
    }

    [Fact]
    internal void ImportTest()
    {
        const string input = """{"v":{"1":1}}""";

        Assert.Contains("using System.Collections.Generic;", Json2Sharp.Parse(input, new Json2SharpOptions() { CSharpOptions = new() { AddImplicitUsings = true } }));
        Assert.Contains("import java.util.Map;", Parse(Language.Java, input, new()));
        Assert.DoesNotContain("java.util.List", Parse(Language.Java, input, new()));
        Assert.Contains("use std::collections::HashMap;", Parse(Language.Rust, input, new()));

        Assert.All(_languages, x => Assert.DoesNotContain("Collections.Generic", Parse(x, """{"v":[1]}""", new())));
        Assert.DoesNotContain("java.util.Map", Parse(Language.Java, """{"v":[1]}""", new()));
        Assert.DoesNotContain("std::collections", Parse(Language.Rust, """{"v":[1]}""", new()));
    }

    [Fact]
    internal void MergeTest()
    {
        const string input = """{"a":{"1":{"x":1}},"b":{"2":{"x":2}},"c":{"x":3},"d":[{"x":4}]}""";
        var output = Json2Sharp.Parse(input, new Json2SharpOptions() { CSharpOptions = new() { MergeIdenticalTypes = true } });

        Assert.Contains("Dictionary<string, AItem> A", output);
        Assert.Contains("Dictionary<string, AItem> B", output);
        Assert.Contains("AItem C", output);
        Assert.Contains("AItem[] D", output);
        Assert.Equal(2, output.Split("record ").Length - 1);

        // Dictionaries are different from arrays.
        output = Json2Sharp.Parse("""{"a":{"v":{"1":1}},"b":{"v":[1]}}""", new Json2SharpOptions() { CSharpOptions = new() { MergeIdenticalTypes = true } });
        Assert.Equal(3, output.Split("record ").Length - 1);
    }

    [Theory]
    [InlineData("""{"v":{"1":1}}""", "Eq", 1)]
    [InlineData("""{"a":{"v":[{"1":1}]},"b":{"x":1}}""", "Eq", 2)]
    [InlineData("""{"v":{"1":1.5}}""", "", 1)]
    internal void RustDeriveTest(string input, string expectedEq, int typesWithoutHash)
    {
        var options = new Json2SharpOptions()
        {
            TargetLanguage = Language.Rust,
            RustOptions = new() { Derives = RustDerives.PartialEq | RustDerives.Eq | RustDerives.Hash }
        };

        var derives = Json2Sharp.Parse(input, options).Split('\n').Where(x => x.StartsWith("#[derive(", StringComparison.Ordinal)).ToArray();

        Assert.Equal(typesWithoutHash, derives.Count(x => !x.Contains("Hash", StringComparison.Ordinal)));
        Assert.Equal(expectedEq.Length is not 0, derives[0].Contains(" Eq,", StringComparison.Ordinal));
    }

    /// <summary>
    /// The options that define which objects are dictionaries.
    /// </summary>
    private sealed record DictionaryOptions(bool IsDetected = true, params string[] Names);

    /// <summary>
    /// Asserts that the property "v" has the expected type in all languages.
    /// </summary>
    private static void AssertType(string value, DictionaryOptions options, string csharp, string java, string kotlin, string python, string rust, string typeScript, string go, string dart)
    {
        var input = $$"""{"v":{{value}}}""";

        Assert.Contains($" {csharp} V", Parse(Language.CSharp, input, options));
        Assert.Contains($" {java} v", Parse(Language.Java, input, options));
        Assert.Contains($"val v: {kotlin}\n", Parse(Language.Kotlin, input, options));
        Assert.Contains($"    v: {python}\n", Parse(Language.Python, input, options));
        Assert.Contains($"pub v: {rust},", Parse(Language.Rust, input, options));
        Assert.Contains($"    v: {typeScript};\n", Parse(Language.TypeScript, input, options));
        Assert.Contains($" *     v: {typeScript};\n", Parse(Language.JavaScript, input, options));
        Assert.Contains($"\tV {go} `json", Parse(Language.Go, input, options));
        Assert.Contains($"  final {dart} v;\n", Parse(Language.Dart, input, options));
    }

    /// <summary>
    /// Converts JSON data to the default structure of a language.
    /// </summary>
    private static string Parse(Language language, string input, DictionaryOptions options)
    {
        var (isDetected, names) = options;

        return Json2Sharp.Parse(input, new Json2SharpOptions()
        {
            TargetLanguage = language,
            CSharpOptions = new() { DetectDictionaries = isDetected, DictionaryNames = names },
            JavaOptions = new() { DetectDictionaries = isDetected, DictionaryNames = names },
            KotlinOptions = new() { DetectDictionaries = isDetected, DictionaryNames = names },
            PythonOptions = new() { DetectDictionaries = isDetected, DictionaryNames = names },
            RustOptions = new() { DetectDictionaries = isDetected, DictionaryNames = names },
            TypeScriptOptions = new() { DetectDictionaries = isDetected, DictionaryNames = names },
            GoOptions = new() { DetectDictionaries = isDetected, DictionaryNames = names },
            DartOptions = new() { DetectDictionaries = isDetected, DictionaryNames = names },
            JavaScriptOptions = new() { DetectDictionaries = isDetected, DictionaryNames = names }
        }).ReplaceLineEndings("\n");
    }
}
