using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Emitters.Rust;
using Json2SharpLib.Models.LanguageOptions;
using System.Text.Json;

namespace Json2SharpTests.InferenceTests;

public sealed class JsonShapeTests
{
    [Theory]
    // Always present
    [InlineData(false, false, """{"v":1}""", """{"v":2}""")]
    // Null, but always present
    [InlineData(true, false, """{"v":1}""", """{"v":null}""")]
    [InlineData(true, false, """{"v":null}""", """{"v":null}""")]
    // Missing
    [InlineData(true, true, """{"v":1}""", "{}")]
    [InlineData(true, true, "{}", """{"v":1}""")]
    [InlineData(true, true, """{"v":null}""", "{}")]
    // Repeated in one object and missing from the other
    [InlineData(false, false, """{"v":1,"v":2}""")]
    [InlineData(true, true, """{"v":1,"v":2}""", "{}")]
    internal void MissingAndNullKeysTest(bool isNullable, bool canBeMissing, params string[] samples)
    {
        var member = Assert.Single(Infer(samples)!.Members);

        Assert.Equal(isNullable, member.Type.IsNullable);
        Assert.Equal(canBeMissing, member.CanBeMissing);
    }

    [Fact]
    internal void NestedNullabilityTest()
    {
        var type = Assert.Single(Infer("""{"v":[[1,null],null]}""", """{"v":[]}""")!.Members).Type;

        Assert.False(type.IsNullable);
        Assert.True(type.Element!.IsNullable);
        Assert.True(type.Element.Element!.IsNullable);
        Assert.Same(type.Element.Element, type.Innermost);
        Assert.Equal("i32", type.Innermost.Scalar);
    }

    [Fact]
    internal void KeyOrderTest()
        => Assert.Equal(["b", "a", "c"], Infer("""{"b":1}""", """{"a":1,"b":1}""", """{"c":1}""")!.Members.Select(x => x.JsonName));

    [Theory]
    [InlineData]
    [InlineData("{}")]
    [InlineData("{}", "{}")]
    internal void NoKeysTest(params string[] samples)
        => Assert.Null(Infer(samples));

    [Theory]
    [InlineData(true, """{"a":1,"b":"x"}""", """{"b":"y","a":2}""")]
    [InlineData(false, """{"a":1}""", """{"a":"1"}""")]
    [InlineData(false, """{"a":1}""", """{"b":1}""")]
    // Keys that look like a signature
    [InlineData(false, """{"a:i32;1:b":1}""", """{"a":1,"b":1}""")]
    internal void SignatureTest(bool isEqual, string left, string right)
        => Assert.Equal(isEqual, Infer(left)!.Signature == Infer(right)!.Signature);

    [Theory]
    // HasFraction, RequiresDecimal
    [InlineData(false, false, "1", "-1")]
    [InlineData(false, false, "9007199254740993", "1")]
    [InlineData(true, false, "16777217", "1.5")]
    [InlineData(true, false, "0.123456789", "1.5")]
    [InlineData(true, false, "123456.789")]
    [InlineData(true, false, "1234567.89")]
    [InlineData(true, false, "-0.0")]
    // Exponents
    [InlineData(true, false, "1e2", "1E2", "1.5e-7", "1.5E+3")]
    [InlineData(true, true, "1.2345678901234567890e2")]
    [InlineData(true, true, "1.2345678901234567890E2")]
    // Trailing zeros
    [InlineData(true, false, "1.50000000000000000000", "100000000000000000000")]
    // Only a decimal preserves these numbers
    [InlineData(true, true, "7.9228162514264337593543950335", "1.5", "1")]
    [InlineData(true, true, "9007199254740993", "1.5")]
    [InlineData(true, true, "12345678901234567.25")]
    // A decimal does not preserve these numbers either
    [InlineData(true, false, "7.9228162514264337593543950335", "1e300")]
    [InlineData(true, false, "7.9228162514264337593543950335", "1e-300")]
    [InlineData(true, false, "7.9228162514264337593543950335", "79228162514264337593543950336")]
    [InlineData(true, false, "1.23456789012345678901E+300")]
    [InlineData(true, false, "1e400")]
    [InlineData(true, false, "1e-99999999999999999999")]
    [InlineData(true, false, "0.1234567890123456789012345678901234567890")]
    internal void NumberTest(bool hasFraction, bool requiresDecimal, params string[] samples)
    {
        foreach (var orderedSamples in new[] { samples, samples.Reverse() })
        {
            var numbers = new NumberSamples();

            foreach (var sample in orderedSamples)
                numbers.Add(JsonElement.Parse(sample));

            Assert.Equal(hasFraction, numbers.HasFraction);
            Assert.Equal(requiresDecimal, numbers.RequiresDecimal);
        }
    }

    /// <summary>
    /// Infers a type that fits all samples.
    /// </summary>
    private static InferredObject? Infer(params string[] samples)
    {
        var shape = new JsonShape(new RustRules(new Json2SharpRustOptions()));

        foreach (var sample in samples)
            shape.Add(JsonElement.Parse(sample));

        return shape.ToObject("Root");
    }
}
