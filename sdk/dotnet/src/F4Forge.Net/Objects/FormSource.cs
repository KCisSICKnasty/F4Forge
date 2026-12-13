namespace F4Forge.Net.Objects;

/// <summary>File associations of a live record. Dynamic forms may have no origin.</summary>
public sealed record FormSource(
    GameFile? Origin,
    GameFile? LastFile,
    GameFile? DescriptionOwner,
    GameFile? RevertFile,
    uint? LocalId);
