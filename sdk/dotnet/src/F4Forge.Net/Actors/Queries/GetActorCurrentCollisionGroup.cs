using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the engine collision group, which can come from a mount.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record GetActorCurrentCollisionGroup(Actor Actor) : ActorQuery<uint>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_current_collision_group";
}
