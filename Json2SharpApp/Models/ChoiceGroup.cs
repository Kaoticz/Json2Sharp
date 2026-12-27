using System.Collections.Frozen;

namespace Json2SharpApp.Models;

/// <summary>
/// Represents a group where each token maps to a fixed value.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
internal sealed class ChoiceGroup<T> : ConfigGroup<T> where T : struct
{
    private readonly FrozenDictionary<string, T> _values;

    /// <inheritdoc />
    public override string Description { get; }

    /// <inheritdoc />
    public override IReadOnlyList<string> Tokens { get; }

    /// <summary>
    /// Creates a group where each token maps to a fixed value.
    /// </summary>
    /// <param name="name">The name of the group.</param>
    /// <param name="choices">The values and the tokens that select them. The first value is the default.</param>
    public ChoiceGroup(string name, params (T Value, string[] Tokens)[] choices) : base(name, choices[0].Value)
    {
        _values = choices
            .SelectMany(x => x.Tokens, (choice, token) => KeyValuePair.Create(token, choice.Value))
            .ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

        Tokens = [.. choices.SelectMany(x => x.Tokens)];
        Description = string.Join("; ", choices.Select((x, index) => string.Join(", ", x.Tokens) + ((index is 0) ? " (default)" : string.Empty)));
    }

    /// <inheritdoc />
    public override bool Contains(string token)
        => _values.ContainsKey(token);

    /// <inheritdoc />
    protected override T Parse(string token, ICollection<string> errors)
        => _values[token];
}
