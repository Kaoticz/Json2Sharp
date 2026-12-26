using Json2SharpLib;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Models;

namespace Json2SharpTests.CompilerTests.Infrastructure;

/// <summary>
/// Represents generated code that must be accepted by a compiler.
/// </summary>
/// <param name="Id">The name that isolates this code from the others. It is a valid identifier in all languages.</param>
/// <param name="Description">The input and the options used to generate the code.</param>
/// <param name="Code">The code, with normalized line endings.</param>
/// <param name="TestCase">The input.</param>
/// <param name="Options">The parsing options.</param>
internal sealed record GeneratedCode(string Id, string Description, string Code, TestCase TestCase, Json2SharpOptions Options)
{
    /// <summary>
    /// The text all identifiers start with.
    /// </summary>
    public const string IdPrefix = "generated";

    /// <summary>
    /// Inputs that are not part of the test data because they only matter to the compilers.
    /// </summary>
    private static readonly TestCase[] _extraCases =
    [
        TestCase.FromJson(
            "Missing and null keys",
            """
            {
                "items": [
                    { "id": 1, "tag": { "x": 1.5 }, "at": "2024-05-19T01:23:10Z", "guid": "6c33ac26-953b-46bf-8a5d-a34e1b99e5df", "big": 18446744073709551616 },
                    { "id": null, "list": [ [ "00:00:01", null ], null ], "any": [ 1, "a" ] }
                ]
            }
            """
        ),
        TestCase.FromJson(
            "Clashing and reserved names",
            """
            {
                "a": { "item": { "x": 1 } }, "b": { "item": { "y": 2 } }, "root": { "z": 1 },
                "string": { "x": 1 }, "list": { "x": 2 }, "object": { "x": 1.5 }, "any": { "x": "a" }, "data": { "x": true }, "uuid": { "x": null },
                "contextual": { "a1": 1 }, "json_element": { "a2": 1 }, "json_primitive": { "a3": 1 }, "nullable": { "a4": 1 }, "nonnull": { "a5": 1 },
                "id": "6c33ac26-953b-46bf-8a5d-a34e1b99e5df", "many": [ 18446744073709551616 ], "nothing": null,
                "fooBar": 1, "foo_bar": 2, "class": 1, "Class": 2, "self": 1, "hashCode": 1, "toString": 1, "equals": 1, "clone": 1,
                "dictionary": { "x": { "1": 1 } }, "map": { "x": { "1": 1.5 } }, "hash_map": { "x": { "1": "a" } }, "std": { "a6": 1 }, "box": { "a7": 1 },
                "model_config": 1, "from_json": 1, "": 1, "!!": { "x": 1 }, "1st": { "y": 1 }
            }
            """
        ),
        TestCase.FromJson(
            "Identical types",
            """
            {
                "author": { "id": 1, "tag": { "x": 1 } }, "category": { "tag": { "x": 2 }, "id": 2 }, "label": { "x": 3 },
                "books": [ { "writer": { "id": 1, "tag": { "x": 1 } }, "chapters": [ [ { "x": 1 } ] ] } ]
            }
            """
        ),
        TestCase.FromJson(
            "Dictionaries",
            """
            {
                "named": { "a1": { "x": 1 }, "b2": { "x": null } }, "named_unknown": { "a": 1, "b": "c" }, "named_empty": {},
                "items": [
                    { "named": { "a1": { "x": 1 } }, "list": { "1": [ { "2": [ "2024-05-19", null ] }, null ], "2": null } },
                    { "named": null, "numbers": { "1": 1.5 } }
                ]
            }
            """
        ),
        TestCase.FromJson(
            "Special text in containers",
            """
            {
                "datetime": "2024-05-19", "uuid": "6c33ac26-953b-46bf-8a5d-a34e1b99e5df", "cls": "2024-05-19T01:23:10.1234567Z", "json_dict": 1,
                "dates": [ [ "2024-05-19T01:23" ], [], null, [ null, "2024-05-19T01:23:10+02:00" ] ],
                "guids": { "1": [ "6c33ac26-953b-46bf-8a5d-a34e1b99e5df", null ], "2": null },
                "deep": { "1": { "2": [ { "3": { "at": "2024-05-19" } } ] } },
                "xs": [ { "at": "2024-05-19", "y": { "z": 1 }, "ys": [ { "z": 1 } ] }, { "at": null, "y": null, "ys": [ null ] }, {} ]
            }
            """
        ),
        TestCase.FromJson(
            "Names of variables",
            """{"cls":{"a":1},"json_dict":{"b":1},"data":[{"c":1}],"item":[[{"d":1}]],"item2":{"e":1},"key":{"1":{"f":1}},"value":{"1":{"2":{"g":1}}}}"""
        ) with { TypeNameHandler = static x => x.JsonName },
        TestCase.FromJson("Escaped names", """{"a\"b":1,"c\\d":2,"e$f":3,"${g}":4,"h\ni\r\t":5,"j\u0001k\u2028":6,"l'm":7,"n\\u0041":8}"""),
        .. new[] { "my-file", "class", "2024", "string", "list", "my.data.v2", "café-日本", "---" }
            .Select(x => TestCase.FromJson($"File named {x}", """{"a":{"x":1}}""") with { ObjectName = x, IsFileName = true })
    ];

    /// <summary>
    /// Converts all inputs to code, with all of the specified options. Code that is repeated is only returned once.
    /// </summary>
    /// <typeparam name="T">The type of the options.</typeparam>
    /// <param name="variants">The options and the text that describes them.</param>
    /// <param name="optionsFactory">Creates the parsing options for a type name handler.</param>
    /// <returns>The generated code.</returns>
    public static IReadOnlyList<GeneratedCode> Generate<T>(IEnumerable<(string Description, T Options)> variants, Func<T, Func<TypeNameContext, string>, Json2SharpOptions> optionsFactory)
    {
        return
        [
            .. TestCase.ReadAll()
                .Concat(_extraCases)
                .SelectMany(
                    _ => variants,
                    (testCase, variant) => (
                        Description: $"input: {testCase.Name}; options: {variant.Description}",
                        TestCase: testCase,
                        Options: optionsFactory(variant.Options, testCase.TypeNameHandler)
                    )
                )
                .Select(x => (x.Description, Code: GenerateCode(x.TestCase, x.Options), x.TestCase, x.Options))
                .DistinctBy(x => x.Code)
                .Select((x, index) => new GeneratedCode($"{IdPrefix}{index}", x.Description, x.Code, x.TestCase, x.Options))
        ];
    }

    /// <summary>
    /// Converts an input to code, with normalized line endings.
    /// </summary>
    /// <param name="testCase">The input.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>The generated code.</returns>
    public static string GenerateCode(TestCase testCase, Json2SharpOptions options)
        => Json2Sharp.Parse(GetRootName(testCase, options), testCase.Input, options).ReplaceLineEndings("\n");

    /// <summary>
    /// Gets the name of the root type.
    /// </summary>
    /// <param name="testCase">The input.</param>
    /// <param name="options">The parsing options.</param>
    /// <returns>The name of the root type.</returns>
    public static string GetRootName(TestCase testCase, Json2SharpOptions options)
    {
        return (testCase.IsFileName)
            ? TypeNaming.ToRootName(testCase.ObjectName, Json2Sharp.GetLanguageRules(options))
            : testCase.ObjectName;
    }
}
