namespace F4Forge.Net.Objects;

/// <summary>The count includes empty slots. Missing IDs are null.</summary>
public sealed record KeywordSlots(
    uint Count,
    uint? DefaultId,
    uint? KeywordId);
