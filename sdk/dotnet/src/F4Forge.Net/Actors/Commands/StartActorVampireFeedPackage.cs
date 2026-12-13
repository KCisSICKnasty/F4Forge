using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Starts the vampire feed package with optional furniture.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Target">The other actor in the same session.</param>
/// <param name="Furniture">Optional furniture occupied by the target.</param>
public sealed record StartActorVampireFeedPackage(
    Actor Actor,
    Actor Target,
    Reference? Furniture = null)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.start_vampire_feed_package";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        TargetFormId = Target.FormId,
        TargetSession = Target.Session,
        FurnitureFormId = Furniture?.FormId,
        FurnitureSession = Furniture?.Session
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
        if (Furniture is not null)
        {
            ProgressionArguments.RequireRelatedForm(Actor, Furniture, nameof(Furniture));
        }
        if (Furniture?.Is<Actor>() == true)
        {
            throw new ArgumentException("Expected a furniture reference.", nameof(Furniture));
        }
    }
}
