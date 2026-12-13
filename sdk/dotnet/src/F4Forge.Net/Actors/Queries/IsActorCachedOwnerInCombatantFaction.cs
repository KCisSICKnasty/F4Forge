using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks whether the actor's cached owner belongs to a combatant faction.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record IsActorCachedOwnerInCombatantFaction(Actor Actor) : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.cached_owner_is_in_combatant_faction";
}
