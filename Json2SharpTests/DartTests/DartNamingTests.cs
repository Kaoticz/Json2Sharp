using Json2SharpLib;
using Json2SharpLib.Enums;

namespace Json2SharpTests.DartTests;

public sealed class DartNamingTests
{
    [Theory]
    [InlineData("name", "name")]
    [InlineData("foo_bar", "fooBar")]
    [InlineData("foo-bar baz", "fooBarBaz")]
    [InlineData("FooBar", "fooBar")]
    [InlineData("FOO_BAR", "fooBar")]
    [InlineData("_id", "id")]
    [InlineData("$ref", "ref")]
    // Names that would be private
    [InlineData("1st", "field1st")]
    [InlineData("_2024", "field2024")]
    // Characters that are not valid in identifiers
    [InlineData("café", "cafe")]
    [InlineData("cafe\u0301", "cafe")]
    [InlineData("Été", "ete")]
    [InlineData("a日b", "aB")]
    [InlineData("a🚀b", "aB")]
    [InlineData("a\u0663b", "aB")]
    // Names without usable characters
    [InlineData("", "field")]
    [InlineData("_", "field")]
    [InlineData("!!", "field")]
    [InlineData("日本", "field")]
    // Reserved words
    [InlineData("class", "classValue")]
    [InlineData("Class", "classValue")]
    [InlineData("null", "nullValue")]
    // Built-in identifiers and contextual keywords can be the name of a member
    [InlineData("get", "get")]
    [InlineData("static", "static")]
    [InlineData("required", "required")]
    [InlineData("await", "await")]
    [InlineData("async", "async")]
    // Types that start in lowercase
    [InlineData("int", "intValue")]
    [InlineData("double", "doubleValue")]
    [InlineData("bool", "boolValue")]
    [InlineData("num", "numValue")]
    [InlineData("dynamic", "dynamicValue")]
    [InlineData("string", "string")]
    // Members of all objects
    [InlineData("hashCode", "hashCodeValue")]
    [InlineData("runtime_type", "runtimeTypeValue")]
    [InlineData("toString", "toStringValue")]
    [InlineData("noSuchMethod", "noSuchMethodValue")]
    // Members and variables of the generated code
    [InlineData("from_json", "fromJsonValue")]
    [InlineData("toJson", "toJsonValue")]
    [InlineData("json", "json")]
    [InlineData("instance", "instance")]
    [InlineData("copyWith", "copyWith")]
    internal void FieldNameTest(string key, string expectedName)
        => Assert.Equal(expectedName, Assert.Single(DartTestUtils.GetFields(DartTestUtils.ParseKeys(null, key))).Name);

    [Theory]
    [InlineData("fooBar,fooBar2", "foo_bar", "fooBar")]
    [InlineData("field,field2,field3", "", "field", "!!")]
    [InlineData("classValue,classValue2", "class", "classValue")]
    [InlineData("cafe,cafe2", "café", "cafe")]
    internal void FieldClashTest(string expectedNames, params string[] keys)
        => Assert.Equal(expectedNames.Split(','), DartTestUtils.GetFields(DartTestUtils.ParseKeys(null, keys)).Select(x => x.Name));

    [Theory]
    [InlineData("""{"some_type":{"x":1},"xs":[{"y":1}],"ms":{"1":{"z":1}}}""", "Root{SomeType someType,List<XsItem> xs,Map<String, MsItem> ms} SomeType{int x} XsItem{int y} MsItem{int z}")]
    [InlineData("""{"1st":{"x":1},"café":{"y":1},"日本":[{"z":1}]}""", "Root{Type1st field1st,Cafe cafe,List<Item> field} Type1st{int x} Cafe{int y} Item{int z}")]
    [InlineData("""{"!!":{"x":1}}""", "Root{RootType field} RootType{int x}")]
    // Types of the core library and of the annotations
    [InlineData("""{"string":{"x":1},"map":{"y":1},"json_key":{"z":1}}""", "Root{RootString string,RootMap map,RootJsonKey jsonKey} RootString{int x} RootMap{int y} RootJsonKey{int z}")]
    [InlineData("""{"function":{"x":1},"class":{"y":1}}""", "Root{RootFunction function,Class classValue} RootFunction{int x} Class{int y}")]
    internal void TypeNameTest(string input, string expectedTypes)
        => Assert.Equal(expectedTypes, DartTestUtils.Summarize(DartTestUtils.Parse(input)));

    [Theory]
    // Members cannot hide a type used by their class, or have the name of their class
    [InlineData("""{"a":{"b":1},"b":{"a":{"c":1}}}""", "Root{a a2,b b2} a{int b} b{ba a} ba{int c}")]
    [InlineData("""{"a":{"a":1}}""", "Root{a a2} a{int a2}")]
    [InlineData("""{"static":{"x":1},"_c":{"y":1}}""", "Root{Rootstatic static,Root_c c} Rootstatic{int x} Root_c{int y}")]
    internal void CustomHandlerTest(string input, string expectedTypes)
        => Assert.Equal(expectedTypes, DartTestUtils.Summarize(DartTestUtils.Parse(input, new() { TypeNameHandler = static x => x.JsonName })));

    [Fact]
    internal void AllReservedNamesTest()
    {
        string[] names =
        [
            "assert", "break", "case", "catch", "class", "const", "continue", "default", "do", "else", "enum", "extends", "false", "final",
            "finally", "for", "if", "in", "is", "new", "null", "rethrow", "return", "super", "switch", "this", "throw", "true", "try", "var",
            "void", "while", "with",
            "abstract", "as", "covariant", "deferred", "dynamic", "export", "extension", "external", "factory", "Function", "get", "implements",
            "import", "interface", "late", "library", "mixin", "operator", "part", "required", "set", "static", "typedef",
            "String", "int", "double", "num", "bool", "Object", "DateTime", "List", "Map", "MapEntry", "Never", "Null", "Type", "Iterable",
            "JsonKey", "JsonSerializable", "json", "instance", "e", "k", "_", "_a", "é", ""
        ];

        Assert.All(names, x => Assert.False(Json2Sharp.GetLanguageRules(DartTestUtils.ToOptions()).IsValidTypeName(x), x));

        // These words can be the name of a type.
        Assert.All(["await", "yield", "async", "type", "when", "sealed", "a$", "$a"], x => Assert.True(Json2Sharp.GetLanguageRules(DartTestUtils.ToOptions()).IsValidTypeName(x), x));
    }

    [Theory]
    // Members of the generated code
    [InlineData(DartSerializationLibrary.DartConvert, "fromJson", "fromJsonValue")]
    [InlineData(DartSerializationLibrary.DartConvert, "toJson", "toJsonValue")]
    [InlineData(DartSerializationLibrary.None, "fromJson", "fromJson")]
    [InlineData(DartSerializationLibrary.None, "toJson", "toJson")]
    [InlineData(DartSerializationLibrary.None, "hashCode", "hashCodeValue")]
    internal void LibraryFieldNameTest(DartSerializationLibrary library, string key, string expectedName)
        => Assert.Equal(expectedName, Assert.Single(DartTestUtils.GetFields(DartTestUtils.ParseKeys(new() { SerializationLibrary = library }, key))).Name);

    [Theory]
    [InlineData(DartSerializationLibrary.DartConvert, "json", "item", "item2", "key", "value3", "toJson")]
    internal void LibraryTypeNameTest(DartSerializationLibrary library, params string[] names)
    {
        var rules = Json2Sharp.GetLanguageRules(DartTestUtils.ToOptions(new() { SerializationLibrary = library }));

        Assert.All(names, x => Assert.False(rules.IsValidTypeName(x), x));
        Assert.All(names, x => Assert.True(Json2Sharp.GetLanguageRules(DartTestUtils.ToOptions(new() { SerializationLibrary = DartSerializationLibrary.None })).IsValidTypeName(x), x));

        // The names that are only used by other libraries are available.
        Assert.True(Json2Sharp.GetLanguageRules(DartTestUtils.ToOptions(new() { SerializationLibrary = DartSerializationLibrary.None })).IsValidTypeName("JsonKey"));
    }

    [Theory]
    [InlineData("it's", @"it\'s")]
    [InlineData("a\"b", "a\"b")]
    [InlineData(@"a\b", @"a\\b")]
    [InlineData("$a ${b}", @"\$a \${b}")]
    [InlineData("a\nb\tc\rd", @"a\nb\tc\rd")]
    [InlineData("a\0b\u007f\u2028\ufeff", @"a\u0000b\u007f\u2028\ufeff")]
    [InlineData("é日🚀", "é日🚀")]
    internal void EscapingTest(string key, string expectedLiteral)
        => Assert.Contains($"@JsonKey(name: '{expectedLiteral}')\n", DartTestUtils.ParseKeys(null, key));

    [Theory]
    [InlineData("Root", "root")]
    [InlineData("Person", "person")]
    [InlineData("MyType", "my_type")]
    [InlineData("my_type", "my_type")]
    [InlineData("$", "root")]
    internal void InferredFileNameTest(string rootName, string expectedName)
        => Assert.Contains($"\npart '{expectedName}.g.dart';\n", DartTestUtils.Parse("""{"a":1}""", objectName: rootName));

    [Theory]
    [InlineData("my-file", "my-file")]
    [InlineData("My File", "My File")]
    [InlineData("it's $5", @"it\'s \$5")]
    internal void FileNameTest(string fileName, string expectedName)
        => Assert.Contains($"\npart '{expectedName}.g.dart';\n", DartTestUtils.Parse("""{"a":1}""", new() { FileName = fileName }));

    [Fact]
    internal void DefaultLibraryTest()
        => Assert.Equal(DartSerializationLibrary.JsonSerializable, DartTestUtils.ToOptions().DartOptions.SerializationLibrary);
}
