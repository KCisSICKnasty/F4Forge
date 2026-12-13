using F4Forge.Net.Inventory;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests immediate unequipping through the actor's own handler.</summary>
/// <param name="Item">An exact stack read from the actor's inventory.</param>
/// <param name="PlaySounds">Whether to play item sounds.</param>
public sealed record UnequipActorObject(InventoryItemInstance Item, bool PlaySounds = false)
    : ActorItemOperation(Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.unequip_object";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        PlaySounds
    };
}
