using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Handles an NPC health change after health has reached zero or less. Does not subtract health.</summary>
/// <param name="Actor">The actor to update.</param>
/// <param name="Attacker">The actor responsible for the damage, or null for no source.</param>
/// <param name="Damage">A finite, nonnegative damage magnitude passed to the engine.</param>
public sealed record HandleActorHealthDamage(Actor Actor, Actor? Attacker, float Damage)
    : ActorOperation(Actor), ICommand<ActorDeathStatus>
{
    /// <inheritdoc />
    public override string MethodName => "actors.handle_health_damage";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        AttackerFormId = Attacker?.FormId,
        AttackerSession = Attacker?.Session,
        Damage
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        CombatArguments.ValidateDamage(Actor, Attacker, Damage);
    }
}
