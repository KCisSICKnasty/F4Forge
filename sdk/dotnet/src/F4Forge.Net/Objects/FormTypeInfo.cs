namespace F4Forge.Net.Objects;

/// <summary>A game record signature and its native type and code.</summary>
public sealed record FormTypeInfo(
    byte Id,
    string Signature,
    uint Code);
