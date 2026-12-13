namespace F4Forge.Net.Objects;

/// <summary>Game plugin metadata. An inactive file has compile index 255.</summary>
public sealed record GameFile(
    string Name,
    bool IsActive,
    bool IsLight,
    byte CompileIndex,
    ushort? LightIndex);
