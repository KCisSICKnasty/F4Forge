using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks whether the actor's power attack is cooling down.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record IsActorPowerAttackCoolingDown(Actor Actor) : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.is_power_attack_cooling_down";
}
