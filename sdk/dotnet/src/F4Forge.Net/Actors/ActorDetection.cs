using F4Forge.Net.Objects;

namespace F4Forge.Net.Actors;

/// <summary>Detection data copied during one engine calculation.</summary>
/// <param name="VisualLevel">Signed visual detection level.</param>
/// <param name="SoundLevel">Signed sound detection level.</param>
/// <param name="TypeCode">Raw detection type from the engine.</param>
/// <param name="DetectedLocation">Location reported by the calculation.</param>
/// <param name="HasLineOfSight">Direct line of sight.</param>
/// <param name="HasOmnidirectionalLineOfSight">Line of sight ignoring facing.</param>
/// <param name="TargetObserved">Whether the target was observed.</param>
public sealed record ActorDetection(
    short VisualLevel,
    short SoundLevel,
    int TypeCode,
    Position DetectedLocation,
    bool HasLineOfSight,
    bool HasOmnidirectionalLineOfSight,
    bool TargetObserved);
