using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Asks the actor to leave cover and returns true when the call completes.</summary>
/// <param name="Actor">The actor to update.</param>
public sealed record ExitActorCover(Actor Actor)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.exit_cover";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
