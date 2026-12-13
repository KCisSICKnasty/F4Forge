using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Copies the collision filter of the actor's own character controller, or null when absent.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record GetActorCollisionFilter(Actor Actor) : ActorQuery<ActorCollisionFilter?>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_collision_filter";
}
