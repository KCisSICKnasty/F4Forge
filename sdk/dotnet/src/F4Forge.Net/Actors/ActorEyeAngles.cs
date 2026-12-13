namespace F4Forge.Net.Actors;

/// <summary>Eye angles in the engine's native units.</summary>
/// <param name="Heading">Eye heading.</param>
/// <param name="Looking">Vertical look angle.</param>
public readonly record struct ActorEyeAngles(float Heading, float Looking);
