using Json2SharpLib.Enums;
using Json2SharpLib.Models.LanguageOptions;

namespace Json2SharpTests.JavaTests;

public sealed class JavaDataTests
{
    private static readonly bool[] _boolValues = [true, false];

    [Theory]
    [InlineData(JavaSerializationAnnotation.Jackson, "import com.fasterxml.jackson.annotation.JsonProperty;\n\n", "@JsonProperty(\"some_id\")")]
    [InlineData(JavaSerializationAnnotation.Gson, "import com.google.gson.annotations.SerializedName;\n\n", "@SerializedName(\"some_id\")")]
    [InlineData(JavaSerializationAnnotation.Moshi, "import com.squareup.moshi.Json;\n\n", "@Json(name = \"some_id\")")]
    [InlineData(JavaSerializationAnnotation.NoAnnotation, "", "")]
    internal void SerializationAnnotationTest(JavaSerializationAnnotation annotation, string expectedImport, string expectedAnnotation)
    {
        var recordAnnotation = (expectedAnnotation.Length is 0) ? string.Empty : expectedAnnotation + ' ';
        var fieldAnnotation = (expectedAnnotation.Length is 0) ? string.Empty : $"    {expectedAnnotation}\n";

        Assert.Equal(
            $"{expectedImport}public record Root(\n    {recordAnnotation}Integer someId\n) {{}}",
            JavaTestUtils.Parse("""{"some_id":1}""", new() { SerializationAnnotation = annotation })
        );

        OutputUtils.AssertOutput(
            $$"""
            {{expectedImport}}public class Root {
            {{fieldAnnotation}}    private Integer someId;

                public Integer getSomeId() {
                    return someId;
                }

                public void setSomeId(Integer someId) {
                    this.someId = someId;
                }
            }
            """,
            JavaTestUtils.Parse("""{"some_id":1}""", new() { SerializationAnnotation = annotation, UseRecord = false })
        );
    }

    [Theory]
    [InlineData(JavaNullabilityAnnotation.Jakarta, "jakarta.annotation", "Nonnull", "Nullable")]
    [InlineData(JavaNullabilityAnnotation.JSpecify, "org.jspecify.annotations", "NonNull", "Nullable")]
    [InlineData(JavaNullabilityAnnotation.JetBrains, "org.jetbrains.annotations", "NotNull", "Nullable")]
    [InlineData(JavaNullabilityAnnotation.FindBugs, "javax.annotation", "Nonnull", "Nullable")]
    internal void NullabilityAnnotationTest(JavaNullabilityAnnotation annotation, string package, string nonNullName, string nullableName)
    {
        foreach (var (value, type, name) in new[] { ("1", "Integer", nonNullName), ("null", "Object", nullableName) })
        {
            var recordOutput = ParseMembers($$"""{"v":{{value}}}""", true, annotation);
            var classOutput = ParseMembers($$"""{"v":{{value}}}""", false, annotation);

            // The annotation that is not used must not be imported.
            Assert.StartsWith($"import {package}.{name};\n\npublic record Root(\n", recordOutput);
            Assert.StartsWith($"import {package}.{name};\n\npublic class Root {{\n", classOutput);
            Assert.Contains($"    @{name} {type} v\n", recordOutput);
            Assert.Contains($"    @{name}\n    private {type} v;\n", classOutput);
        }

        foreach (var useRecord in _boolValues)
        {
            var imports = ParseMembers("""{"a":1,"b":null}""", useRecord, annotation).Split('\n').TakeWhile(x => x.Length is not 0);
            Assert.Equal([$"import {package}.{nonNullName};", $"import {package}.{nullableName};"], imports);
        }
    }

    [Fact]
    internal void LombokTest()
    {
        Assert.Equal(
            "import lombok.NonNull;\n\npublic record Root(\n    @NonNull Integer a,\n    Object b\n) {}",
            ParseMembers("""{"a":1,"b":null}""", true, JavaNullabilityAnnotation.Lombok)
        );

        // Lombok generates the accessors.
        Assert.Equal(
            "import lombok.Data;\nimport lombok.NonNull;\n\n@Data\npublic class Root {\n    @NonNull\n    private Integer a;\n\n    private Object b;\n}",
            ParseMembers("""{"a":1,"b":null}""", false, JavaNullabilityAnnotation.Lombok)
        );

        Assert.Equal("public record Root(\n    Object b\n) {}", ParseMembers("""{"b":null}""", true, JavaNullabilityAnnotation.Lombok));
        Assert.DoesNotContain("NonNull", ParseMembers("""{"b":null}""", false, JavaNullabilityAnnotation.Lombok));
    }

    [Fact]
    internal void NoNullabilityAnnotationTest()
        => Assert.All(_boolValues, x => Assert.DoesNotContain('@', ParseMembers("""{"a":1,"b":null}""", x, JavaNullabilityAnnotation.NoAnnotation)));

    [Fact]
    internal void BothAnnotationsTest()
    {
        const string input = """[{"a":1,"b":[2]},{"a":1}]""";
        const string expectedImports = "import com.google.gson.annotations.SerializedName;\nimport jakarta.annotation.Nonnull;\nimport jakarta.annotation.Nullable;\n";

        var recordOutput = JavaTestUtils.Parse(input, new() { SerializationAnnotation = JavaSerializationAnnotation.Gson, NullabilityAnnotation = JavaNullabilityAnnotation.Jakarta });
        var classOutput = JavaTestUtils.Parse(input, new() { SerializationAnnotation = JavaSerializationAnnotation.Gson, NullabilityAnnotation = JavaNullabilityAnnotation.Jakarta, UseRecord = false });

        Assert.StartsWith($"{expectedImports}import java.util.List;\n\n", recordOutput);
        Assert.Contains("(\n    @SerializedName(\"a\") @Nonnull Integer a,\n    @SerializedName(\"b\") @Nullable List<Integer> b\n)", recordOutput);

        Assert.StartsWith($"{expectedImports}import java.util.ArrayList;\nimport java.util.List;\n\n", classOutput);
        Assert.Contains("    @SerializedName(\"a\")\n    @Nonnull\n    private Integer a;\n\n    @SerializedName(\"b\")\n    @Nullable\n    private List<Integer> b = new ArrayList<>();\n", classOutput);
    }

    [Theory]
    [InlineData("\"2024-05-19T01:23:10Z\"", "OffsetDateTime", "java.time.OffsetDateTime")]
    [InlineData("\"2024-05-19\"", "LocalDate", "java.time.LocalDate")]
    [InlineData("\"2024-05-19T01:23:10\"", "LocalDateTime", "java.time.LocalDateTime")]
    [InlineData("\"PT1S\"", "Duration", "java.time.Duration")]
    [InlineData("\"6c33ac26-953b-46bf-8a5d-a34e1b99e5df\"", "UUID", "java.util.UUID")]
    [InlineData("18446744073709551616", "BigInteger", "java.math.BigInteger")]
    [InlineData("[1]", "List<Integer>", "java.util.List")]
    internal void ImportTest(string value, string expectedType, string expectedImport)
        => Assert.Equal($"import {expectedImport};\n\npublic record Root(\n    {expectedType} v\n) {{}}", ParseMembers($$"""{"v":{{value}}}""", true, JavaNullabilityAnnotation.NoAnnotation));

    [Theory]
    [MemberData(nameof(OutputUtils.Indentations), MemberType = typeof(OutputUtils))]
    internal void IndentationTest(IndentationCharacterType character, int amount, string expectedPadding)
    {
        var recordLines = JavaTestUtils.Parse("""{"id":1}""", new() { IndentationPaddingCharacter = character, IndentationCharacterAmount = amount }).Split('\n');
        var classLines = JavaTestUtils.Parse("""{"id":1}""", new() { IndentationPaddingCharacter = character, IndentationCharacterAmount = amount, UseRecord = false }).Split('\n');

        Assert.Contains($"{expectedPadding}@JsonProperty(\"id\") Integer id", recordLines);
        Assert.Contains($"{expectedPadding}@JsonProperty(\"id\")", classLines);
        Assert.Contains($"{expectedPadding}private Integer id;", classLines);
        Assert.Contains($"{expectedPadding}public Integer getId() {{", classLines);
        Assert.Contains($"{expectedPadding}{expectedPadding}return id;", classLines);
        Assert.Contains($"{expectedPadding}{expectedPadding}this.id = id;", classLines);
    }

    [Theory]
    [InlineData("models")]
    [InlineData("Models")]
    [InlineData("com.example.my_app")]
    [InlineData("com.example.record.caf\u00e9._2")]
    internal void PackageNameTest(string name)
    {
        foreach (var useRecord in new[] { true, false })
        {
            var options = new Json2SharpJavaOptions() { UseRecord = useRecord, SerializationAnnotation = JavaSerializationAnnotation.NoAnnotation };

            foreach (var input in new[] { """{"v":1}""", """{"v":["2024-05-19"]}""" })
                Assert.Equal($"package {name};\n\n{JavaTestUtils.Parse(input, options)}", JavaTestUtils.Parse(input, options with { PackageName = name }));
        }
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
    [InlineData("app.transient")]
    [InlineData("null.app")]
    internal void InvalidPackageNameTest(string name)
    {
        var exception = Assert.Throws<ArgumentException>(() => new Json2SharpJavaOptions() { PackageName = name });

        Assert.Equal(nameof(Json2SharpJavaOptions.PackageName), exception.ParamName);
        Assert.StartsWith($"\"{name}\" is not a valid package name in Java. ", exception.Message);
    }

    [Theory]
    [InlineData(true, "public record my_some_thing(")]
    [InlineData(false, "public class my_some_thing {")]
    internal void TypeNameHandlerTest(bool useRecord, string expectedDeclaration)
    {
        var output = JavaTestUtils.Parse("""{"some_thing":{"id":1}}""", new() { UseRecord = useRecord, TypeNameHandler = static x => $"my_{x.JsonName}" }, "root_name");

        // The handler does not change the name of the root or of the members.
        Assert.Contains(" root_name", output);
        Assert.Contains("my_some_thing someThing", output);
        Assert.Contains($"\n{expectedDeclaration}\n", output);
    }

    /// <summary>
    /// Converts JSON data to Java, without serialization annotations.
    /// </summary>
    private static string ParseMembers(string input, bool useRecord, JavaNullabilityAnnotation annotation)
        => JavaTestUtils.Parse(input, new() { UseRecord = useRecord, SerializationAnnotation = JavaSerializationAnnotation.NoAnnotation, NullabilityAnnotation = annotation });
}
