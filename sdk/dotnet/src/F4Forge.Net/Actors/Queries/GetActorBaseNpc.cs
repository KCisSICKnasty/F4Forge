using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Resolves the NPC base definition of an actor in the same game session.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record GetActorBaseNpc(Actor Actor) : ActorQuery<FormSnapshot?>(Actor), IFormQuery<Npc>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_npc";
}
