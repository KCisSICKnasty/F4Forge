using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Returns the raw byte for an engine power attack type code.</summary>
/// <param name="Actor">The actor to query.</param>
/// <param name="AttackTypeCode">The signed POWER_ATTACK_TYPE code. CommonLibF4 does not define its members.</param>
public sealed record GetActorPowerAttackPercent(Actor Actor, int AttackTypeCode)
    : ActorOperation(Actor), IQuery<byte>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_power_attack_percent";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, AttackTypeCode };
}
