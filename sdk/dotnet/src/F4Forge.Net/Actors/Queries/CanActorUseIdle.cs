using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks whether the actor can use an idle animation.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Idle">The idle animation definition.</param>
public sealed record CanActorUseIdle(Actor Actor, Idle Idle)
    : ActorOperation(Actor), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.can_use_idle";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        IdleFormId = Idle.FormId,
        IdleSession = Idle.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Idle, nameof(Idle));
    }
}
