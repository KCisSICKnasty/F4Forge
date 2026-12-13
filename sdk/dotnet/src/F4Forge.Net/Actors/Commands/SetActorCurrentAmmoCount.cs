using F4Forge.Net.Inventory;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Updates the loaded count for the equipped instance.</summary>
/// <param name="Item">An exact stack read from the actor's inventory.</param>
/// <param name="EquipIndex">The engine slot key, independent of the stack index.</param>
/// <param name="Count">The requested item count.</param>
public sealed record SetActorCurrentAmmoCount(InventoryItemInstance Item, uint EquipIndex, uint Count)
    : EquippedItemOperation(Item, EquipIndex), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_current_ammo_count";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        EquipIndex,
        Count
    };
}
