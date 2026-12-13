using F4Forge.Net.Objects;

namespace F4Forge.Net.Actors;

/// <summary>Bone data copied before the scene can change.</summary>
/// <param name="Name">Scene object name, possibly empty.</param>
/// <param name="WorldPosition">World translation of this bone.</param>
public sealed record ActorBone(string Name, Position WorldPosition);
