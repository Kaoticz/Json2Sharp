![Json2Sharp](https://raw.githubusercontent.com/Kaoticz/Json2Sharp/main/Json2SharpApp/Assets/json2sharp-cli-logo-adaptive.svg)

*Life is too short to map data by hand*

[![NuGet Downloads][Nuget-Downloads]][Nuget-Url]
[![NuGet Badge][Nuget-Badge]][Nuget-Url]

---

Json2Sharp is a CLI application that converts a JSON object to a class definition (or an equivalent for the target language).

## Quick start

Pipe JSON data directly into Json2Sharp.

```bash
$ curl -s https://api.isevenapi.xyz/api/iseven/6 | json2sharp
using System.Text.Json.Serialization;

public sealed record Root(
    [property: JsonPropertyName("ad")] string Ad,
    [property: JsonPropertyName("iseven")] bool Iseven
);
```

Or pass the JSON data to the `--json`/`-j` option.

```bash
$ json2sharp -j "{ \"ad\": \"Some ad here\", \"iseven\": false }"
using System.Text.Json.Serialization;

public sealed record Root(
    [property: JsonPropertyName("ad")] string Ad,
    [property: JsonPropertyName("iseven")] bool Iseven
);
```

Or tell it to use a file as input.

```bash
$ json2sharp -i IsEven.json
using System.Text.Json.Serialization;

public sealed record IsEven(
    [property: JsonPropertyName("ad")] string Ad,
    [property: JsonPropertyName("iseven")] bool Iseven
);
```

You can also save the result to a file.

```bash
$ curl -s https://api.isevenapi.xyz/api/iseven/6 | json2sharp -o IsEven.cs
$ cat IsEven.cs
using System.Text.Json.Serialization;

public sealed record IsEven(
    [property: JsonPropertyName("ad")] string Ad,
    [property: JsonPropertyName("iseven")] bool Iseven
);
```

For additional options, please visit the [wiki](https://github.com/Kaoticz/Json2Sharp/wiki).

[Nuget-Badge]: https://img.shields.io/nuget/v/json2sharp-cli.svg?label=NuGet
[Nuget-Downloads]: https://img.shields.io/nuget/dt/json2sharp-cli
[Nuget-Url]: https://www.nuget.org/packages/json2sharp-cli
