using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.KotlinTests;

public sealed class KotlinDataTests
{
    [Theory]
    [InlineData(
        KotlinSerializationAnnotation.Kotlinx,
        "import kotlinx.serialization.Serializable\nimport kotlinx.serialization.SerialName\n\n@Serializable\n",
        "@SerialName(\"some_id\") "
    )]
    [InlineData(KotlinSerializationAnnotation.Jackson, "import com.fasterxml.jackson.annotation.JsonProperty\n\n", "@JsonProperty(\"some_id\") ")]
    [InlineData(KotlinSerializationAnnotation.Gson, "import com.google.gson.annotations.SerializedName\n\n", "@SerializedName(\"some_id\") ")]
    [InlineData(
        KotlinSerializationAnnotation.Moshi,
        "import com.squareup.moshi.Json\nimport com.squareup.moshi.JsonClass\n\n@JsonClass(generateAdapter = true)\n",
        "@Json(name = \"some_id\") "
    )]
    [InlineData(KotlinSerializationAnnotation.NoAnnotation, "", "")]
    internal void SerializationAnnotationTest(KotlinSerializationAnnotation annotation, string expectedStart, string expectedAnnotation)
    {
        Assert.Equal(
            $"{expectedStart}data class Root(\n    {expectedAnnotation}val someId: Int\n)",
            KotlinTestUtils.Parse("""{"some_id":1}""", new() { SerializationAnnotation = annotation })
        );
    }

    [Theory]
    [InlineData(KotlinSerializationAnnotation.Kotlinx, "@Serializable\n")]
    [InlineData(KotlinSerializationAnnotation.Moshi, "@JsonClass(generateAdapter = true)\n")]
    internal void NestedTypeAnnotationTest(KotlinSerializationAnnotation annotation, string expectedAnnotation)
        => Assert.Contains($"\n)\n\n{expectedAnnotation}data class Thing(\n", KotlinTestUtils.Parse("""{"thing":{"id":1}}""", new() { SerializationAnnotation = annotation }));

    [Theory]
    [InlineData("\"2024-05-19T01:23:10Z\"", "OffsetDateTime", "import java.time.OffsetDateTime\n\n")]
    [InlineData("\"2024-05-19\"", "LocalDate", "import java.time.LocalDate\n\n")]
    [InlineData("\"2024-05-19T01:23:10\"", "LocalDateTime", "import java.time.LocalDateTime\n\n")]
    [InlineData("\"PT1S\"", "Duration", "import java.time.Duration\n\n")]
    [InlineData("\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"", "UUID", "import java.util.UUID\n\n")]
    [InlineData("18446744073709551616", "BigInteger", "import java.math.BigInteger\n\n")]
    [InlineData("[1]", "List<Int>", "")]
    [InlineData("null", "Any?", "")]
    internal void ImportTest(string value, string expectedType, string expectedImport)
    {
        Assert.Equal(
            $"{expectedImport}data class Root(\n    val v: {expectedType}\n)",
            KotlinTestUtils.Parse($$"""{"v":{{value}}}""", new() { SerializationAnnotation = KotlinSerializationAnnotation.NoAnnotation })
        );
    }

    [Theory]
    [InlineData("models")]
    [InlineData("Models")]
    [InlineData("com.example.my_app")]
    [InlineData("com.example.data.caf\u00e9._2")]
    internal void PackageNameTest(string name)
    {
        var options = new Json2SharpKotlinOptions() { SerializationAnnotation = KotlinSerializationAnnotation.NoAnnotation };

        foreach (var input in new[] { """{"v":1}""", """{"v":["2024-05-19"]}""" })
            Assert.Equal($"package {name}\n\n{KotlinTestUtils.Parse(input, options)}", KotlinTestUtils.Parse(input, options with { PackageName = name }));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(".")]
    [InlineData(".app")]
    [InlineData("app.")]
    [InlineData("app..models")]
    [InlineData("app models")]
    [InlineData("app-models")]
    [InlineData("app.1st")]
    [InlineData("app;")]
    [InlineData("app\n")]
    [InlineData("_")]
    [InlineData("app._")]
    [InlineData("class")]
    [InlineData("app.fun")]
    [InlineData("null.app")]
    [InlineData("app.`data`")]
    [InlineData("app.$a")]
    [InlineData("app.__")]
    internal void InvalidPackageNameTest(string name)
    {
        var exception = Assert.Throws<ArgumentException>(() => new Json2SharpKotlinOptions() { PackageName = name });

        Assert.Equal(nameof(Json2SharpKotlinOptions.PackageName), exception.ParamName);
        Assert.StartsWith($"\"{name}\" is not a valid package name in Kotlin. ", exception.Message);
    }

    [Theory]
    [InlineData("class", "`class`")]
    [InlineData("for", "`for`")]
    [InlineData("1_number", "_1Number")]
    [InlineData("some-name:colon", "someNameColon")]
    internal void MemberNameTest(string key, string expectedName)
        => Assert.Contains($"    @SerialName(\"{key}\") val {expectedName}: Int\n", KotlinTestUtils.Parse($$"""{"{{key}}":1}"""));

    [Theory]
    [MemberData(nameof(OutputUtils.Indentations), MemberType = typeof(OutputUtils))]
    internal void IndentationTest(IndentationCharacterType character, int amount, string expectedPadding)
    {
        var lines = KotlinTestUtils.Parse("""{"id":1}""", new() { IndentationPaddingCharacter = character, IndentationCharacterAmount = amount }).Split('\n');
        Assert.Contains($"{expectedPadding}@SerialName(\"id\") val id: Int", lines);
    }

    [Fact]
    internal void TypeNameHandlerTest()
    {
        var output = KotlinTestUtils.Parse("""{"some_thing":{"id":1}}""", new() { TypeNameHandler = static x => $"my_{x.JsonName}" }, "root_name");

        // The handler does not change the name of the root or of the members.
        Assert.Contains("\ndata class root_name(\n", output);
        Assert.Contains("val someThing: my_some_thing\n", output);
        Assert.Contains("\ndata class my_some_thing(\n", output);
    }
}
