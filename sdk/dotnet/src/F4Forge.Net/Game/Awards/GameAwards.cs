using F4Forge.Net.Game.Awards.Commands;
using F4Forge.Net.Game.Awards.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.Threading;

namespace F4Forge.Net.Game.Awards;

/// <summary>Accesses game awards on the game thread.</summary>
public sealed class GameAwards
{
    private readonly IMessageChannel _messages;
    private readonly GameThread _gameThread;

    /// <summary>Creates a facade scoped to the owning plugin.</summary>
    public GameAwards(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _messages = context.Messages;
        _gameThread = new GameThread(context);
    }

    /// <summary>Reads the ultimate award status reported by the active provider.</summary>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<bool> IsUltimateAwardEarnedAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new IsUltimateAwardEarned()), cancellationToken);

    /// <summary>Requests an unlock that may affect the platform account. True acknowledges the call.</summary>
    /// <param name="awardId">A nonnegative identifier supported by the current awards provider.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<bool> UnlockAwardAsync(int awardId, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new UnlockAward(awardId)), cancellationToken);

    /// <summary>Requests a reset that may affect the platform account. True acknowledges the call.</summary>
    /// <param name="awardId">A nonnegative identifier supported by the current awards provider.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<bool> ClearAwardAsync(int awardId, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new ClearAward(awardId)), cancellationToken);

    /// <summary>Calls the shared provider's initialization routine. True acknowledges the call.</summary>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<bool> InitializeAwardSystemAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new InitializeAwardSystem()), cancellationToken);

    /// <summary>Calls the shared provider's registration routine. True acknowledges the call.</summary>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<bool> RegisterAwardSystemAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new RegisterAwardSystem()), cancellationToken);

    /// <summary>Requests teardown of the shared awards provider for the whole game. True acknowledges the call.</summary>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<bool> DestroyAwardSystemAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new DestroyAwardSystem()), cancellationToken);
}
