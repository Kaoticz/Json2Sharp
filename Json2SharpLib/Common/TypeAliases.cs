using System.Collections.Frozen;
using System.Numerics;

namespace Json2SharpLib.Common;

/// <summary>
/// Contains type aliases for multiple programming languages.
/// </summary>
internal static class TypeAliases
{
    /// <summary>
    /// Maps C# CLR types to their corresponding C# aliases.
    /// </summary>
    public static FrozenDictionary<Type, string> CSharpAliasTypes { get; } = new Dictionary<Type, string>()
    {
        [typeof(string)] = "string",
        [typeof(int)] = "int",
        [typeof(long)] = "long",
        [typeof(uint)] = "uint",
        [typeof(ulong)] = "ulong",
        [typeof(float)] = "float",
        [typeof(double)] = "double",
        [typeof(decimal)] = "decimal",
        [typeof(object)] = "object",
        [typeof(bool)] = "bool",
        [typeof(DateTime)] = nameof(DateTime),
        [typeof(TimeSpan)] = nameof(TimeSpan),
        [typeof(DateTimeOffset)] = nameof(DateTimeOffset),
        [typeof(Guid)] = nameof(Guid),
        [typeof(BigInteger)] = "BigInteger",
    }.ToFrozenDictionary();

    /// <summary>
    /// Maps C# CLR types to their corresponding Python aliases.
    /// </summary>
    public static FrozenDictionary<Type, string> PythonAliasTypes { get; } = new Dictionary<Type, string>()
    {
        [typeof(string)] = "str",
        [typeof(int)] = "int",
        [typeof(long)] = "int",
        [typeof(uint)] = "int",
        [typeof(ulong)] = "int",
        [typeof(float)] = "float",
        [typeof(double)] = "float",
        [typeof(decimal)] = "float",
        [typeof(object)] = "object",
        [typeof(bool)] = "bool",
        [typeof(Guid)] = "UUID",
        [typeof(TimeSpan)] = "timedelta",
        [typeof(DateTime)] = "datetime",
        [typeof(DateTimeOffset)] = "datetime",
        [typeof(BigInteger)] = "int",
    }.ToFrozenDictionary();

    /// <summary>
    /// Maps C# CLR types to their corresponding Java aliases.
    /// </summary>
    public static FrozenDictionary<Type, string> JavaAliasTypes { get; } = new Dictionary<Type, string>()
    {
        [typeof(string)] = "String",
        [typeof(int)] = "Integer",
        [typeof(long)] = "Long",
        [typeof(uint)] = "Long",
        [typeof(ulong)] = "BigInteger",
        [typeof(float)] = "Float",
        [typeof(double)] = "Double",
        [typeof(decimal)] = "Double",
        [typeof(object)] = "Object",
        [typeof(bool)] = "Boolean",
        [typeof(Guid)] = "UUID",
        [typeof(TimeSpan)] = "Duration",
        [typeof(DateTime)] = "OffsetDateTime",
        [typeof(DateTimeOffset)] = "OffsetDateTime",
        [typeof(BigInteger)] = "BigInteger",
    }.ToFrozenDictionary();

    /// <summary>
    /// Maps C# CLR types to their corresponding Kotlin aliases.
    /// </summary>
    public static FrozenDictionary<Type, string> KotlinAliasTypes { get; } = new Dictionary<Type, string>()
    {
        [typeof(string)] = "String",
        [typeof(int)] = "Int",
        [typeof(long)] = "Long",
        [typeof(uint)] = "Long",
        [typeof(ulong)] = "BigInteger",
        [typeof(float)] = "Float",
        [typeof(double)] = "Double",
        [typeof(decimal)] = "Double",
        [typeof(object)] = "Any",
        [typeof(bool)] = "Boolean",
        [typeof(Guid)] = "UUID",
        [typeof(TimeSpan)] = "Duration",
        [typeof(DateTime)] = "OffsetDateTime",
        [typeof(DateTimeOffset)] = "OffsetDateTime",
        [typeof(BigInteger)] = "BigInteger",
    }.ToFrozenDictionary();
}