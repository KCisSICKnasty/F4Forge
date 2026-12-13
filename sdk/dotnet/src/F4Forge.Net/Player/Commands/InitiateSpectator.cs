using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Commands;

/// <summary>Calls the player's spectator handler with a loaded actor.</summary>
/// <param name="Actor">The actor to observe.</param>
public sealed record InitiateSpectator(Actor Actor) : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "player.initiate_spectator";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
