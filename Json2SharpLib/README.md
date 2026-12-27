![Json2Sharp](https://raw.githubusercontent.com/Kaoticz/Json2Sharp/main/Json2SharpLib/Assets/json2sharp-logo-adaptive.svg)

*Life is too short to map data by hand*

[![NuGet Downloads][Nuget-Downloads]][Nuget-Url]
[![NuGet Badge][Nuget-Badge]][Nuget-Url]
[![NuGet Nightly Badge][Nuget-Nightly-Badge]][Nuget-Url]

---

Json2Sharp is a library that converts a JSON object to a class definition (or an equivalent for the target language).

To perform a conversion, call the `Parse` method from the `Json2Sharp` class.

```cs
string code = Json2Sharp.Parse("Person", """{ "id": 1, "name": "John" }""");
/*
 * using System.Text.Json.Serialization;
 *
 * public sealed record Person(
 *     [property: JsonPropertyName("id")] int Id,
 *     [property: JsonPropertyName("name")] string Name
 * );
 */
```

If you have several JSON documents, pass all of them to get one type that fits every one of them.

```cs
string[] samples = ["""{ "id": 1, "name": "John" }""", """{ "id": 2, "name": null, "age": 30 }"""];
string code = Json2Sharp.Parse("Person", samples);
/*
 * using System.Text.Json.Serialization;
 *
 * public sealed record Person(
 *     [property: JsonPropertyName("id")] int Id,
 *     [property: JsonPropertyName("name")] string? Name,
 *     [property: JsonPropertyName("age")] int? Age
 * );
 */
```

You can also customize the conversion by initializing a `Json2SharpOptions` object and populating its members to suit your needs.

```cs
Json2SharpOptions options = new()
{
    TargetLanguage = Language.CSharp,
    CSharpOptions = new()
    {
        Namespace = "MyApp.Models",
        IsSealed = false,
        IsPropertyRequired = false,
        TargetType = CSharpObjectType.Class,
        SerializationAttribute = CSharpSerializationAttribute.NewtonsoftJson
    }
};

string code = Json2Sharp.Parse(className, rawJson, options);
/*
 * using Newtonsoft.Json;
 *
 * namespace MyApp.Models;
 *
 * public class Person
 * {
 *     [JsonProperty("id")]
 *     public int Id { get; init; }
 *
 *     [JsonProperty("name")]
 *     public string Name { get; init; }
 * }
 */
```

To generate code your own way, implement `ICodeEmitter` or `IMultiSampleCodeEmitter` and set it as the `CustomEmitter` of the target language. It replaces the built-in emitter, and the other settings of `Json2SharpOptions`, such as `MaxDepth`, still apply.

```cs
Json2SharpOptions options = new()
{
    CSharpOptions = new() { CustomEmitter = new MyEmitter() }
};
```

[Nuget-Badge]: https://img.shields.io/nuget/v/Json2Sharp.svg?label=NuGet
[Nuget-Downloads]: https://img.shields.io/nuget/dt/Json2Sharp
[Nuget-Nightly-Badge]: https://img.shields.io/nuget/vpre/Json2Sharp?color=00007f&label=NuGet%20Nightly
[Nuget-Url]: https://www.nuget.org/packages/Json2Sharp