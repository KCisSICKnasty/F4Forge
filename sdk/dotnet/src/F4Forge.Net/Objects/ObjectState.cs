namespace F4Forge.Net.Objects;

/// <summary>Properties of a TESObject record.</summary>
public sealed record ObjectState(
    bool IsAutoCalc,
    bool IsBoundAnimObject,
    bool IsMarker,
    bool IsOcclusionMarker,
    bool HasBaseInstanceData);
