# Json2Sharp Tests

| Folder | Contents |
|---|---|
| `<Language>Tests` | Focused tests for the behaviour and options of each language |
| `InferenceTests` | Tests for the behaviour shared by all languages |
| `ApiTests` | Calls every public overload, and `ParseProperties` |
| `ExpectedOutputTests` | Compares full outputs with the files in `TestData` |
| `CompilerTests` | Compiles the generated code with the compiler of each language |
| `CliTests` | Tests for the command-line interface |

```bash
dotnet test                                     # Everything
dotnet test --filter "Category!=Compilers"      # Only what doesn't need external compilers
dotnet test --filter "Category=Compilers"       # Only what needs external compilers
```

## Expected outputs

Each folder in `TestData` is a test case. It has one input, `Input.json`, and one expected file for each language and structure. They are generated with the default options of the language. Everything else, such as the other options, is covered by the focused tests.

To add a test case, create a folder with an `Input.json` and update the expected files. No code is needed.

To update the expected files after an intentional change:

```bash
JSON2SHARP_UPDATE_EXPECTED=1 dotnet test -f net11.0 --filter "FullyQualifiedName~ExpectedOutputTests"
```

The tests are reported as skipped, because the files are rewritten instead of compared. Review the changes before committing them.

## Compiler checks

All test cases are generated with all supported options, combined with each other where they interact, and compiled. C# is compiled in memory, so it is always checked. It is compiled with the implicit usings of the .NET SDK, or without them if the option that writes all usings is enabled. The other languages need these tools in `PATH`:

| Language | Tool | Minimum version |
|---|---|---|
| Dart | `dart` | 3.13 |
| Go | `go` | 1.27 |
| Java | `javac` | 16 |
| JavaScript | `node` and `npm` | 20.10 and 7 |
| Kotlin | `kotlinc` | 2.4 |
| Python | `python3` or `python` | 3.11 |
| Rust | `cargo` | 1.85 |
| TypeScript | `node` and `npm` | 20.10 and 7 |

If a tool is missing or too old, the tests of its language are skipped and the reason is shown with `--verbosity normal`. The TypeScript compiler is installed by the tests, so it is not needed in `PATH`. The Zod schemas are also used to parse the JSON data they were generated from.

The Java and Kotlin files are compiled together, each in a package of its own. If the code already has a package, it becomes part of that one. The text detected as a date or a duration is also parsed with the `java.time` type that was chosen for it, by a program that runs with `java`.

The JavaScript code is checked by the TypeScript compiler, in strict mode, with the same packages as the TypeScript tests. The generated files are never changed: other modules import their types, check that they accept the original JSON data, and check which values they reject. The Zod schemas run in Node.js as native ES modules.

The Dart code of all test cases is in a single package, because starting `build_runner` takes about 30 seconds. After running the generators, the tests only fail on errors of the analyzer, not on warnings or style hints. They also check that the JSON data is preserved when it is read into the classes and written back, with `json_serializable`, `dart:convert`, `freezed` and `dart_mappable`. Classes without serialization are only analyzed. The only accepted differences are missing keys that are written as null, dates with another text but the same instant, numbers that are equal as `double`, and the keys that `dart_mappable` does not support, which are replaced by a comment. The settings and the package cache of the user are never changed.

The Go tests only use the standard library and never access the network. They also check that gofmt doesn't change the code, and that the JSON data is preserved when it is read into the structs and written back, with both `encoding/json` and `encoding/json/v2`.

The libraries used by the generated code are downloaded the first time the tests run and are stored in `Json2SharpTests`, inside the local application data folder of the user.

## Environment variables

| Variable | Effect |
|---|---|
| `JSON2SHARP_UPDATE_EXPECTED` | `1` or `true` rewrites the expected files. It is refused in continuous integration |
| `JSON2SHARP_REQUIRE_COMPILERS` | `1` or `true` makes missing compilers and libraries fail the tests instead of skipping them |
| `JSON2SHARP_TEST_CACHE` | The folder to store the downloaded libraries in |
