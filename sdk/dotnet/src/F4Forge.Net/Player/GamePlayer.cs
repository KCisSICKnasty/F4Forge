using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Commands;
using F4Forge.Net.Player.Queries;
using F4Forge.Net.Plugins;
using F4Forge.Net.Threading;

namespace F4Forge.Net.Player;

/// <summary>Runs player operations on the game thread for one plugin.</summary>
public sealed class GamePlayer
{
    private readonly IMessageChannel _messages;
    private readonly GameThread _gameThread;

    /// <summary>Creates a facade scoped to the owning plugin.</summary>
    public GamePlayer(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _messages = context.Messages;
        _gameThread = new GameThread(context);
    }

    /// <summary>Reads the current game difficulty.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<DifficultyLevel> GetPlayerDifficultyAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetPlayerDifficulty()), cancellationToken);

    /// <summary>Reads the transient actor handle, or null if unavailable. This value is not a form ID.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<uint?> GetPlayerHandleAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetPlayerHandle()), cancellationToken);

    /// <summary>Reads the player's god mode flag.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> IsPlayerInGodModeAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new IsPlayerInGodMode()), cancellationToken);

    /// <summary>Reads the player's immortality flag.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> IsPlayerImmortalAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new IsPlayerImmortal()), cancellationToken);

    /// <summary>Calls the player's spectator handler with a loaded actor.</summary>
    /// <param name="actor">The actor to observe.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> InitiateSpectatorAsync(Actor actor, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new InitiateSpectator(actor)), cancellationToken);

    /// <summary>Queues the engine's first-person visibility request.</summary>
    /// <param name="show">Whether to show first person.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> ShowFirstPersonAsync(bool show, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new ShowFirstPerson(show)), cancellationToken);
}
