using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Starts the cannibal package on a dead target.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Target">The other actor in the same session.</param>
public sealed record StartActorCannibalPackage(Actor Actor, Actor Target)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.start_cannibal_package";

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
            throw new ArgumentException("Expected a different target.", nameof(Target));
        }
    }
}
