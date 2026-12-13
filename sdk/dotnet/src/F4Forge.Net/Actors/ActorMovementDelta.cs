using F4Forge.Net.Objects;

namespace F4Forge.Net.Actors;

/// <summary>Adjusted movement inputs copied from a single engine call.</summary>
/// <param name="MoveDelta">Translation delta in game units.</param>
/// <param name="AngleDelta">Angular delta in radians.</param>
public readonly record struct ActorMovementDelta(Position MoveDelta, Position AngleDelta);
