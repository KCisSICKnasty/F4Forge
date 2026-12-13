using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests a change to the last ridden mount. Some actor types ignore the request.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Mount">A different actor in the same session, or null to clear the handle.</param>
public sealed record SetActorLastRiddenMount(Actor Actor, Actor? Mount)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_last_ridden_mount";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        MountFormId = Mount?.FormId,
        MountSession = Mount?.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (Mount is null)
        {
            return;
        }
        if (!ReferenceEquals(Mount.Messages, messages) || Mount.Session != Actor.Session)
        {
            throw new ArgumentException("The mount must share the actor's plugin scope and session.", nameof(Mount));
        }
        if (Mount.FormId == Actor.FormId)
        {
            throw new ArgumentException("An actor cannot be its own mount.", nameof(Mount));
        }
    }
}
