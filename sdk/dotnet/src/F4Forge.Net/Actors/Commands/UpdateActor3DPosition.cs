using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Synchronizes the NPC scene root with the reference and returns the local translation.</summary>
/// <param name="Actor">An active NPC with loaded 3D.</param>
public sealed record UpdateActor3DPosition(Actor Actor)
    : ActorOperation(Actor), ICommand<Position>
{
    /// <inheritdoc />
    public override string MethodName => "actors.update_3d_position";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
