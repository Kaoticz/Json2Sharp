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
    internal void DartConvertTest()
    {
        const string expectedOutput = """
            class Root {
              final int id;
              final List<ItemsItem> items;

              const Root({
                required this.id,
                required this.items,
              });

              factory Root.fromJson(Map<String, dynamic> json) {
                return Root(
                  id: json['id'] as int,
                  items: (json['items'] as List<dynamic>).map((item) => ItemsItem.fromJson(item as Map<String, dynamic>)).toList(),
                );
              }

              Map<String, dynamic> toJson() {
                return {
                  'id': id,
                  'items': items.map((item) => item.toJson()).toList(),
                };
              }
            }

            class ItemsItem {
              final String? name;
              final double? price;

              const ItemsItem({
                required this.name,
                this.price,
              });

              factory ItemsItem.fromJson(Map<String, dynamic> json) {
                return ItemsItem(
                  name: json['name'] as String?,
                  price: (json['price'] as num?)?.toDouble(),
                );
              }

              Map<String, dynamic> toJson() {
                return {
                  'name': name,
                  'price': price,
                };
              }
            }
            """;

        OutputUtils.AssertOutput(expectedOutput, DartTestUtils.Parse(_input, new() { SerializationLibrary = DartSerializationLibrary.DartConvert }));
    }

    [Theory]
    // Values that need no conversion
    [InlineData("true", "json['v'] as bool", "v")]
    [InlineData("\"a\"", "json['v'] as String", "v")]
    [InlineData("null", "json['v']", "v")]
    [InlineData("""[1,"a"]""", "json['v'] as List<dynamic>", "v")]
    // Values that need a conversion
    [InlineData("1.5", "(json['v'] as num).toDouble()", "v")]
    [InlineData("\"2024-05-19\"", "DateTime.parse(json['v'] as String)", "v.toIso8601String()")]
    [InlineData("""{"x":1}""", "V.fromJson(json['v'] as Map<String, dynamic>)", "v.toJson()")]
    // Containers
    [InlineData("[1]", "(json['v'] as List<dynamic>).map((item) => item as int).toList()", "v")]
    [InlineData("""{"1":1}""", "(json['v'] as Map<String, dynamic>).map((key, value) => MapEntry(key, value as int))", "v")]
    [InlineData("""{"1":[null]}""", "(json['v'] as Map<String, dynamic>).map((key, value) => MapEntry(key, value as List<dynamic>))", "v")]
    [InlineData(
        """["2024-05-19",null]""",
        "(json['v'] as List<dynamic>).map((item) => item == null ? null : DateTime.parse(item as String)).toList()",
        "v.map((item) => item?.toIso8601String()).toList()"
    )]
    [InlineData(
        """[[{"x":1}]]""",
        "(json['v'] as List<dynamic>).map((item) => (item as List<dynamic>).map((item2) => VItem.fromJson(item2 as Map<String, dynamic>)).toList()).toList()",
        "v.map((item) => item.map((item2) => item2.toJson()).toList()).toList()"
    )]
    [InlineData(
        """{"1":[{"2":{"x":1}},null],"2":null}""",
        "(json['v'] as Map<String, dynamic>).map((key, value) => MapEntry(key, (value as List<dynamic>?)?.map((item2) => (item2 as Map<String, dynamic>?)?.map((key3, value3) => MapEntry(key3, VItem.fromJson(value3 as Map<String, dynamic>)))).toList()))",
        "v.map((key, value) => MapEntry(key, value?.map((item2) => item2?.map((key3, value3) => MapEntry(key3, value3.toJson()))).toList()))"
    )]
    internal void ConversionTest(string value, string expectedReadCode, string expectedWriteCode)
    {
        var output = DartTestUtils.Parse($$"""{"v":{{value}}}""", new() { SerializationLibrary = DartSerializationLibrary.DartConvert });

        Assert.Contains($"\n      v: {expectedReadCode},\n", output);
        Assert.Contains($"\n      'v': {expectedWriteCode},\n", output);
        Assert.DoesNotContain("import", output);
    }

    [Theory]
    [InlineData("1", "json['v'] as int?", "v")]
    [InlineData("1.5", "(json['v'] as num?)?.toDouble()", "v")]
    [InlineData("\"2024-05-19\"", "json['v'] == null ? null : DateTime.parse(json['v'] as String)", "v?.toIso8601String()")]
    [InlineData("""{"x":1}""", "json['v'] == null ? null : V.fromJson(json['v'] as Map<String, dynamic>)", "v?.toJson()")]
    [InlineData("[1]", "(json['v'] as List<dynamic>?)?.map((item) => item as int).toList()", "v")]
    [InlineData("[null]", "json['v'] as List<dynamic>?", "v")]
    internal void NullableConversionTest(string value, string expectedReadCode, string expectedWriteCode)
    {
        foreach (var other in new[] { """{"v":null}""", """{"w":1}""" })
        {
            var output = DartTestUtils.Parse($$"""[{"v":{{value}}},{{other}}]""", new() { SerializationLibrary = DartSerializationLibrary.DartConvert });

            Assert.Contains($"\n      v: {expectedReadCode},\n", output);
            Assert.Contains($"\n      'v': {expectedWriteCode},\n", output);
        }
    }

    [Fact]
    internal void FreezedPrimaryTest()
    {
        const string expectedOutput = """
            import 'package:freezed_annotation/freezed_annotation.dart';

            part 'root.freezed.dart';
            part 'root.g.dart';

            @freezed
            @JsonSerializable(explicitToJson: true)
            class const Root({
              @JsonKey(name: 'id') required final int id,
              @JsonKey(name: 'items') required final List<ItemsItem> items,
            }) with _$Root {
              factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);

              Map<String, dynamic> toJson() => _$RootToJson(this);
            }

            @freezed
            @JsonSerializable()
            class const ItemsItem({
              @JsonKey(name: 'name') required final String? name,
              @JsonKey(name: 'price') final double? price,
            }) with _$ItemsItem {
              factory ItemsItem.fromJson(Map<String, dynamic> json) => _$ItemsItemFromJson(json);

              Map<String, dynamic> toJson() => _$ItemsItemToJson(this);
            }
            """;

        var options = new Json2SharpDartOptions() { SerializationLibrary = DartSerializationLibrary.Freezed };

        OutputUtils.AssertOutput(expectedOutput, DartTestUtils.Parse(_input, options));
        OutputUtils.AssertOutput(
            expectedOutput.Replace("@freezed", "@unfreezed").Replace("class const ", "class ").Replace(" final ", " var "),
            DartTestUtils.Parse(_input, options with { IsMutable = true })
        );
    }

    [Fact]
    internal void FreezedFactoryTest()
    {
        const string expectedOutput = """
            import 'package:freezed_annotation/freezed_annotation.dart';

            part 'root.freezed.dart';
            part 'root.g.dart';

            @freezed
            abstract class Root with _$Root {
              // ignore: invalid_annotation_target
              @JsonSerializable(explicitToJson: true)
              const factory Root({
                @JsonKey(name: 'id') required int id,
                @JsonKey(name: 'items') required List<ItemsItem> items,
              }) = _Root;

              factory Root.fromJson(Map<String, dynamic> json) => _$RootFromJson(json);
            }

            @freezed
            abstract class ItemsItem with _$ItemsItem {
              const factory ItemsItem({
                @JsonKey(name: 'name') required String? name,
                @JsonKey(name: 'price') double? price,
              }) = _ItemsItem;

              factory ItemsItem.fromJson(Map<String, dynamic> json) => _$ItemsItemFromJson(json);
            }
            """;

        var options = new Json2SharpDartOptions() { SerializationLibrary = DartSerializationLibrary.Freezed, FreezedClassStyle = DartFreezedClassStyle.FactoryConstructor };

        OutputUtils.AssertOutput(expectedOutput, DartTestUtils.Parse(_input, options));
        OutputUtils.AssertOutput(expectedOutput.Replace("@freezed", "@unfreezed").Replace("const ", string.Empty), DartTestUtils.Parse(_input, options with { IsMutable = true }));
    }

    [Fact]
    internal void FreezedClassStyleIsIgnoredTest()
    {
        foreach (var library in Enum.GetValues<DartSerializationLibrary>().Where(x => x is not DartSerializationLibrary.Freezed))
        {
            var options = new Json2SharpDartOptions() { SerializationLibrary = library };
            Assert.Equal(DartTestUtils.Parse(_input, options), DartTestUtils.Parse(_input, options with { FreezedClassStyle = DartFreezedClassStyle.FactoryConstructor }));
        }
    }

    [Fact]
    internal void DartMappableTest()
    {
        const string expectedOutput = """
            import 'package:dart_mappable/dart_mappable.dart';

            part 'root.mapper.dart';

            @MappableClass()
            class Root with RootMappable {
              @MappableField(key: 'id')
              final int id;

              @MappableField(key: 'items')
              final List<ItemsItem> items;

              const Root({
                required this.id,
                required this.items,
              });
            }

            @MappableClass()
            class ItemsItem with ItemsItemMappable {
              @MappableField(key: 'name')
              final String? name;

              @MappableField(key: 'price')
              final double? price;

              const ItemsItem({
                required this.name,
                this.price,
              });
            }
            """;

        OutputUtils.AssertOutput(expectedOutput, DartTestUtils.Parse(_input, new() { SerializationLibrary = DartSerializationLibrary.DartMappable }));
    }

    [Fact]
    internal void DartMappableInvalidKeyTest()
    {
        const string expectedOutput = """
            import 'package:dart_mappable/dart_mappable.dart';

            part 'root.mapper.dart';

            @MappableClass()
            class Root with RootMappable {
              // The key "a\'b" cannot be mapped by dart_mappable.

              @MappableField(key: 'c')
              final int c;

              // The key "d\ne" cannot be mapped by dart_mappable.

              @MappableField(key: 'f')
              final F f;

              const Root({
                required this.c,
                required this.f,
              });
            }

            @MappableClass()
            class F with FMappable {
              // The key "\'" cannot be mapped by dart_mappable.

              const F();
            }
            """;

        const string input = """{"a'b":1,"c":1,"d\ne":1,"f":{"'":1}}""";

        OutputUtils.AssertOutput(expectedOutput, DartTestUtils.Parse(input, new() { SerializationLibrary = DartSerializationLibrary.DartMappable }));

        // The other libraries have no such limit.
        Assert.All(
            Enum.GetValues<DartSerializationLibrary>().Where(x => x is not DartSerializationLibrary.DartMappable),
            x => Assert.DoesNotContain("cannot be mapped", DartTestUtils.Parse(input, new() { SerializationLibrary = x }))
        );
    }

    [Fact]
    internal void PlainTest()
    {
        const string expectedOutput = """
            class Root {
              final int id;
              final List<ItemsItem> items;

              const Root({
                required this.id,
                required this.items,
              });
            }

            class ItemsItem {
              final String? name;
              final double? price;

              const ItemsItem({
                required this.name,
                this.price,
              });
            }
            """;

        OutputUtils.AssertOutput(expectedOutput, DartTestUtils.Parse(_input, new() { SerializationLibrary = DartSerializationLibrary.None }));
    }

    [Theory]
    [InlineData(DartSerializationLibrary.JsonSerializable)]
    [InlineData(DartSerializationLibrary.DartConvert)]
    [InlineData(DartSerializationLibrary.DartMappable)]
    [InlineData(DartSerializationLibrary.None)]
    internal void MutabilityTest(DartSerializationLibrary library)
    {
        var output = DartTestUtils.Parse(_input, new() { SerializationLibrary = library });
        var mutableOutput = DartTestUtils.Parse(_input, new() { SerializationLibrary = library, IsMutable = true });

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
        var input = $$"""{"v":{{value}}}""";
        var annotation = (isExplicit) ? "@JsonSerializable(explicitToJson: true)" : "@JsonSerializable()";
        var options = new Json2SharpDartOptions() { SerializationLibrary = DartSerializationLibrary.Freezed };

        Assert.Contains($"{annotation}\nclass Root ", DartTestUtils.Parse(input));
        Assert.Contains($"{annotation}\nclass const Root(", DartTestUtils.Parse(input, options));

        // The library adds the annotation if it has no options.
        var factoryOutput = DartTestUtils.Parse(input, options with { FreezedClassStyle = DartFreezedClassStyle.FactoryConstructor });
        Assert.Equal(isExplicit, factoryOutput.Contains($"  {annotation}\n  const factory Root(", StringComparison.Ordinal));
        Assert.Equal(isExplicit, factoryOutput.Contains("@JsonSerializable", StringComparison.Ordinal));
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
