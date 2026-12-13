using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Refreshes movement decisions from the NPC animation graph and returns the observed state.</summary>
/// <param name="Actor">An active NPC with loaded 3D.</param>
public sealed record UpdateActorMotionDrivenState(Actor Actor)
    : ActorOperation(Actor), ICommand<ActorMotionState>
{
    /// <inheritdoc />
    public override string MethodName => "actors.update_motion_driven_state";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
