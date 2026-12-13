using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Stops the current interaction with explicit engine options.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Instance">The engine's instance flag.</param>
/// <param name="MoveActor">Whether to move the actor.</param>
/// <param name="Update3D">Whether to update actor 3D.</param>
public sealed record StopActorInteraction(Actor Actor, bool Instance, bool MoveActor, bool Update3D)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.stop_interaction";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        Instance,
        MoveActor,
        Update3D
    };
}
