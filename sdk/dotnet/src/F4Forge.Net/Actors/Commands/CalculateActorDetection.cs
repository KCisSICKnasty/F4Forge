using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Runs the detection formula for two active actors and copies its result.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Target">A different target in the actor's scope and session.</param>
public sealed record CalculateActorDetection(Actor Actor, Actor Target)
    : ActorOperation(Actor), ICommand<ActorDetection>
{
    /// <inheritdoc />
    public override string MethodName => "actors.calculate_detection";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        TargetFormId = Target.FormId,
        TargetSession = Target.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Target, nameof(Target));
        if (Target.FormId == Actor.FormId)
        {
            throw new ArgumentException("The target must differ from the actor.", nameof(Target));
        }
    }
}
