using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Awards experience using the engine's direct or contextual path.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Amount">Finite amount to award.</param>
/// <param name="Direct">Whether to award experience directly.</param>
/// <param name="ActionTarget">Optional action target reference.</param>
/// <param name="KillWeapon">Optional reference associated with the kill.</param>
public sealed record RewardActorExperience(
    Actor Actor,
    float Amount,
    bool Direct,
    Reference? ActionTarget = null,
    Reference? KillWeapon = null)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.reward_experience";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        Amount,
        Direct,
        ActionTargetFormId = ActionTarget?.FormId,
        ActionTargetSession = ActionTarget?.Session,
        KillWeaponFormId = KillWeapon?.FormId,
        KillWeaponSession = KillWeapon?.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireFinite(Amount, nameof(Amount));
        ArgumentOutOfRangeException.ThrowIfNegative(Amount);
        if (ActionTarget is not null)
        {
            ProgressionArguments.RequireRelatedForm(Actor, ActionTarget, nameof(ActionTarget));
        }
        if (KillWeapon is not null)
        {
            ProgressionArguments.RequireRelatedForm(Actor, KillWeapon, nameof(KillWeapon));
        }
    }
}
