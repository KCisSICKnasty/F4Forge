namespace F4Forge.Net.Objects;

/// <summary>Reads current flags and engine decisions for the base record without instance overrides.</summary>
public sealed record FormState(
    uint Flags,
    bool IsCreated,
    bool IsDeleted,
    bool IsDisabled,
    bool IsInitialized,
    bool IsKnown,
    bool IsPlayable,
    bool IsDangerous,
    bool IsObstacle,
    bool IsOnLocalMap,
    bool MustUpdate,
    bool IsIgnoredBySandbox,
    bool IsAvailable,
    bool HasCurrents,
    bool IsLodLandObject);
