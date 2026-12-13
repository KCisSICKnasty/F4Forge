namespace F4Forge.Net.Objects;

/// <summary>Attached extra types and optional display and primitive information copied on the game thread.</summary>
public sealed record ReferenceExtraData(
    IReadOnlyList<byte> Types,
    string? DisplayName,
    int? PrimitiveType);
