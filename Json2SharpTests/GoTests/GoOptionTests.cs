using Json2SharpLib;
using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.GoTests;

public sealed class GoOptionTests
{
    private static readonly Json2SharpGoOptions _unexported = new() { Visibility = GoVisibility.Unexported };

    [Fact]
    internal void DefaultTest()
    {
        var options = new Json2SharpGoOptions();
        Assert.Equal((GoStructTag.Json, GoVisibility.Exported, "main"), (options.StructTag, options.Visibility, options.PackageName));
    }

    [Fact]
    internal void NoTagsTest()
    {
        const string expectedOutput = """
            package main

            type Root struct {
            	LongName []int
            	AB       int
            	Field    string
            	Field2   *Child
            }

            type Child struct {
            	X *int
            }
            """;

        // There are no comments, so all columns are aligned.
        OutputUtils.AssertOutput(
            expectedOutput,
            GoTestUtils.Parse("""{"long_name":[1],"a,b":1,"":"a","-":null,"-":{"x":null,"x":1}}""", new() { StructTag = GoStructTag.None, TypeNameHandler = static _ => "Child" })
        );
    }

    [Fact]
    internal void NoTagsSharingTest()
    {
        // Without tags, there is no difference between keys that can be missing and values that can be null.
        const string input = """{"a":{"item":[{"x":1},{}]},"b":{"item":[{"x":1},{"x":null}]}}""";

        Assert.Contains("BItemItem", GoTestUtils.Parse(input));
        Assert.DoesNotContain("BItemItem", GoTestUtils.Parse(input, new() { StructTag = GoStructTag.None }));
    }

    [Fact]
    internal void CombinedOptionsTest()
    {
        const string expectedOutput = """
            package models

            import "time"

            type urlInfo struct {
              UserID userID
              At     *time.Time
            }

            type userID struct {
              X int
            }
            """;

        var options = new Json2SharpGoOptions()
        {
            StructTag = GoStructTag.None,
            Visibility = GoVisibility.Unexported,
            PackageName = "models",
            IndentationPaddingCharacter = IndentationCharacterType.Space,
            IndentationCharacterAmount = 2
        };

        OutputUtils.AssertOutput(expectedOutput, GoTestUtils.Parse("""[{"user_id":{"x":1},"at":"2024-05-19T01:23:10Z"},{"user_id":{"x":1}}]""", options, "URLInfo"));
    }

    [Theory]
    [InlineData("main")]
    [InlineData("models")]
    [InlineData("myModels_2")]
    [InlineData("_models")]
    [InlineData("__")]
    [InlineData("日本")]
    [InlineData("string")]
    [InlineData("time")]
    internal void PackageNameTest(string name)
        => Assert.StartsWith($"package {name}\n\nimport \"time\"\n", GoTestUtils.Parse("""{"a":"2024-05-19T01:23:10Z"}""", new() { PackageName = name }));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("_")]
    [InlineData("type")]
    [InlineData("package")]
    [InlineData("1a")]
    [InlineData("my-models")]
    [InlineData("a.b")]
    [InlineData("a\n")]
    [InlineData("a\u0301")]
    [InlineData("a\ud83d")]
    internal void InvalidPackageNameTest(string? name)
    {
        var exception = Assert.Throws<ArgumentException>(() => new Json2SharpGoOptions() { PackageName = name! });

        Assert.Equal(nameof(Json2SharpGoOptions.PackageName), exception.ParamName);
        Assert.StartsWith($"\"{name}\" is not a valid package name in Go. ", exception.Message);
    }

    [Theory]
    [InlineData("Root", "root")]
    [InlineData("root", "root")]
    [InlineData("MyType", "myType")]
    [InlineData("My_Type", "my_Type")]
    [InlineData("URLInfo", "urlInfo")]
    [InlineData("ID", "id")]
    [InlineData("HTTPServer", "httpServer")]
    [InlineData("HTTPSServer", "httpsServer")]
    [InlineData("UIDesign", "uiDesign")]
    [InlineData("UTF8Text", "utf8Text")]
    [InlineData("Identity", "identity")]
    [InlineData("Été", "été")]
    [InlineData("日本", "日本")]
    [InlineData("_Root", "_Root")]
    [InlineData("𝒜", "_𝒜")] // There is no lowercase form
    internal void UnexportedRootTest(string name, string expectedName)
    {
        Assert.Contains($"\ntype {expectedName} struct {{\n\tA int", GoTestUtils.Parse("""{"a":1}""", _unexported, name));
        Assert.Contains($"\ntype {name} struct {{\n\tA int", GoTestUtils.Parse("""{"a":1}""", null, name));
    }

    [Theory]
    [InlineData("String")]
    [InlineData("Type")]
    [InlineData("Main")]
    [InlineData("Init")]
    [InlineData("Time")]
    [InlineData("UUID")]
    [InlineData("Uuid")]
    [InlineData("string")]
    internal void UnexportedReservedRootTest(string name)
    {
        var exception = Assert.Throws<ArgumentException>(() => GoTestUtils.Parse("""{"a":1}""", _unexported, name));

        Assert.Equal("objectName", exception.ParamName);
        Assert.StartsWith($"\"{name}\" is not a valid type name in Go. ", exception.Message);
        Assert.False(Json2Sharp.GetLanguageRules(GoTestUtils.ToOptions(_unexported)).IsValidTypeName(name));
    }

    [Theory]
    [InlineData("""{"api_url":{"x":1},"userID":[{"y":1}],"id":{"1":{"z":1}}}""", "root{APIURL:apiURL,UserID:[]userIDItem,ID:map[string]idItem} apiURL{X:int} userIDItem{Y:int} idItem{Z:int}")]
    // Names that are already unexported
    [InlineData("""{"日本":{"x":1},"1st":[{"y":1}]}""", "root{X日本:日本,X1st:[]_1stItem} 日本{X:int} _1stItem{Y:int}")]
    // Reserved names
    [InlineData("""{"string":{"x":1},"time":{"y":1},"type":{"z":1},"!!":{"w":1}}""", "root{String:rootString,Time:rootTime,Type:rootType,Field:rootType2} rootString{X:int} rootTime{Y:int} rootType{Z:int} rootType2{W:int}")]
    [InlineData("""{"main":{"init":{"x":1}}}""", "root{Main:rootMain} rootMain{Init:rootMainInit} rootMainInit{X:int}")]
    // Clashes
    [InlineData("""{"root":{"x":1}}""", "root{Root:rootRoot} rootRoot{X:int}")]
    [InlineData("""{"a":{"id":{"x":1}},"b":{"id":{"y":1}}}""", "root{A:a,B:b} a{ID:id} id{X:int} b{ID:bID} bID{Y:int}")]
    [InlineData("""{"ID":{"a":{"x":1}},"a":{"y":1}}""", "root{ID:id,A:rootA} id{A:a} a{X:int} rootA{Y:int}")]
    internal void UnexportedNestedNameTest(string input, string expectedTypes)
        => Assert.Equal(expectedTypes, GoTestUtils.Summarize(GoTestUtils.Parse(input, _unexported)));

    [Theory]
    [InlineData("Foo")]
    [InlineData("foo")]
    [InlineData("URLInfo")]
    [InlineData("1st")]
    [InlineData("_a")]
    [InlineData("")]
    internal void CustomHandlerTest(string handlerResult)
    {
        const string input = """{"a":[{"x":1}]}""";
        var exportedOutput = GoTestUtils.Parse(input, new() { TypeNameHandler = _ => handlerResult });
        var unexportedOutput = GoTestUtils.Parse(input, _unexported with { TypeNameHandler = _ => handlerResult });

        // Only the root is different.
        Assert.Equal(exportedOutput.Replace("type Root ", "type root "), unexportedOutput);
    }

    [Fact]
    internal void CustomHandlerPrefixTest()
    {
        // The parent is exported because of the handler, but the default name of its child must not be.
        const string input = """{"parent":{"string":{"x":1}}}""";
        var output = GoTestUtils.Parse(input, _unexported with { TypeNameHandler = static x => (x.JsonName is "parent") ? "Parent" : x.DefaultName });

        Assert.Equal("root{Parent:Parent} Parent{String:parentString} parentString{X:int}", GoTestUtils.Summarize(output));
    }
}
