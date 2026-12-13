using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Resolves the actor's current combat style, if any.</summary>
/// <param name="Actor">The acting character.</param>
public sealed record GetActorCombatStyle(Actor Actor)
    : ActorQuery<FormSnapshot?>(Actor), IFormQuery<CombatStyle>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_combat_style";
}
