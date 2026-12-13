using F4Forge.Net.Inventory;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Returns the engine result for the supplied shot count.</summary>
/// <param name="Item">An exact stack read from the actor's inventory.</param>
/// <param name="EquipIndex">The engine slot key, independent of the stack index.</param>
/// <param name="ShotCount">Positive engine shot count.</param>
public sealed record UseActorAmmo(InventoryItemInstance Item, uint EquipIndex, uint ShotCount)
    : EquippedItemOperation(Item, EquipIndex), ICommand<uint>
{
    /// <inheritdoc />
    public override string MethodName => "actors.use_ammo";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        EquipIndex,
        ShotCount
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfZero(ShotCount);
    }
}
