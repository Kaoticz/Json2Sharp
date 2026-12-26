using Json2SharpLib.Enums;

namespace Json2SharpTests.JavaScriptTests;

public sealed class JavaScriptNamingTests
{
    [Theory]
    // Simple identifiers and reserved words
    [InlineData("name", "name")]
    [InlineData("$ref", "$ref")]
    [InlineData("_", "_")]
    [InlineData("a1", "a1")]
    [InlineData("class", "class")]
    [InlineData("constructor", "constructor")]
    [InlineData("__proto__", "__proto__")]
    // Tags accept hyphens, but inline types don't
    [InlineData("kebab-case", "\"kebab-case\"", "kebab-case")]
    [InlineData("a-", "\"a-\"", "a-")]
    [InlineData("a--1", "\"a--1\"", "a--1")]
    // Keys that tags don't accept
    [InlineData("", "\"\"", null)]
    [InlineData(" ", "\" \"", null)]
    [InlineData("-", "\"-\"", null)]
    [InlineData("-a", "\"-a\"", null)]
    [InlineData("1st", "\"1st\"", null)]
    [InlineData("a b", "\"a b\"", null)]
    [InlineData("a:b", "\"a:b\"", null)]
    [InlineData("a.b", "\"a.b\"", null)]
    [InlineData("@a", "\"@a\"", null)]
    [InlineData("a@b", "\"a@b\"", null)]
    [InlineData("{a}", "\"{a}\"", null)]
    [InlineData("[a]", "\"[a]\"", null)]
    [InlineData("a=1", "\"a=1\"", null)]
    [InlineData("a`b", "\"a`b\"", null)]
    [InlineData("a\n", "\"a\\n\"", null)]
    [InlineData("a\"b", "\"a\\\"b\"", null)]
    [InlineData("a\\b", "\"a\\\\b\"", null)]
    [InlineData("a\u0001b\u2028c", "\"a\\u0001b\\u2028c\"", null)]
    [InlineData("caf\u00e9", "\"caf\u00e9\"", null)]
    // Keys that would end the comment
    [InlineData("*/", "\"*\\u002f\"", null)]
    [InlineData("a*/b**/c", "\"a*\\u002fb**\\u002fc\"", null)]
    [InlineData("*\\/", "\"*\\\\/\"", null)]
    [InlineData("/*", "\"/*\"", null)]
    internal void KeyTest(string key, string expectedInlineKey, string? expectedTagName = "same")
    {
        var propertyOutput = JavaScriptTestUtils.ParseKeys([key, "z"], new() { JsDocLayout = JsDocLayout.Property });
        var expectedMembers = new[] { $"{expectedInlineKey}: boolean;", "z: boolean;" };

        var expectedTags = (expectedTagName is null)
            ? expectedMembers
            : [$"@property {{boolean}} {((expectedTagName is "same") ? expectedInlineKey : expectedTagName)}", "@property {boolean} z"];

        Assert.Equal(expectedMembers, JavaScriptTestUtils.GetDocMembers(JavaScriptTestUtils.ParseKeys([key, "z"])));
        Assert.Equal(expectedTags, JavaScriptTestUtils.GetDocMembers(propertyOutput));

        // The only comment is the one of the type.
        Assert.EndsWith("*/\n\nexport {};", propertyOutput[propertyOutput.IndexOf("*/", StringComparison.Ordinal)..]);
        Assert.Equal(2, propertyOutput.Split("*/").Length);
    }

    [Theory]
    [InlineData("Record")]
    [InlineData("z")]
    [InlineData("string")]
    [InlineData("typeof")]
    [InlineData("exports")]
    // JSDoc comments interpret these names as built-in types
    [InlineData("String")]
    [InlineData("Null")]
    [InlineData("Function")]
    [InlineData("array")]
    internal void ReservedHandlerResultTest(string name)
    {
        Assert.Contains($"}}}} Root{name}\n", JavaScriptTestUtils.Parse("""{"a":{"x":1}}""", new() { TypeNameHandler = _ => name }));
        Assert.Contains($"{{Object}} Root{name}\n", JavaScriptTestUtils.Parse("""{"a":{"x":1}}""", new() { TypeNameHandler = _ => name, JsDocLayout = JsDocLayout.Property }));
    }

    [Theory]
    [InlineData("Array")]
    [InlineData("Promise")]
    [InlineData("Symbol")]
    internal void UnreservedHandlerResultTest(string name)
        => Assert.Contains($"}}}} {name}\n", JavaScriptTestUtils.Parse("""{"a":{"x":1}}""", new() { TypeNameHandler = _ => name }));

    [Theory]
    [InlineData("String")]
    [InlineData("Null")]
    [InlineData("array")]
    internal void ZodHandlerResultTest(string name)
    {
        // Schemas are used by their code, not by comments, so they have the same names as in TypeScript.
        Assert.Contains($"const {name} = ", JavaScriptTestUtils.Parse("""{"a":{"x":1}}""", new() { TypeNameHandler = _ => name, TargetType = JavaScriptObjectType.Zod }));
    }

    [Fact]
    internal void LanguageNameTest()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => JavaScriptTestUtils.Parse("""{"a":{"x":1}}""", new() { TypeNameHandler = static _ => "a b" }));

        Assert.EndsWith("is not a valid type name in JavaScript.", exception.Message);
    }
}
