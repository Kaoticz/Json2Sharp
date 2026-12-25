using Json2SharpLib.Common;
using System.Collections.Frozen;
using System.Globalization;
using System.Text;

namespace Json2SharpLib.Emitters.Rust;

/// <summary>
/// Contains methods that assign valid and unique names to Rust structs and fields.
/// </summary>
internal static class RustNaming
{
    private const string _rawIdentifierPrefix = "r#";

    /// <summary>
    /// The keywords that cannot be used as raw identifiers and can be produced by snake_case conversion.
    /// </summary>
    private static readonly FrozenSet<string> _nonRawKeywords = new[] { "self", "super", "crate" }.ToFrozenSet();

    /// <summary>
    /// The names that would hide a type or crate used by the generated code. <br />
    /// The lowercase names can only be produced by custom type name handlers.
    /// </summary>
    private static readonly FrozenSet<string> _reservedTypeNames = new[]
    {
        "Self", "String", "Vec", "Option", "Serialize", "Deserialize",
        "DateTime", "FixedOffset", "NaiveDateTime", "NaiveDate", "Uuid",
        "bool", "i32", "u32", "i64", "u64", "i128", "u128", "f32", "f64",
        "serde", "serde_json", "chrono", "uuid"
    }.ToFrozenSet();

    /// <summary>
    /// Assigns the final name of all structs reachable from <paramref name="root"/>.
    /// </summary>
    /// <param name="root">The root struct. Its name is not changed.</param>
    /// <returns>The structs that should be emitted, in order.</returns>
    public static IReadOnlyList<RustStruct> AssignStructNames(RustStruct root)
    {
        var structs = new List<RustStruct>() { root };
        var usedNames = new HashSet<string>(StringComparer.Ordinal) { root.Name };
        var namesBySignature = new Dictionary<string, string>(StringComparer.Ordinal);

        AssignNestedNames(root);

        return structs;

        void AssignNestedNames(RustStruct parent)
        {
            foreach (var nested in parent.Fields.Select(x => x.Type.Struct).OfType<RustStruct>())
            {
                if (namesBySignature.TryGetValue(nested.Signature, out var sharedName))
                {
                    nested.Name = sharedName;
                    continue;
                }

                nested.Name = GetUniqueTypeName(nested.RequestedName, parent.Name, usedNames);
                usedNames.Add(nested.Name);
                namesBySignature.Add(nested.Signature, nested.Name);
                structs.Add(nested);

                AssignNestedNames(nested);
            }
        }
    }

    /// <summary>
    /// Gets the names of the fields of a struct.
    /// </summary>
    /// <param name="fields">The fields.</param>
    /// <returns>
    /// The names in the same order as the <paramref name="fields"/>. Keywords are not in their raw identifier form.
    /// </returns>
    public static IReadOnlyList<string> GetFieldNames(IReadOnlyList<RustField> fields)
    {
        var names = fields.Select(x => GetFieldName(x.JsonName)).ToArray();
        var usedNames = names.ToHashSet(StringComparer.Ordinal);
        var assignedNames = new HashSet<string>(StringComparer.Ordinal);

        for (var index = 0; index < names.Length; index++)
        {
            if (assignedNames.Add(names[index]))
                continue;

            names[index] = AppendNumber(names[index].TrimEnd('_') + '_', usedNames);
            usedNames.Add(names[index]);
            assignedNames.Add(names[index]);
        }

        return names;
    }

    /// <summary>
    /// Gets the identifier that represents the specified field name in Rust code.
    /// </summary>
    /// <param name="fieldName">The name of the field.</param>
    /// <returns>The identifier.</returns>
    public static string ToIdentifier(string fieldName)
        => (Keywords.Rust.Contains(fieldName)) ? _rawIdentifierPrefix + fieldName : fieldName;

    /// <summary>
    /// Escapes text so it can be placed inside a Rust string literal.
    /// </summary>
    /// <param name="text">The text to be escaped.</param>
    /// <returns>The escaped text.</returns>
    public static string EscapeString(string text)
    {
        var stringBuilder = new StringBuilder(text.Length);

        foreach (var character in text)
        {
            _ = character switch
            {
                '"' => stringBuilder.Append("\\\""),
                '\\' => stringBuilder.Append(@"\\"),
                '\n' => stringBuilder.Append(@"\n"),
                '\r' => stringBuilder.Append(@"\r"),
                '\t' => stringBuilder.Append(@"\t"),
                _ when IsInvisible(character) => stringBuilder.Append($$"""\u{{{(int)character:x}}}"""),
                _ => stringBuilder.Append(character)
            };
        }

        return stringBuilder.ToString();
    }

    /// <summary>
    /// Gets the name of a field, without taking other fields into account.
    /// </summary>
    /// <param name="jsonName">The JSON key.</param>
    /// <returns>The name of the field.</returns>
    private static string GetFieldName(string jsonName)
    {
        // Rust normalizes identifiers.
        var name = jsonName.ToSnakeCase().Normalize();

        return (IsBlank(name)) ? "field"
            : (char.IsDigit(name[0])) ? '_' + name
            : (_nonRawKeywords.Contains(name)) ? name + '_'
            : name;
    }

    /// <summary>
    /// Gets a type name that is neither reserved nor in use.
    /// </summary>
    /// <param name="requestedName">The requested name.</param>
    /// <param name="parentName">The final name of the parent struct.</param>
    /// <param name="usedNames">The names already in use.</param>
    /// <returns>The type name.</returns>
    private static string GetUniqueTypeName(string requestedName, string parentName, HashSet<string> usedNames)
    {
        var name = (IsBlank(requestedName)) ? "Type"
            : (char.IsDigit(requestedName[0])) ? '_' + requestedName
            : requestedName.Normalize();

        if (IsAvailable(name))
            return name;

        var prefixedName = parentName + name;

        return (IsAvailable(prefixedName))
            ? prefixedName
            : AppendNumber(prefixedName, usedNames);

        bool IsAvailable(string typeName)
            => !usedNames.Contains(typeName) && !_reservedTypeNames.Contains(typeName) && !Keywords.Rust.Contains(typeName);
    }

    /// <summary>
    /// Appends the first number, starting from 2, that makes <paramref name="name"/> unique.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="usedNames">The names already in use.</param>
    /// <returns>The unique name.</returns>
    private static string AppendNumber(string name, HashSet<string> usedNames)
    {
        var number = 2;

        while (usedNames.Contains(name + number))
            number++;

        return name + number;
    }

    /// <summary>
    /// Checks if a name has no meaningful characters.
    /// </summary>
    /// <param name="name">The name to be checked.</param>
    /// <returns><see langword="true"/> if the name is empty or only has whitespace or underscores, <see langword="false"/> otherwise.</returns>
    private static bool IsBlank(string? name)
        => string.IsNullOrWhiteSpace(name) || name.All(x => x is '_');

    /// <summary>
    /// Checks if a character is a control, formatting, or line separator character. <br />
    /// Rust rejects some of them in string literals.
    /// </summary>
    /// <param name="character">The character to be checked.</param>
    /// <returns><see langword="true"/> if the character is invisible, <see langword="false"/> otherwise.</returns>
    private static bool IsInvisible(char character)
    {
        return char.GetUnicodeCategory(character)
            is UnicodeCategory.Control
            or UnicodeCategory.Format
            or UnicodeCategory.LineSeparator
            or UnicodeCategory.ParagraphSeparator;
    }
}
