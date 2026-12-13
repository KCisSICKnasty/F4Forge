using F4Forge.Net.Objects;

namespace F4Forge.Net.Actors;

/// <summary>Both outputs of a single eye vector calculation.</summary>
/// <param name="Origin">World position of the eye.</param>
/// <param name="Direction">Direction of the gaze.</param>
public readonly record struct ActorEyeVector(Position Origin, Direction Direction);
