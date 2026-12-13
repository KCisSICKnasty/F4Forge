using F4Forge.Net.Game.Time.Commands;
using F4Forge.Net.Game.Time.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.Threading;

namespace F4Forge.Net.Game.Time;

/// <summary>Accesses game time on the game thread.</summary>
public sealed class GameTime
{
    private readonly IMessageChannel _messages;
    private readonly GameThread _gameThread;

    /// <summary>Creates a facade scoped to the owning plugin.</summary>
    public GameTime(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _messages = context.Messages;
        _gameThread = new GameThread(context);
    }

    /// <summary>Reads the engine AI timer.</summary>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<float> GetAiTimerAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetAiTimer()), cancellationToken);

    /// <summary>Reads the current global time multiplier.</summary>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<float> GetGlobalTimeMultiplierAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetGlobalTimeMultiplier()), cancellationToken);

    /// <summary>Reads the target global time multiplier.</summary>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<float> GetGlobalTimeMultiplierTargetAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetGlobalTimeMultiplierTarget()), cancellationToken);

    /// <summary>Requests a new global time multiplier and acknowledges the call.</summary>
    /// <param name="multiplier">Finite, nonnegative time multiplier.</param>
    /// <param name="immediate">Whether to apply the multiplier immediately.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<bool> SetGlobalTimeMultiplierAsync(float multiplier, bool immediate, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new SetGlobalTimeMultiplier(multiplier, immediate)), cancellationToken);

    /// <summary>Reads elapsed calendar time in game hours.</summary>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<float> GetHoursPassedAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetHoursPassed()), cancellationToken);

    /// <summary>Reads the calendar month with January at zero.</summary>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    public Task<uint> GetMonthAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetMonth()), cancellationToken);
}
