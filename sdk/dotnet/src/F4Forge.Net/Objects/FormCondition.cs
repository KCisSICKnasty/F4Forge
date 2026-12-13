namespace F4Forge.Net.Objects;

/// <summary>A condition item in native list order. Comparison values resolve global variables.</summary>
public sealed record FormCondition(
    ushort Function,
    float ComparisonValue,
    byte Comparison,
    bool OrWithNext);
