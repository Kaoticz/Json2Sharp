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
/// <param name="Checks">Additional code that uses the generated code from another file. Most languages do not need it.</param>
internal sealed record GeneratedCode(string Id, string Description, string Code, TestCase TestCase, Json2SharpOptions Options, string Checks = "")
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
                    { "id": null, "list": [ [ "00:00:01", null ], null ], "day": "2024-05-19", "local": "2024-05-19T01:23:10", "period": "PT1H30M", "any": [ 1, "a" ] }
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
                "local_date": { "a8": 1 }, "local_date_time": { "a9": 1 }, "duration": { "b1": 1 }, "day": "2024-05-19", "local": "2024-05-19T01:23:10", "period": "PT1H30M",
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
                "days": { "1": [ [ "2024-05-19", null ], null ] }, "locals": [ { "1": "2024-05-19T01:23" }, null ], "periods": [ { "1": [ "PT1H30M", null ], "2": null } ],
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
        TestCase.FromJson(
            "Keys with special characters",
            """
            {
                "-": 1, "-a": 2, "b,c": { "x": 1 }, "d`e": [ 1, null ], "f'g": "a", "": true, "@h i": 1, "é 🚀": 1, "k\u007f\ufeff": 2, "l:m;n": 3, "o ": 4,
                "zero": { "-": 0 }, "empty": { "-": "" }, "null": { "-": null }, "list": { "-": [] },
                "xs": [ { "-": 0 }, { "-": null }, { "-": 1 }, {} ], "ys": [ { "b,c": 1, "x": 1 }, { "x": 2 } ]
            }
            """
        ),
        TestCase.FromJson(
            "Missing and null keys of every type",
            """
            {
                "missing": [
                    {
                        "flag": false, "id": 0, "big": 18446744073709551615, "ratio": 0.5, "text": "", "at": "2024-05-19T01:23:10.120+02:00", "guid": "6C33AC26-953B-46BF-8A5D-A34E1B99E5DF",
                        "list": [], "map": { "1": 1 }, "child": { "x": 1 }, "mixed": 1, "empty": {}
                    },
                    { "list": [ 1 ], "map": {}, "mixed": "a" },
                    {}
                ],
                "null": [
                    {
                        "flag": false, "id": 0, "big": 18446744073709551615, "ratio": 1, "text": "", "at": "2024-05-19T01:23:10+00:00", "guid": "6c33ac26-953b-46bf-8a5d-a34e1b99e5df",
                        "list": [ 1 ], "map": { "1": 1 }, "child": { "x": 1 }, "mixed": 1, "empty": {}
                    },
                    {
                        "flag": null, "id": null, "big": null, "ratio": 2.5, "text": null, "at": null, "guid": null,
                        "list": null, "map": null, "child": null, "mixed": "a", "empty": null
                    },
                    {
                        "flag": null, "id": null, "big": null, "ratio": null, "text": null, "at": null, "guid": null,
                        "list": null, "map": null, "child": null, "mixed": null, "empty": null
                    }
                ],
                "both": [ { "flag": true, "id": 1, "list": [ 1 ], "map": { "1": 1 }, "child": { "x": 1 } }, { "flag": null, "id": null, "list": null, "map": null, "child": null }, {} ],
                "elements": [ 18446744073709551615, null ], "lists": [ [ 1 ], null, [ null ] ], "maps": { "1": { "2": [ 1.5, null ] }, "3": null, "4": { "5": null } },
                "local": "2024-05-19T01:23:10", "unknown": [ 1.0, { "a": [ null, 1e2 ] }, "2024-05-19T01:23:10.500Z" ]
            }
            """
        ),
        TestCase.FromJson(
            "Clashing initialisms",
            """
            {
                "user_id": 1, "userId": 2, "userID": 3, "url": { "x": 1 }, "URL": { "y": 2 }, "a": { "id": { "x": 1 } }, "b": { "ID": { "y": 1 } },
                "uuid": { "z": 1 }, "time": { "w": 1 }, "json": { "v": 1 }, "html_url": 1, "htmlURL": 2, "init": { "main": { "u": 1 } }, "日本": { "t": 1 }
            }
            """
        ),
        TestCase.FromJson(
            "Names used by code generators",
            """
            {
                "copyWith": 1, "toMap": 1, "toJson": 1, "fromJson": 1, "fromMap": 1, "call": 1, "freezed": 1, "identical": 1, "override": 1, "pragma": 1, "useResult": 1,
                "runtimeType": 1, "noSuchMethod": 1, "hashCode": 1, "toString": 1, "int": 1, "double": 1, "bool": 1, "num": 1, "dynamic": 1, "await": 1, "or": 1, "as": 1,
                "get": 1, "when": 1, "map": 1, "maybeMap": 1, "other": 1, "self": 1, "that": 1, "then": 1, "container": 1, "ensureInitialized": 1, "json": 1, "instance": 1, "e": 1, "k": 1,
                "a": { "a1": 1 }, "a_patterns": { "a2": 1 }, "a_copy_with": { "a3": 1 }, "a_copy_with_impl": { "a4": 1 }, "a_from_json": { "a5": 1 }, "a_mapper": { "a6": 1 },
                "a_mappable": { "a7": 1 }, "a_value_copy": { "a8": 1 }, "root_patterns": { "a9": 1 }, "root_mapper": { "b1": 1 }, "class": { "b2": 1 }, "function": { "b3": 1 },
                "json_key": { "b4": 1 }, "json_serializable": { "b5": 1 }, "mappable_class": { "b6": 1 }, "mapper_container": { "b7": 1 }, "field": { "b8": 1 }, "date_time": { "b9": 1 },
                "type": { "c1": 1 }, "map_entry": { "c2": 1 }, "t_result": { "c3": 1 }, "deep_collection_equality": { "c4": 1 }, "then_": { "c5": 1 }, "mappable": { "c6": 1 },
                "set": { "c7": 1 }, "record": { "c8": 1 }, "enum": { "c9": 1 }, "iterable": { "d1": 1 }, "data": { "d2": 1 }, "object": { "copyWith": { "toMap": 1 } }
            }
            """
        ),
        TestCase.FromJson(
            "Names of variables used by code generators",
            """
            {
                "json": { "a1": 1 }, "instance": { "a2": 1 }, "e": { "a3": 1 }, "k": { "a4": 1 }, "item": { "a5": 1 }, "value2": { "a6": 1 }, "when": { "a7": 1 }, "maybeWhen": { "a8": 1 },
                "map": { "a9": 1 }, "other": { "b1": 1 }, "self": { "b2": 1 }, "that": { "b3": 1 }, "then": { "b4": 1 }, "copyWith": { "b5": 1 }, "toJson": { "b6": 1 }, "fromJson": { "b7": 1 },
                "toMap": { "b8": 1 }, "fromMap": { "b9": 1 }, "fields": { "c1": 1 }, "id": { "c2": 1 }, "container": { "c3": 1 }, "instantiate": { "c4": 1 }, "data": { "c5": 1 },
                "ensureInitialized": { "c6": 1 }, "call": { "c7": 1 }, "identical": { "c8": 1 }, "freezed": { "c9": 1 }, "useResult": { "d1": 1 }, "x": { "x": { "x": 1 } },
                "xs": [ { "json": { "d2": 1 } } ], "at": "2024-05-19", "ys": { "1": [ { "key": { "d3": 1.5 } } ] }
            }
            """
        ) with { TypeNameHandler = static x => x.JsonName },
        .. new[] { "my-file", "class", "2024", "string", "list", "my.data.v2", "café-日本", "---" }
            .Select(x => TestCase.FromJson($"File named {x}", """{"a":{"x":1}}""") with { ObjectName = x, IsFileName = true })
    ];

    /// <summary>
    /// The inputs shared by all languages.
    /// </summary>
    public static IEnumerable<TestCase> SharedCases
        => TestCase.ReadAll().Concat(_extraCases);

    /// <summary>
    /// Converts all inputs to code, with all of the specified options. Code that is repeated is only returned once.
    /// </summary>
    /// <typeparam name="T">The type of the options.</typeparam>
    /// <param name="variants">The options and the text that describes them.</param>
    /// <param name="optionsFactory">Creates the parsing options for a type name handler.</param>
    /// <param name="languageCases">Inputs that only matter to the target language.</param>
    /// <returns>The generated code.</returns>
    public static IReadOnlyList<GeneratedCode> Generate<T>(
        IEnumerable<(string Description, T Options)> variants,
        Func<T, Func<TypeNameContext, string>, Json2SharpOptions> optionsFactory,
        params TestCase[] languageCases
    )
    {
        return
        [
            .. SharedCases
                .Concat(languageCases)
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
