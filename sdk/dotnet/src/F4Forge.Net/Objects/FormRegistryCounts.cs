namespace F4Forge.Net.Objects;

/// <summary>Independent counts of loaded records. A null registry is unavailable.</summary>
public sealed record FormRegistryCounts(
    uint? ById,
    uint? ByEditorId,
    uint Keywords,
    uint? DefaultRecords);
