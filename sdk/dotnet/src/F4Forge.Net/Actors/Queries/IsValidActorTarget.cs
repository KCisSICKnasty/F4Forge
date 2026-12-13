using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks whether the actor considers a reference a valid target.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Target">A different target in the actor's scope and session.</param>
public sealed record IsValidActorTarget(Actor Actor, Reference Target)
    : ActorOperation(Actor), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.is_valid_target";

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
