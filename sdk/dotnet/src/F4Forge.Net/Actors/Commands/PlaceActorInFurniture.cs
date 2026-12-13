using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Places an actor at a loaded chair or bed marker.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Furniture">A placed furniture reference.</param>
/// <param name="MarkerIndex">Zero-based furniture marker index.</param>
public sealed record PlaceActorInFurniture(Actor Actor, Reference Furniture, uint MarkerIndex)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.place_in_furniture";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        FurnitureFormId = Furniture.FormId,
        FurnitureSession = Furniture.Session,
        MarkerIndex
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Furniture, nameof(Furniture));
        if (Furniture.Is<Actor>())
        {
            throw new ArgumentException("Expected a furniture reference.", nameof(Furniture));
        }
    }
}
