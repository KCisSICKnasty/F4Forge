namespace F4Forge.Net.Objects;

/// <summary>Numeric index decoded by the engine. Keep the value within the current session.</summary>
public sealed record FormNumericId(
    uint Value,
    bool IsCreated,
    bool IsDefault);
