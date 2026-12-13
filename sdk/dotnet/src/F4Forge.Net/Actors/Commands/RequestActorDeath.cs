using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests NPC death through the engine queue. Observe the death event for completion when enabled.</summary>
/// <param name="Actor">The actor to update.</param>
/// <param name="Attacker">The actor responsible for the damage, or null for no source.</param>
/// <param name="Damage">A finite, nonnegative damage magnitude passed to the engine.</param>
/// <param name="SendEvent">Whether to request an engine death event.</param>
/// <param name="RagdollInstant">Whether to request an immediate ragdoll.</param>
public sealed record RequestActorDeath(
    Actor Actor,
    Actor? Attacker,
    float Damage,
    bool SendEvent = true,
    bool RagdollInstant = false)
    : ActorOperation(Actor), ICommand<ActorDeathStatus>
{
    /// <inheritdoc />
    public override string MethodName => "actors.request_death";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        AttackerFormId = Attacker?.FormId,
        AttackerSession = Attacker?.Session,
        Damage,
        SendEvent,
        RagdollInstant
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        CombatArguments.ValidateDamage(Actor, Attacker, Damage);
    }
}
