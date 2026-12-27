using Json2SharpLib;
using Json2SharpLib.Enums;
using Json2SharpLib.Models;

namespace Json2SharpTests.InferenceTests;

/// <summary>
/// Tests the options that turn off the detection of special text.
/// </summary>
public sealed class TextDetectionTests
{
    private const string _input = """
        {
            "day": "2024-05-19",
            "local": "2024-05-19T01:23:10",
            "instant": "2024-05-19T01:23:10Z",
            "guid": "6c33ac26-953b-46bf-8a5d-a34e1b99e5df",
            "duration": "01:23:10",
            "period": "PT1H30M",
            "days": [ [ "2024-05-19" ] ],
            "guids": [ [ "6c33ac26-953b-46bf-8a5d-a34e1b99e5df" ] ],
            "durations": [ [ "01:23:10" ] ],
            "periods": [ [ "PT1H30M" ] ],
            "text": "a"
        }
        """;

    private static readonly bool[] _boolValues = [true, false];

    /// <summary>
    /// The options of each target and the text that only its output has when a kind of text is detected.
    /// </summary>
    private static readonly Dictionary<string, (Func<bool, bool, bool, Json2SharpOptions> CreateOptions, string[] Dates, string[] Guids, string[] Durations, string PlainMember)> _targets = new()
    {
        ["C# record"] = (
            static (x, y, z) => new() { CSharpOptions = new() { DetectDates = x, DetectGuids = y, DetectDurations = z } },
            ["DateTimeOffset Day", "DateTimeOffset Local", "DateTimeOffset Instant", "DateTimeOffset[][] Days"],
            ["Guid Guid", "Guid[][] Guids"],
            ["TimeSpan Duration", "TimeSpan[][] Durations"],
            "string {0},"
        ),
        ["C# class"] = (
            static (x, y, z) => new() { CSharpOptions = new() { TargetType = CSharpObjectType.Class, DetectDates = x, DetectGuids = y, DetectDurations = z } },
            ["DateTimeOffset Day", "DateTimeOffset Local", "DateTimeOffset Instant", "DateTimeOffset[][] Days"],
            ["Guid Guid", "Guid[][] Guids"],
            ["TimeSpan Duration", "TimeSpan[][] Durations"],
            "string {0} {{"
        ),
        ["Java record"] = (
            static (x, y, z) => CreateJavaOptions(true, x, y, z),
            ["import java.time.OffsetDateTime;", "import java.time.LocalDate;", "import java.time.LocalDateTime;", "LocalDate day,", "LocalDateTime local,", "OffsetDateTime instant,", "List<List<LocalDate>> days"],
            ["import java.util.UUID;", "UUID guid,", "List<List<UUID>> guids"],
            ["import java.time.Duration;", "Duration period,", "List<List<Duration>> periods"],
            "String {0},"
        ),
        ["Java class"] = (
            static (x, y, z) => CreateJavaOptions(false, x, y, z),
            ["import java.time.OffsetDateTime;", "import java.time.LocalDate;", "import java.time.LocalDateTime;", "LocalDate day;", "LocalDateTime local;", "OffsetDateTime instant;", "List<List<LocalDate>> days"],
            ["import java.util.UUID;", "UUID guid;", "List<List<UUID>> guids"],
            ["import java.time.Duration;", "Duration period;", "List<List<Duration>> periods"],
            "String {0};"
        ),
        ["Kotlin"] = (
            static (x, y, z) => CreateKotlinOptions(KotlinxTypeHandling.Contextual, x, y, z),
            ["import java.time.OffsetDateTime", "import java.time.LocalDate\n", "import java.time.LocalDateTime\n", "day: @Contextual LocalDate,", "local: @Contextual LocalDateTime,", "instant: @Contextual OffsetDateTime,", "days: List<List<@Contextual LocalDate>>"],
            ["import java.util.UUID", "guid: @Contextual UUID", "guids: List<List<@Contextual UUID>>"],
            ["import java.time.Duration", "period: @Contextual Duration", "periods: List<List<@Contextual Duration>>"],
            "{0}: String,"
        ),
        // Dates and durations are already text
        ["Kotlin built-in"] = (
            static (x, y, z) => CreateKotlinOptions(KotlinxTypeHandling.BuiltIn, x, y, z),
            [],
            ["import kotlin.uuid.Uuid", "guid: Uuid", "guids: List<List<Uuid>>"],
            [],
            "{0}: String,"
        ),
        ["Python"] = (
            static (x, y, _) => new() { TargetLanguage = Language.Python, PythonOptions = new() { DetectDates = x, DetectGuids = y } },
            ["from datetime import datetime", "day: datetime", "instant: datetime", "days: list[list[datetime]]"],
            ["from uuid import UUID", "guid: UUID", "guids: list[list[UUID]]"],
            [],
            "{0}: str\n"
        ),
        ["Pydantic"] = (
            static (x, y, _) => new() { TargetLanguage = Language.Python, PythonOptions = new() { TargetType = PythonObjectType.Pydantic, DetectDates = x, DetectGuids = y } },
            ["from datetime import datetime", "day: Annotated[datetime,", "days: Annotated[list[list[datetime]],"],
            ["from uuid import UUID", "guid: Annotated[UUID,", "guids: Annotated[list[list[UUID]],"],
            [],
            "{0}: Annotated[str,"
        ),
        ["Rust"] = (
            static (x, y, _) => new() { TargetLanguage = Language.Rust, RustOptions = new() { DetectDates = x, DetectGuids = y } },
            ["use chrono::", "day: NaiveDate,", "local: NaiveDateTime,", "instant: DateTime<FixedOffset>,", "days: Vec<Vec<NaiveDate>>,"],
            ["use uuid::Uuid;", "guid: Uuid,", "guids: Vec<Vec<Uuid>>,"],
            [],
            "{0}: String,"
        ),
        // Everything is already text
        ["Rust miniserde"] = (
            static (x, y, _) => new() { TargetLanguage = Language.Rust, RustOptions = new() { SerializationFramework = RustSerializationFramework.Miniserde, DetectDates = x, DetectGuids = y } },
            [],
            [],
            [],
            "{0}: String,"
        ),
        ["Rust plain"] = (
            static (x, y, _) => new() { TargetLanguage = Language.Rust, RustOptions = new() { SerializationFramework = RustSerializationFramework.None, DetectDates = x, DetectGuids = y } },
            ["use chrono::", "day: NaiveDate,", "local: NaiveDateTime,", "instant: DateTime<FixedOffset>,", "days: Vec<Vec<NaiveDate>>,"],
            ["use uuid::Uuid;", "guid: Uuid,", "guids: Vec<Vec<Uuid>>,"],
            [],
            "{0}: String,"
        ),
        // Everything is already text
        ["TypeScript interface"] = (
            static (x, y, _) => new() { TargetLanguage = Language.TypeScript, TypeScriptOptions = new() { DetectDates = x, DetectGuids = y } },
            [],
            [],
            [],
            "{0}: string;"
        ),
        ["TypeScript type alias"] = (
            static (x, y, _) => new() { TargetLanguage = Language.TypeScript, TypeScriptOptions = new() { TargetType = TypeScriptObjectType.TypeAlias, DetectDates = x, DetectGuids = y } },
            [],
            [],
            [],
            "{0}: string;"
        ),
        ["Zod"] = (
            static (x, y, _) => new() { TargetLanguage = Language.TypeScript, TypeScriptOptions = new() { TargetType = TypeScriptObjectType.Zod, DetectDates = x, DetectGuids = y } },
            ["day: z.iso.date(),", "local: z.iso.datetime({ local: true }),", "instant: z.iso.datetime({ offset: true }),", "days: z.array(z.array(z.iso.date())),"],
            ["guid: z.guid(),", "guids: z.array(z.array(z.guid())),"],
            [],
            "{0}: z.string(),"
        ),
        // Only timestamps with an offset have a type
        ["Go"] = (
            static (x, y, _) => new() { TargetLanguage = Language.Go, GoOptions = new() { DetectDates = x, DetectGuids = y } },
            ["\"time\"\n", "Instant   time.Time "],
            ["\"uuid\"\n", "GUID      uuid.UUID ", "Guids     [][]uuid.UUID "],
            [],
            "{0,-9} string "
        ),
        ["Go without tags"] = (
            static (x, y, _) => new() { TargetLanguage = Language.Go, GoOptions = new() { StructTag = GoStructTag.None, DetectDates = x, DetectGuids = y } },
            ["\"time\"\n", "Instant   time.Time\n"],
            ["\"uuid\"\n", "GUID      uuid.UUID\n", "Guids     [][]uuid.UUID\n"],
            [],
            "{0,-9} string\n"
        ),
        // GUIDs are always text
        ["Dart"] = (
            static (x, y, _) => new() { TargetLanguage = Language.Dart, DartOptions = new() { DetectDates = x, DetectGuids = y } },
            ["DateTime day;", "DateTime local;", "DateTime instant;", "List<List<DateTime>> days;"],
            [],
            [],
            "String {0};"
        ),
        // Everything is already text
        ["JSDoc"] = (
            static (x, y, _) => new() { TargetLanguage = Language.JavaScript, JavaScriptOptions = new() { DetectDates = x, DetectGuids = y } },
            [],
            [],
            [],
            "{0}: string;"
        ),
        ["JSDoc properties"] = (
            static (x, y, _) => new() { TargetLanguage = Language.JavaScript, JavaScriptOptions = new() { JsDocLayout = JsDocLayout.Property, DetectDates = x, DetectGuids = y } },
            [],
            [],
            [],
            "{{string}} {0}\n"
        ),
        ["JavaScript Zod"] = (
            static (x, y, _) => new() { TargetLanguage = Language.JavaScript, JavaScriptOptions = new() { TargetType = JavaScriptObjectType.Zod, DetectDates = x, DetectGuids = y } },
            ["day: z.iso.date(),", "local: z.iso.datetime({ local: true }),", "instant: z.iso.datetime({ offset: true }),", "days: z.array(z.array(z.iso.date())),"],
            ["guid: z.guid(),", "guids: z.array(z.array(z.guid())),"],
            [],
            "{0}: z.string(),"
        )
    };

    public static MatrixTheoryData<string, bool, bool, bool> Data
        => new(_targets.Keys, _boolValues, _boolValues, _boolValues);

    [Theory]
    [MemberData(nameof(Data))]
    internal void SwitchTest(string target, bool detectDates, bool detectGuids, bool detectDurations)
    {
        var (createOptions, dates, guids, durations, plainMember) = _targets[target];
        var output = Json2Sharp.Parse(_input, createOptions(detectDates, detectGuids, detectDurations)).ReplaceLineEndings("\n");

        AssertDetection(dates, detectDates, "day", "local", "instant");
        AssertDetection(guids, detectGuids, "guid");
        AssertDetection(durations, detectDurations, "duration", "period");
        AssertDetection([], false, "text");

        void AssertDetection(string[] snippets, bool isDetected, params string[] members)
        {
            Assert.All(snippets, x => Assert.Equal(isDetected, output.Contains(x, StringComparison.Ordinal)));

            if (isDetected)
                return;

            // The members of C# are written in another casing.
            Assert.All(members.Where(x => x is not "text"), x => Assert.Contains(string.Format(plainMember, x), output, StringComparison.OrdinalIgnoreCase));
        }
    }

    [Theory]
    [MemberData(nameof(Targets))]
    internal void DefaultTest(string target)
        => Assert.Equal(Json2Sharp.Parse(_input, _targets[target].CreateOptions(true, true, true)), Json2Sharp.Parse(_input, CreateDefaultOptions(target)));

    [Fact]
    internal void MiniserdeSwitchTest()
    {
        var createOptions = _targets["Rust miniserde"].CreateOptions;
        var expectedOutput = Json2Sharp.Parse(_input, createOptions(true, true, true));

        Assert.All([(true, false), (false, true), (false, false)], x => Assert.Equal(expectedOutput, Json2Sharp.Parse(_input, createOptions(x.Item1, x.Item2, true))));
    }

    public static TheoryData<string> Targets
        => new(_targets.Keys);

    /// <summary>
    /// Gets the options of a target without setting any of the switches.
    /// </summary>
    private static Json2SharpOptions CreateDefaultOptions(string target)
    {
        return target switch
        {
            "C# record" => new(),
            "C# class" => new() { CSharpOptions = new() { TargetType = CSharpObjectType.Class } },
            "Java record" => new() { TargetLanguage = Language.Java },
            "Java class" => new() { TargetLanguage = Language.Java, JavaOptions = new() { UseRecord = false } },
            "Kotlin" => new() { TargetLanguage = Language.Kotlin },
            "Kotlin built-in" => new() { TargetLanguage = Language.Kotlin, KotlinOptions = new() { KotlinxTypeHandling = KotlinxTypeHandling.BuiltIn } },
            "Python" => new() { TargetLanguage = Language.Python },
            "Pydantic" => new() { TargetLanguage = Language.Python, PythonOptions = new() { TargetType = PythonObjectType.Pydantic } },
            "Rust miniserde" => new() { TargetLanguage = Language.Rust, RustOptions = new() { SerializationFramework = RustSerializationFramework.Miniserde } },
            "Rust plain" => new() { TargetLanguage = Language.Rust, RustOptions = new() { SerializationFramework = RustSerializationFramework.None } },
            "TypeScript interface" => new() { TargetLanguage = Language.TypeScript },
            "TypeScript type alias" => new() { TargetLanguage = Language.TypeScript, TypeScriptOptions = new() { TargetType = TypeScriptObjectType.TypeAlias } },
            "Zod" => new() { TargetLanguage = Language.TypeScript, TypeScriptOptions = new() { TargetType = TypeScriptObjectType.Zod } },
            "Go" => new() { TargetLanguage = Language.Go },
            "Go without tags" => new() { TargetLanguage = Language.Go, GoOptions = new() { StructTag = GoStructTag.None } },
            "Dart" => new() { TargetLanguage = Language.Dart },
            "JSDoc" => new() { TargetLanguage = Language.JavaScript },
            "JSDoc properties" => new() { TargetLanguage = Language.JavaScript, JavaScriptOptions = new() { JsDocLayout = JsDocLayout.Property } },
            "JavaScript Zod" => new() { TargetLanguage = Language.JavaScript, JavaScriptOptions = new() { TargetType = JavaScriptObjectType.Zod } },
            _ => new() { TargetLanguage = Language.Rust }
        };
    }

    private static Json2SharpOptions CreateJavaOptions(bool useRecord, bool detectDates, bool detectGuids, bool detectDurations)
    {
        return new()
        {
            TargetLanguage = Language.Java,
            JavaOptions = new() { UseRecord = useRecord, DetectDates = detectDates, DetectGuids = detectGuids, DetectDurations = detectDurations }
        };
    }

    private static Json2SharpOptions CreateKotlinOptions(KotlinxTypeHandling typeHandling, bool detectDates, bool detectGuids, bool detectDurations)
    {
        return new()
        {
            TargetLanguage = Language.Kotlin,
            KotlinOptions = new() { KotlinxTypeHandling = typeHandling, DetectDates = detectDates, DetectGuids = detectGuids, DetectDurations = detectDurations }
        };
    }
}
