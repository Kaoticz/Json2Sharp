namespace Json2SharpLib.Enums;

/// <summary>
/// Represents how Zod schemas handle text that represents a date.
/// </summary>
public enum ZodDateHandling : byte
{
    /// <summary>
    /// The text is validated, but remains a string.
    /// </summary>
    IsoDate,

    /// <summary>
    /// The text is validated and converted to <c>Date</c> if it has a time and an offset. Otherwise, it remains a string, because
    /// JavaScript would interpret it according to time zone rules that can shift the value.
    /// </summary>
    JsDate
}
