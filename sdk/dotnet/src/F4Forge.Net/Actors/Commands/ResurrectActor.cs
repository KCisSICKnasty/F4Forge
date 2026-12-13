using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests resurrection of a dead NPC and returns the observed state.</summary>
/// <param name="Actor">The actor to update.</param>
/// <param name="ResetInventory">Whether the engine should reset the inventory.</param>
/// <param name="Attach3D">Whether the engine should attach 3D.</param>
public sealed record ResurrectActor(Actor Actor, bool ResetInventory, bool Attach3D)
    : ActorOperation(Actor), ICommand<ActorLifeState>
{
    /// <inheritdoc />
    public override string MethodName => "actors.resurrect";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, ResetInventory, Attach3D };
}
