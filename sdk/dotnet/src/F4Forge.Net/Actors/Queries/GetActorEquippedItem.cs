using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the equipped form and its inventory stack when uniquely identifiable.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="EquipIndex">The engine slot key, independent of the stack index.</param>
public sealed record GetActorEquippedItem(Actor Actor, uint EquipIndex)
    : ActorSlotQuery<ActorEquippedItem?>(Actor, EquipIndex)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_equipped_item";
}
