using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks whether the actor's cached owner is undead.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record IsActorCachedOwnerUndead(Actor Actor) : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.cached_owner_is_undead";
}
