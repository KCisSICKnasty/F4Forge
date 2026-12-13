using F4Forge.Net.Inventory;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Returns the engine's reload result for the equipped instance.</summary>
/// <param name="Item">An exact stack read from the actor's inventory.</param>
/// <param name="EquipIndex">The engine slot key, independent of the stack index.</param>
public sealed record ReloadActorWeapon(InventoryItemInstance Item, uint EquipIndex)
    : EquippedItemOperation(Item, EquipIndex), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.reload_weapon";
}
