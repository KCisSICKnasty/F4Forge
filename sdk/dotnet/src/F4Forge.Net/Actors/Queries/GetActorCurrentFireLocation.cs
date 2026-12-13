using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the current fire location in world coordinates when available.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="EquipIndex">The engine slot key, independent of the stack index.</param>
public sealed record GetActorCurrentFireLocation(Actor Actor, uint EquipIndex)
    : ActorSlotQuery<Position?>(Actor, EquipIndex)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_current_fire_location";
}
