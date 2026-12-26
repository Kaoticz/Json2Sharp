using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.GoTests;

public sealed class GoStructTests
{
    [Fact]
    internal void LayoutTest()
    {
        const string input = """
            {
                "id": "6c33ac26-953b-46bf-8a5d-a34e1b99e5df", "created_at": "2024-05-19T01:23:10Z",
                "items": [ { "name": "a", "price": 1.5 }, { "name": null } ]
            }
            """;

        const string expectedOutput = """
            package main

            import (
            	"time"
            	"uuid"
            )

            type Root struct {
            	ID        uuid.UUID   `json:"id"`
            	CreatedAt time.Time   `json:"created_at"`
            	Items     []ItemsItem `json:"items"`
            }

            type ItemsItem struct {
            	Name  *string  `json:"name"`
            	Price *float64 `json:"price,omitzero"`
            }
            """;

        OutputUtils.AssertOutput(expectedOutput, GoTestUtils.Parse(input));
        OutputUtils.AssertOutput(expectedOutput, GoTestUtils.Parse($"[{input}]"));
    }

    [Theory]
    [InlineData("1", "")]
    [InlineData("\"2024-05-19\"", "")]
    [InlineData("""["2024-05-19T01:23:10Z","a"]""", "")]
    [InlineData("\"2024-05-19T01:23:10Z\"", "import \"time\"\n\n")]
    [InlineData("""[{"b":[[null,"2024-05-19T01:23:10Z"]]}]""", "import \"time\"\n\n")]
    [InlineData("""{"1":"6c33ac26-953b-46bf-8a5d-a34e1b99e5df"}""", "import \"uuid\"\n\n")]
    [InlineData("""{"b":"6c33ac26-953b-46bf-8a5d-a34e1b99e5df","c":"2024-05-19T01:23:10Z"}""", "import (\n\t\"time\"\n\t\"uuid\"\n)\n\n")]
    internal void ImportTest(string value, string expectedImports)
        => Assert.StartsWith($"package main\n\n{expectedImports}type Root struct {{\n", GoTestUtils.Parse($$"""{"v":{{value}}}"""));

    [Theory]
    [MemberData(nameof(OutputUtils.Indentations), MemberType = typeof(OutputUtils))]
    internal void IndentationTest(IndentationCharacterType character, int amount, string expectedPadding)
    {
        var options = new Json2SharpGoOptions() { IndentationPaddingCharacter = character, IndentationCharacterAmount = amount };
        var lines = GoTestUtils.Parse("""{"a":"2024-05-19T01:23:10Z","b":"6c33ac26-953b-46bf-8a5d-a34e1b99e5df","":1}""", options).Split('\n');

        Assert.Contains($"{expectedPadding}\"time\"", lines);
        Assert.Contains($"{expectedPadding}A time.Time `json:\"a\"`", lines);
        Assert.Contains($"{expectedPadding}// The key \"\" cannot be mapped by a struct tag.", lines);
    }

    [Fact]
    internal void DefaultIndentationTest()
    {
        var options = new Json2SharpGoOptions();

        Assert.Equal((IndentationCharacterType.Tab, 1), (options.IndentationPaddingCharacter, options.IndentationCharacterAmount));

        // The amount and the character are independent.
        Assert.Equal(1, new Json2SharpGoOptions() { IndentationPaddingCharacter = IndentationCharacterType.Space }.IndentationCharacterAmount);

        // The defaults of the other languages are the same as before.
        var rustOptions = new Json2SharpRustOptions();
        Assert.Equal((IndentationCharacterType.Space, 4), (rustOptions.IndentationPaddingCharacter, rustOptions.IndentationCharacterAmount));
    }

    [Theory]
    [InlineData("Name", "Name")]
    [InlineData("a b", "a b")]
    [InlineData(" ", " ")]
    [InlineData("a:b;c", "a:b;c")]
    [InlineData("<&>", "<&>")]
    [InlineData("--", "--")]
    [InlineData("omitzero", "omitzero")]
    [InlineData("é日🚀", "é日🚀")]
    // Characters that are not visible
    [InlineData("a\nb\tc\rd", @"a\nb\tc\rd")]
    [InlineData("a\0b\u001f\u007f", @"a\u0000b\u001f\u007f")]
    [InlineData("a\u202e\ufeff\u2028", @"a\u202e\ufeff\u2028")]
    // This name would exclude the field without an option
    [InlineData("-", "-,omitzero")]
    internal void TagTest(string key, string expectedTag)
    {
        var output = GoTestUtils.ParseKeys(key);

        Assert.Equal($"json:\"{expectedTag}\"", Assert.Single(GoTestUtils.GetFields(output)).Tag);
        Assert.DoesNotContain("//", output);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("a\"b", @"a\""b")]
    [InlineData("it's", "it's")]
    [InlineData("a`b", "a`b")]
    [InlineData(@"a\b", @"a\\b")]
    [InlineData("a,b", "a,b")]
    [InlineData(",", ",")]
    [InlineData("a,\r\n\u2028b", @"a,\r\n\u2028b")]
    internal void InvalidTagTest(string key, string expectedKey)
    {
        var output = GoTestUtils.ParseKeys(key);

        Assert.Contains($"{{\n\t// The key \"{expectedKey}\" cannot be mapped by a struct tag.\n\t", output);
        Assert.Equal("json:\"-\"", Assert.Single(GoTestUtils.GetFields(output)).Tag);
    }

    [Fact]
    internal void InvalidTagOfMissingKeyTest()
        => Assert.Contains("\tAB *int `json:\"-\"`", GoTestUtils.Parse("""[{"a,b":1},{}]"""));

    [Fact]
    internal void AlignmentTest()
    {
        // The columns are measured in characters and restart after comments.
        const string input = """{"été":1,"名":[1.5],"long_name":true,"a,b":1,"c":"text","d'e":[true],"long_name_2":{"1":1}}""";
        const string expectedOutput = """
            package main

            type Root struct {
            	Été      int       `json:"été"`
            	X名       []float64 `json:"名"`
            	LongName bool      `json:"long_name"`
            	// The key "a,b" cannot be mapped by a struct tag.
            	AB int    `json:"-"`
            	C  string `json:"c"`
            	// The key "d'e" cannot be mapped by a struct tag.
            	DE        []bool         `json:"-"`
            	LongName2 map[string]int `json:"long_name_2"`
            }
            """;

        OutputUtils.AssertOutput(expectedOutput, GoTestUtils.Parse(input));
    }
}
