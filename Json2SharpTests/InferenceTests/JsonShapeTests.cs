using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Emitters.Rust;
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
    // HasFraction, FitsSingle, RequiresDecimal
    [InlineData(false, true, false, "1", "-1")]
    [InlineData(true, true, false, "16777216", "1.5")]
    [InlineData(true, false, false, "16777217", "1.5")]
    [InlineData(true, false, false, "0.123456789", "1.5")]
    [InlineData(true, false, true, "7.9228162514264337593543950335", "1.5", "1")]
    [InlineData(true, false, false, "7.9228162514264337593543950335", "1e300")]
    [InlineData(true, false, false, "7.9228162514264337593543950335", "79228162514264337593543950336")]
    [InlineData(true, false, false, "1.23456789012345678901E+300")]
    internal void NumberTest(bool hasFraction, bool fitsSingle, bool requiresDecimal, params string[] samples)
    {
        foreach (var orderedSamples in new[] { samples, samples.Reverse() })
        {
            var numbers = new NumberSamples();

            foreach (var sample in orderedSamples)
                numbers.Add(JsonElement.Parse(sample));

            Assert.Equal(hasFraction, numbers.HasFraction);
            Assert.Equal(fitsSingle, numbers.FitsSingle);
            Assert.Equal(requiresDecimal, numbers.RequiresDecimal);
        }
    }

    /// <summary>
    /// Infers a type that fits all samples.
    /// </summary>
    private static InferredObject? Infer(params string[] samples)
    {
        var shape = new JsonShape(new RustRules(static x => x));

        foreach (var sample in samples)
            shape.Add(JsonElement.Parse(sample));

        return shape.ToObject("Root");
    }
}
