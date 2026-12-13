using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Starts the cooldown and returns whether it is active. NPCs can ignore this request.</summary>
/// <param name="Actor">The actor to update.</param>
public sealed record StartActorPowerAttackCooldown(Actor Actor)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.start_power_attack_cooldown";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
