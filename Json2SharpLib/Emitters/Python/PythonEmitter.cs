using Json2SharpLib.Emitters.Abstractions;
using Json2SharpLib.Emitters.Inference;
using Json2SharpLib.Enums;
using Json2SharpLib.Extensions;
using Json2SharpLib.Models.LanguageOptions;
using System.Collections.Frozen;
using System.Text;

namespace Json2SharpLib.Emitters.Python;

/// <summary>
/// Contains the logic shared by all Python emitters.
/// </summary>
/// <param name="options">The parsing options.</param>
/// <param name="isPydantic">Whether the classes are Pydantic models.</param>
/// <param name="reservedMemberNames">The member names that are not keywords, but would break the generated code.</param>
internal abstract class PythonEmitter(Json2SharpPythonOptions options, bool isPydantic, FrozenSet<string> reservedMemberNames)
    : MultiSampleCodeEmitter(new PythonRules(options.TypeNameHandler, options.UseOptional, isPydantic, reservedMemberNames))
{
    /// <summary>
    /// The text that comes before member declarations.
    /// </summary>
    protected string IndentationPadding { get; } = new(
        options.IndentationPaddingCharacter is IndentationCharacterType.Space ? ' ' : '\t',
        options.IndentationCharacterAmount
    );

    /// <summary>
    /// The import of the library the classes depend on or <see langword="null"/> if there is none.
    /// </summary>
    protected virtual string? LibraryImport
        => null;

    /// <inheritdoc />
    protected override string Emit(IReadOnlyList<InferredObject> types)
    {
        var classesBuilder = new StringBuilder();

        foreach (var type in SortByDependency(types))
        {
            if (classesBuilder.Length is not 0)
                classesBuilder.AppendLine().AppendLine();

            AppendClass(classesBuilder, type);
        }

        // Remove the last line break
        classesBuilder.Length -= Environment.NewLine.Length;

        var classes = classesBuilder.ToStringAndClear();
        var stringBuilder = new StringBuilder();

        AppendImports(stringBuilder, classes);

        return stringBuilder
            .Append(classes)
            .ToStringAndClear();
    }

    /// <summary>
    /// Appends a class declaration.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the class to.</param>
    /// <param name="type">The type to be appended.</param>
    protected abstract void AppendClass(StringBuilder stringBuilder, InferredObject type);

    /// <summary>
    /// Gets the names that should be imported from the "typing" module.
    /// </summary>
    /// <param name="classes">The code of the classes.</param>
    /// <returns>The names, in order.</returns>
    protected virtual IEnumerable<string> GetTypingImports(string classes)
        => new[] { "Optional", "Any", "Self" }.Where(x => classes.Contains((x is "Optional") ? "Optional[" : x, StringComparison.Ordinal));

    /// <summary>
    /// Appends the from_json() method.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the method to.</param>
    /// <param name="members">The members of the class and their identifiers.</param>
    /// <param name="addTypeHints">Whether the method should have type hints.</param>
    protected void AppendFromJsonMethod(StringBuilder stringBuilder, IEnumerable<(InferredMember Member, string Identifier)> members, bool addTypeHints)
    {
        stringBuilder.AppendLine();
        stringBuilder.AppendIndentedLine("@classmethod", IndentationPadding, 1);

        if (addTypeHints)
        {
            stringBuilder.AppendIndentedLine("def from_json(cls, json_dict: dict[str, Any]) -> Self:", IndentationPadding, 1);
            stringBuilder.AppendIndentedLine("data: dict[str, Any] = {", IndentationPadding, 2);
        }
        else
        {
            stringBuilder.AppendIndentedLine("def from_json(cls, json_dict):", IndentationPadding, 1);
            stringBuilder.AppendIndentedLine("data = {", IndentationPadding, 2);
        }

        foreach (var (member, identifier) in members)
        {
            var key = $"'{Rules.EscapeString(member.JsonName)}'";
            var value = (member.CanBeMissing)
                ? $"json_dict.get({key})"
                : $"json_dict[{key}]";

            stringBuilder.AppendIndentedLine($"'{identifier}': {value},", IndentationPadding, 3);
        }

        stringBuilder.AppendIndentedLine("}", IndentationPadding, 2);
        stringBuilder.AppendLine();
        stringBuilder.AppendIndentedLine("return cls(**data)", IndentationPadding, 2);
    }

    /// <summary>
    /// Appends the imports needed by the specified classes.
    /// </summary>
    /// <param name="stringBuilder">The string builder to append the imports to.</param>
    /// <param name="classes">The code of the classes.</param>
    private void AppendImports(StringBuilder stringBuilder, string classes)
    {
        if (LibraryImport is not null)
            stringBuilder.AppendLine(LibraryImport);

        var typingImports = string.Join(", ", GetTypingImports(classes));
        var datetimeImports = string.Join(", ", new[] { "datetime", "timedelta" }.Where(x => classes.Contains(x, StringComparison.Ordinal)));

        if (typingImports.Length is not 0)
            stringBuilder.AppendLine($"from typing import {typingImports}");

        if (datetimeImports.Length is not 0)
            stringBuilder.AppendLine($"from datetime import {datetimeImports}");

        if (classes.Contains("UUID", StringComparison.Ordinal))
            stringBuilder.AppendLine("from uuid import UUID");

        if (stringBuilder.Length is not 0)
            stringBuilder.AppendLine().AppendLine();
    }

    /// <summary>
    /// Sorts types so that each one comes after all types it refers to.
    /// </summary>
    /// <param name="types">The types, starting with the root.</param>
    /// <returns>The sorted types.</returns>
    private static IReadOnlyList<InferredObject> SortByDependency(IReadOnlyList<InferredObject> types)
    {
        var result = new List<InferredObject>(types.Count);
        var typesByName = types.ToDictionary(x => x.Name, StringComparer.Ordinal);

        AddWithDependencies(types[0]);

        return result;

        void AddWithDependencies(InferredObject type)
        {
            // Types can be shared by multiple parents, but should only be added once.
            if (!typesByName.Remove(type.Name, out var emittedType))
                return;

            foreach (var dependency in emittedType.Dependencies.Reverse())
                AddWithDependencies(dependency);

            result.Add(emittedType);
        }
    }
}
