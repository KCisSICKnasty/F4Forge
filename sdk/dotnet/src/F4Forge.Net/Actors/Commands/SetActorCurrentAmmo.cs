using F4Forge.Net.Inventory;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Selects the ammunition definition for the equipped instance.</summary>
/// <param name="Item">An exact stack read from the actor's inventory.</param>
/// <param name="EquipIndex">The engine slot key, independent of the stack index.</param>
/// <param name="Ammo">A scoped ammunition definition.</param>
public sealed record SetActorCurrentAmmo(InventoryItemInstance Item, uint EquipIndex, Ammo Ammo)
    : EquippedItemOperation(Item, EquipIndex), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_current_ammo";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        EquipIndex,
        AmmoFormId = Ammo.FormId,
        AmmoSession = Ammo.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentNullException.ThrowIfNull(Ammo);
        if (!ReferenceEquals(Ammo.Messages, messages) || Ammo.Session != Item.Owner.Session)
        {
            throw new ArgumentException("The ammunition must share the actor's scope and session.", nameof(Ammo));
        }
    }
}
