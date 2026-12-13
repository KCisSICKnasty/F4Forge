namespace F4Forge.Net.Objects;

/// <summary>Raw engine and UI comparison results for a matching extra data type.</summary>
public sealed record ExtraComparison(
    bool Engine,
    bool ForUi);
