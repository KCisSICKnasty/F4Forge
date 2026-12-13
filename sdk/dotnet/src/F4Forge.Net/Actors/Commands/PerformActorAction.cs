using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Performs an action with an optional reference target.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Action">An action definition.</param>
/// <param name="Target">Optional reference targeted by the action.</param>
public sealed record PerformActorAction(Actor Actor, ActorAction Action, Reference? Target = null)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.perform_action";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        ActionFormId = Action.FormId,
        ActionSession = Action.Session,
        TargetFormId = Target?.FormId,
        TargetSession = Target?.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Action, nameof(Action));
        if (Target is not null)
        {
            ProgressionArguments.RequireRelatedForm(Actor, Target, nameof(Target));
        }
    }
}
