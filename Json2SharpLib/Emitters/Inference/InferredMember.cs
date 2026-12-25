namespace Json2SharpLib.Emitters.Inference;

/// <summary>
/// Represents a member of a generated type.
/// </summary>
/// <param name="JsonName">The original JSON key.</param>
/// <param name="Type">The type of the member. It is nullable if the key can be missing.</param>
/// <param name="CanBeMissing">Whether at least one of the JSON objects does not have the key.</param>
internal sealed record InferredMember(string JsonName, InferredType Type, bool CanBeMissing);
