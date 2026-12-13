using F4Forge.Net.Inventory;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Reparents the equipped model in its current draw state.</summary>
/// <param name="Item">An exact stack read from the actor's inventory.</param>
/// <param name="EquipIndex">The engine slot key, independent of the stack index.</param>
/// <param name="Drawn">Expected stable draw state.</param>
public sealed record ReparentActorWeapon(InventoryItemInstance Item, uint EquipIndex, bool Drawn)
    : EquippedItemOperation(Item, EquipIndex), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.reparent_weapon";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        EquipIndex,
        Drawn
    };
}
