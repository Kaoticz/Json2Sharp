using Json2SharpLib;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;
using Json2SharpTests.RustTests.Models.Answers;
using Kotz.Extensions;

namespace Json2SharpTests.RustTests;

public sealed class RustDataTests
{
    [Theory]
    [InlineData(IntegerTypes.Input, IntegerTypes.Output)]
    [InlineData(BoolTypes.Input, BoolTypes.Output)]
    [InlineData(FloatTypes.Input, FloatTypes.Output)]
    [InlineData(TextTypes.Input, TextTypes.Output)]
    [InlineData(ArrayRoot.Input, ArrayRoot.Output)]
    [InlineData(ObjectTypes.Input, ObjectTypes.Output)]
    [InlineData(ArrayTypes.Input, ArrayTypes.Output)]
    [InlineData(WeirdNameTypes.Input, WeirdNameTypes.Output)]
    [InlineData(KeywordTypes.Input, KeywordTypes.Output)]
    internal void OutputTest(string input, string expectedOutput)
        => RustTestUtils.AssertOutput(expectedOutput, RustTestUtils.Parse(input));

    [Fact]
    internal void TypeHandleOutputTest()
    {
        var options = new Json2SharpRustOptions() { TypeNameHandler = propertyType => propertyType.ToSnakeCase() };
        var actualOutput = RustTestUtils.Parse(CustomHandleTypes.Input, options, nameof(CustomHandleTypes).ToSnakeCase());

        RustTestUtils.AssertOutput(CustomHandleTypes.Output, actualOutput);
    }

    [Theory]
    [InlineData(RustVisibility.Public, "pub struct")]
    [InlineData(RustVisibility.Crate, "pub(crate) struct")]
    [InlineData(RustVisibility.Private, "struct")]
    internal void VisibilityTest(RustVisibility visibility, string expectedDeclaration)
    {
        var expectedOutput = $$"""
            use serde::{Deserialize, Serialize};

            #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
            {{expectedDeclaration}} Root {
                pub thing: Thing,
            }

            #[derive(Debug, Clone, PartialEq, Serialize, Deserialize)]
            {{expectedDeclaration}} Thing {
                pub id: i32,
            }
            """;

        RustTestUtils.AssertOutput(expectedOutput, RustTestUtils.Parse("""{"thing":{"id":1}}""", new() { Visibility = visibility }));
    }

    [Theory]
    [InlineData(IndentationCharacterType.Space, 2, "  ")]
    [InlineData(IndentationCharacterType.Space, 0, "")]
    [InlineData(IndentationCharacterType.Tab, 1, "\t")]
    internal void IndentationTest(IndentationCharacterType character, int amount, string expectedPadding)
    {
        var options = new Json2SharpRustOptions() { IndentationPaddingCharacter = character, IndentationCharacterAmount = amount };
        var lines = RustTestUtils.Parse("""{"fooBar":1}""", options).Split('\n');

        Assert.Contains($"{expectedPadding}#[serde(rename = \"fooBar\")]", lines);
        Assert.Contains($"{expectedPadding}pub foo_bar: i32,", lines);
    }

    [Theory]
    [InlineData(RustDerives.None, "Serialize, Deserialize")]
    [InlineData(RustDerives.Hash | RustDerives.Debug, "Debug, Hash, Serialize, Deserialize")]
    [InlineData(RustDerives.Eq, "PartialEq, Eq, Serialize, Deserialize")]
    [InlineData(
        RustDerives.Default | RustDerives.Hash | RustDerives.Eq | RustDerives.PartialEq | RustDerives.Clone | RustDerives.Debug,
        "Debug, Clone, PartialEq, Eq, Hash, Default, Serialize, Deserialize"
    )]
    internal void DeriveTest(RustDerives derives, string expectedDerives)
        => Assert.Contains($"#[derive({expectedDerives})]\n", RustTestUtils.Parse("""{"a":1}""", new() { Derives = derives }));

    [Fact]
    internal void FloatDeriveTest()
    {
        const string input = """
            {
                "direct": { "value": 1.5 },
                "nullable": [ { "value": 1.5 }, { "value": null } ],
                "array": { "value": [[ 1.5 ]] },
                "parent": { "child": { "grandchild": [ { "value": 1.5 } ] } },
                "integer": { "value": 1, "items": [ { "value": "a" } ] }
            }
            """;

        var output = RustTestUtils.Parse(input, new() { Derives = RustDerives.Eq | RustDerives.Hash });

        foreach (var name in new[] { "Root", "Direct", "Nullable", "Array", "Parent", "Child", "Grandchild" })
            Assert.Contains($"#[derive(Serialize, Deserialize)]\npub struct {name} {{", output);

        foreach (var name in new[] { "Integer", "Items" })
            Assert.Contains($"#[derive(PartialEq, Eq, Hash, Serialize, Deserialize)]\npub struct {name} {{", output);
    }

    [Theory]
    [InlineData("""{"a":1}""", "use serde::{Deserialize, Serialize};")]
    [InlineData("""{"a":"2024-05-19"}""", "use chrono::NaiveDate;\nuse serde::{Deserialize, Serialize};")]
    [InlineData("""{"a":"2024-05-19T01:23:10"}""", "use chrono::NaiveDateTime;\nuse serde::{Deserialize, Serialize};")]
    [InlineData("""{"a":"2024-05-19T01:23:10Z"}""", "use chrono::{DateTime, FixedOffset};\nuse serde::{Deserialize, Serialize};")]
    [InlineData("""{"a":[{"b":[["2024-05-19"]]}]}""", "use chrono::NaiveDate;\nuse serde::{Deserialize, Serialize};")]
    [InlineData("""{"a":{"b":"6c33ac26-953b-46bf-8a5d-a34e1b99e5df"}}""", "use serde::{Deserialize, Serialize};\nuse uuid::Uuid;")]
    [InlineData("""{"a":["2024-05-19", "text"]}""", "use serde::{Deserialize, Serialize};")]
    [InlineData(
        """{"a":"2024-05-19","b":"2024-05-19T01:23:10","c":"2024-05-19T01:23:10Z","d":"6c33ac26-953b-46bf-8a5d-a34e1b99e5df"}""",
        "use chrono::{DateTime, FixedOffset, NaiveDate, NaiveDateTime};\nuse serde::{Deserialize, Serialize};\nuse uuid::Uuid;"
    )]
    internal void ImportTest(string input, string expectedImports)
        => Assert.StartsWith(expectedImports + "\n\n#[derive(", RustTestUtils.Parse(input));

    [Theory]
    [InlineData("{}")]
    [InlineData("[{}]")]
    [InlineData("[{}, {}]")]
    internal void EmptyRootTest(string input)
        => Assert.Equal(string.Empty, RustTestUtils.Parse(input));

    [Theory]
    [InlineData("1")]
    [InlineData("[]")]
    [InlineData("[1, 2]")]
    [InlineData("""[{"id":1},{"id":2,"extra":true}]""")]
    internal void InvalidRootTest(string input)
    {
        var expectedException = Assert.Throws<InvalidOperationException>(() => Json2Sharp.Parse(input, Language.Kotlin));
        var actualException = Assert.Throws<InvalidOperationException>(() => Json2Sharp.Parse(input, Language.Rust));

        Assert.Equal(expectedException.Message, actualException.Message);
    }
}
