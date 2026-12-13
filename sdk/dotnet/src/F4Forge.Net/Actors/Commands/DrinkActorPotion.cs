using F4Forge.Net.Inventory;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Asks the actor to consume the exact alchemy stack.</summary>
/// <param name="Item">An exact stack read from the actor's inventory.</param>
public sealed record DrinkActorPotion(InventoryItemInstance Item)
    : ActorItemOperation(Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.drink_potion";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint
    };
}
