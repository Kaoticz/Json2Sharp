using Json2SharpLib;
using Json2SharpLib.Models;
using System.Globalization;
using System.Numerics;
using System.Text.Json;

namespace Json2SharpTests.ApiTests;

public sealed class ParsePropertiesTests
{
    [Theory]
    // Text
    [InlineData("\"text\"", typeof(string))]
    [InlineData("\"\"", typeof(string))]
    [InlineData("\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"", typeof(Guid))]
    [InlineData("\"2024-05-19\"", typeof(DateTimeOffset))]
    [InlineData("\"2024-05-19T01:23:10Z\"", typeof(DateTimeOffset))]
    [InlineData("\"00:00:01\"", typeof(TimeSpan))]
    [InlineData("\"12:30\"", typeof(string))]
    [InlineData("\"16:9\"", typeof(string))]
    [InlineData("\"24:00:00\"", typeof(string))]
    [InlineData("\"PT1H30M\"", typeof(string))]
    [InlineData("\"1.02:03:04.5\"", typeof(TimeSpan))]
    [InlineData("\"12345\"", typeof(string))]
    [InlineData("\"-5\"", typeof(string))]
    [InlineData("\"1.2\"", typeof(string))]
    // Integers
    [InlineData("1", typeof(int))]
    [InlineData("-2147483648", typeof(int))]
    [InlineData("2147483648", typeof(uint))]
    [InlineData("-2147483649", typeof(long))]
    [InlineData("4294967296", typeof(long))]
    [InlineData("9223372036854775808", typeof(ulong))]
    [InlineData("18446744073709551616", typeof(BigInteger))]
    [InlineData("-9223372036854775809", typeof(BigInteger))]
    // Fractions
    [InlineData("1.5", typeof(double))]
    [InlineData("3.4028235E+38", typeof(double))]
    [InlineData("1.23456789012", typeof(double))]
    [InlineData("1.7976931348623157E+308", typeof(double))]
    [InlineData("123456.789", typeof(double))]
    [InlineData("1.50000000000000000000", typeof(double))]
    [InlineData("1.23456789012345678901e+300", typeof(double))]
    [InlineData("7.9228162514264337593543950335", typeof(decimal))]
    [InlineData("12345678901234567.25", typeof(decimal))]
    // Others
    [InlineData("true", typeof(bool))]
    [InlineData("false", typeof(bool))]
    [InlineData("null", typeof(object))]
    [InlineData("{}", typeof(object))]
    [InlineData("""{"a":1}""", typeof(object))]
    // Arrays
    [InlineData("[]", typeof(object[]))]
    [InlineData("[1,2]", typeof(int[]))]
    [InlineData("[[1],[2]]", typeof(int[][]))]
    [InlineData("[[1],[]]", typeof(object[]))]
    [InlineData("""[1,"a"]""", typeof(object[]))]
    [InlineData("[1,null]", typeof(object[]))]
    [InlineData("""[{"a":1},{}]""", typeof(object[]))]
    internal void TypeTest(string value, Type expectedType)
    {
        var property = Assert.Single(Parse($$"""{"key":{{value}} }"""));
        var element = Assert.Single(Parse($"[{value}]"));

        Assert.Equal("key", property.JsonName);
        Assert.Null(element.JsonName);

        foreach (var parsed in new[] { property, element })
        {
            Assert.Equal(expectedType, parsed.BclType);
            Assert.Equal(value, parsed.JsonElement.GetRawText());
        }
    }

    [Theory]
    [InlineData("de-DE")]
    [InlineData("fi-FI")]
    [InlineData("ar-SA")]
    internal void DurationCultureTest(string cultureName)
    {
        var originalCulture = CultureInfo.CurrentCulture;

        // Some systems don't have the data of all cultures, so the separators are also changed explicitly.
        var culture = new CultureInfo(cultureName, false);
        culture.NumberFormat.NumberDecimalSeparator = ",";
        culture.DateTimeFormat.TimeSeparator = ".";

        CultureInfo.CurrentCulture = culture;

        try
        {
            Assert.Equal(typeof(TimeSpan), Assert.Single(Parse("""["1.02:03:04.5"]""")).BclType);
            Assert.Equal(typeof(string), Assert.Single(Parse("""["1.02:03:04,5"]""")).BclType);
            Assert.Equal(typeof(string), Assert.Single(Parse("""["12.30"]""")).BclType);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    internal void DateWithoutOffsetTest()
    {
        // The time zone of the computer is applied to dates without an offset, which can put these ones out of range.
        var minOffset = TimeZoneInfo.Local.GetUtcOffset(DateTime.MinValue);
        var maxOffset = TimeZoneInfo.Local.GetUtcOffset(DateTime.MaxValue);

        Assert.Equal((minOffset > TimeSpan.Zero) ? typeof(DateTime) : typeof(DateTimeOffset), Parse("""["0001-01-01T00:00:00"]""")[0].BclType);
        Assert.Equal((maxOffset < TimeSpan.Zero) ? typeof(DateTime) : typeof(DateTimeOffset), Parse("""["9999-12-31T23:59:59"]""")[0].BclType);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("\"text\"")]
    [InlineData("true")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("[]")]
    internal void NoPropertiesTest(string input)
        => Assert.Empty(Parse(input));

    [Theory]
    [InlineData("""{"b":1,"a":"x"}""", "b:Int32 a:String")]
    [InlineData("""{"a":{"b":{"c":1}},"d":2}""", "a:Object(b:Object(c:Int32)) d:Int32")]
    [InlineData("""{"a":[1,2]}""", "a:Int32[](:Int32 :Int32)")]
    [InlineData("""{"a":[],"b":{}}""", "a:Object[] b:Object")]
    [InlineData("""{"a":[1,"x",null,{"b":[true]}]}""", "a:Object[](:Int32 :String :Object :Object(b:Boolean[](:Boolean)))")]
    [InlineData("""[{"a":1},[2.5]]""", ":Object(a:Int32) :Double[](:Double)")]
    [InlineData("[[[1]]]", ":Int32[][](:Int32[](:Int32))")]
    internal void ChildrenTest(string input, string expectedProperties)
    {
        Assert.Equal(expectedProperties, Describe(Parse(input)));

        static string Describe(IEnumerable<ParsedJsonProperty> properties)
            => string.Join(' ', properties.Select(x => $"{x.JsonName}:{x.BclType.Name}{((x.Children.Count is 0) ? string.Empty : $"({Describe(x.Children)})")}"));
    }

    private static IReadOnlyList<ParsedJsonProperty> Parse(string input)
        => Json2Sharp.ParseProperties(JsonElement.Parse(input));
}
