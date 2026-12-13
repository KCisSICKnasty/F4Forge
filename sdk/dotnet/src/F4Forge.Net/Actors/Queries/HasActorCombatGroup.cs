using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks whether the actor currently has a combat group.</summary>
/// <param name="Actor">The acting character.</param>
public sealed record HasActorCombatGroup(Actor Actor)
    : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.has_combat_group";
}
