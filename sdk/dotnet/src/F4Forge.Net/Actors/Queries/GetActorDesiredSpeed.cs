using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the desired movement speed of the actor.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record GetActorDesiredSpeed(Actor Actor) : ActorQuery<float>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_desired_speed";
}
