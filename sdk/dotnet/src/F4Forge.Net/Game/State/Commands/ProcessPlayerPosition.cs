using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.State.Commands;

/// <summary>Invokes the main player positioning handler directly. This can change engine state.</summary>
/// <param name="Phase">The positioning phase to deliver.</param>
/// <param name="NoLoadScreen">Whether the transition skips the loading screen.</param>
public sealed record ProcessPlayerPosition(PlayerPositionPhase Phase, bool NoLoadScreen) : ICommand<EventNotifyControl>
{
    /// <inheritdoc />
    public string MethodName => "game.state.process_player_position";

    /// <inheritdoc />
    public object Arguments => new { Phase, NoLoadScreen };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        if (!Enum.IsDefined(Phase))
        {
            throw new ArgumentOutOfRangeException(nameof(Phase));
        }
    }
}
