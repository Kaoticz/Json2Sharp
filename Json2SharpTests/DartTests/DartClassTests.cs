using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.DartTests;

public sealed class DartClassTests
{
    private const string _input = """{"id":1,"items":[{"name":"a","price":1.5},{"name":null}]}""";

    [Fact]
    internal void JsonSerializableTest()
    {
        const string expectedOutput = """
            import 'package:json_annotation/json_annotation.dart';

            part 'root.g.dart';

            @JsonSerializable(explicitToJson: true)
            class Root {
              @JsonKey(name: 'id')
              final int id;

              @JsonKey(name: 'items')
              final List<ItemsItem> items;

              const Root({
                required this.id,
                required this.items,
              });

              factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

              Map<String, dynamic> toJson() => _$RootToJson(this);
            }

            @JsonSerializable()
            class ItemsItem {
              @JsonKey(name: 'name')
              final String? name;

              @JsonKey(name: 'price')
              final double? price;

              const ItemsItem({
                required this.name,
                this.price,
              });

              factory ItemsItem.fromJson(Map<String, dynamic> json) => _$ItemsItemFromJson(json);

              Map<String, dynamic> toJson() => _$ItemsItemToJson(this);
            }
            """;

        OutputUtils.AssertOutput(expectedOutput, DartTestUtils.Parse(_input));
        OutputUtils.AssertOutput(expectedOutput, DartTestUtils.Parse($"[{_input}]"));
    }

    [Fact]
    internal void MutabilityTest()
    {
        var output = DartTestUtils.Parse(_input);
        var mutableOutput = DartTestUtils.Parse(_input, new() { IsMutable = true });

        Assert.DoesNotContain("final ", mutableOutput);
        Assert.DoesNotContain("const ", mutableOutput);
        Assert.Equal(output.Replace("final ", string.Empty).Replace("const ", string.Empty), mutableOutput);
    }

    [Theory]
    [InlineData("1", false)]
    [InlineData("[1]", false)]
    [InlineData("""["2024-05-19"]""", false)]
    [InlineData("""{"x":1}""", true)]
    [InlineData("""[[{"x":1}]]""", true)]
    [InlineData("""{"1":{"2":[null,{"x":1}]}}""", true)]
    internal void ExplicitToJsonTest(string value, bool isExplicit)
    {
        var output = DartTestUtils.Parse($$"""{"v":{{value}}}""");
        Assert.Contains((isExplicit) ? "@JsonSerializable(explicitToJson: true)\nclass Root " : "@JsonSerializable()\nclass Root ", output);
    }

    [Theory]
    [MemberData(nameof(OutputUtils.Indentations), MemberType = typeof(OutputUtils))]
    internal void IndentationTest(IndentationCharacterType character, int amount, string expectedPadding)
    {
        var lines = DartTestUtils.Parse("""{"a":1}""", new() { IndentationPaddingCharacter = character, IndentationCharacterAmount = amount }).Split('\n');

        Assert.Contains($"{expectedPadding}final int a;", lines);
        Assert.Contains($"{expectedPadding}{expectedPadding}required this.a,", lines);
    }

    [Fact]
    internal void DefaultIndentationTest()
    {
        var options = new Json2SharpDartOptions();
        Assert.Equal((IndentationCharacterType.Space, 2), (options.IndentationPaddingCharacter, options.IndentationCharacterAmount));
    }
}
