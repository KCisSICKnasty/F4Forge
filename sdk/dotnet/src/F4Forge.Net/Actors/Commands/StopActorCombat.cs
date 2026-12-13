using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests a combat stop and returns whether the actor is now out of combat.</summary>
/// <param name="Actor">The actor to update.</param>
public sealed record StopActorCombat(Actor Actor)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.stop_combat";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
