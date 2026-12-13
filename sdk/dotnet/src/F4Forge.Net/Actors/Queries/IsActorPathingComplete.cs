using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks whether the actor has completed pathing.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record IsActorPathingComplete(Actor Actor) : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.is_pathing_complete";
}
