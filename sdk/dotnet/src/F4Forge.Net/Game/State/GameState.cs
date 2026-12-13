using F4Forge.Net.Game.State.Commands;
using F4Forge.Net.Game.State.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.Threading;

namespace F4Forge.Net.Game.State;

/// <summary>Accesses game state on the game thread.</summary>
public sealed class GameState
{
    private readonly IMessageChannel _messages;
    private readonly GameThread _gameThread;

    /// <summary>Creates a facade scoped to the owning plugin.</summary>
    public GameState(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _messages = context.Messages;
        _gameThread = new GameThread(context);
    }

    /// <summary>Reports whether game data is loaded.</summary>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<bool> IsGameDataLoadedAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new IsGameDataLoaded()), cancellationToken);

    /// <summary>Reports whether game systems should update.</summary>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<bool> ShouldGameSystemsUpdateAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new ShouldGameSystemsUpdate()), cancellationToken);

    /// <summary>Invokes the main player positioning handler directly. This can change engine state.</summary>
    /// <param name="phase">The positioning phase to deliver.</param>
    /// <param name="noLoadScreen">Whether the transition skips the loading screen.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<EventNotifyControl> ProcessPlayerPositionAsync(PlayerPositionPhase phase, bool noLoadScreen,
        CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new ProcessPlayerPosition(phase, noLoadScreen)),
            cancellationToken);
}
