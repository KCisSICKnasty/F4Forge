using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Plays the actor's item sound with the supplied flags.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Item">The base item definition.</param>
/// <param name="PickUp">The pickup sound flag.</param>
/// <param name="Use">The use sound flag.</param>
public sealed record PlayActorPickUpSound(Actor Actor, Form Item, bool PickUp, bool Use)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.play_pick_up_sound";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        ItemFormId = Item.FormId,
        ItemSession = Item.Session,
        PickUp,
        Use
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Item, nameof(Item));
    }
}
