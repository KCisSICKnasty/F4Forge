using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests pickup of a live world reference.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Target">A placed inventory item in the actor's session.</param>
/// <param name="Count">The requested item count.</param>
/// <param name="PlaySounds">Whether to play item sounds.</param>
public sealed record PickUpActorObject(Actor Actor, Reference Target, int Count, bool PlaySounds = false)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.pick_up_object";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        TargetFormId = Target.FormId,
        TargetSession = Target.Session,
        Count,
        PlaySounds
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Target, nameof(Target));
        if (Target.Is<Actor>())
        {
            throw new ArgumentException("Expected a world item.", nameof(Target));
        }
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
    }
}
