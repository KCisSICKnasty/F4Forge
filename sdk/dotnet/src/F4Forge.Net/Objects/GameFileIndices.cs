namespace F4Forge.Net.Objects;

/// <summary>Independent known, loaded regular and loaded light indices. Missing entries are null.</summary>
public sealed record GameFileIndices(
    byte? KnownIndex,
    byte? LoadedIndex,
    ushort? LightIndex);
