using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Asks the actor to detect another active actor.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Target">A different target in the actor's scope and session.</param>
/// <param name="ForceLineOfSight">Whether to force line of sight.</param>
/// <param name="Time">Finite nonnegative time in engine units.</param>
public sealed record ForceActorDetection(Actor Actor, Actor Target, bool ForceLineOfSight, float Time)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.force_detection";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        TargetFormId = Target.FormId,
        TargetSession = Target.Session,
        ForceLineOfSight,
        Time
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
        if (!float.IsFinite(Time) || Time < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Time));
        }
    }
}
