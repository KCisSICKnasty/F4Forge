namespace F4Forge.Net.Objects;

/// <summary>Metadata for an engine default object slot.</summary>
public sealed record DefaultObjectSlot(
    string Name,
    byte TypeId,
    uint UniqueId,
    int Category);
