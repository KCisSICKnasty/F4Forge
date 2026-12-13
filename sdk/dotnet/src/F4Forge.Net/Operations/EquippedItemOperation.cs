using F4Forge.Net.Inventory;
using F4Forge.Net.Messaging;

namespace F4Forge.Net.Operations;

/// <summary>Validates a stack and an independent equipment key before dispatch.</summary>
/// <param name="Item">The exact stack expected to be equipped.</param>
/// <param name="EquipIndex">Engine equipment key.</param>
public abstract record EquippedItemOperation(InventoryItemInstance Item, uint EquipIndex) : ActorItemOperation(Item)
{
    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        EquipIndex
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfEqual(EquipIndex, uint.MaxValue);
    }
}
