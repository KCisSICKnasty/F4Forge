using F4Forge.Net.Game.World.Events;
using F4Forge.Net.Game.World.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Game.World;

/// <summary>Observes world availability for a plugin without blocking the game thread.</summary>
public sealed class GameWorld
{
    private readonly PluginContext _context;

    /// <summary>Uses the plugin's channels and shutdown token.</summary>
    public GameWorld(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <summary>Reads the current state. A snapshot does not reserve access to the world.</summary>
    public WorldReadiness GetReadiness()
    {
        return _context.Messages.Query(new GetWorldReadiness());
    }

    /// <summary>Waits for the current or next world. A superseded load cancels the wait.</summary>
    /// <param name="cancellationToken">Cancels the wait before entry.</param>
    /// <returns>A task that completes after a game-thread readiness check.</returns>
    public Task WaitUntilReadyAsync(CancellationToken cancellationToken = default)
    {
        return RunWhenReadyAsync(static () => true, cancellationToken);
    }

    internal async Task<T> RunWhenReadyAsync<T>(Func<T> action, CancellationToken cancellationToken)
    {
        using var lease = _context.Lifetime.Enter();
        using var pending = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _context.Lifetime.Token);
        var token = pending.Token;
        token.ThrowIfCancellationRequested();

        // Pin the world before dispatch, including when the first call originates
        // on a background thread and a save is loaded before the queue drains.
        var worldId = GetReadiness().WorldId;
        using var unloading = _context.Subscribe<WorldUnloadingEvent>(notification =>
        {
            if (notification.WorldId == worldId)
            {
                pending.Cancel();
            }
        });

        bool IsReady()
        {
            token.ThrowIfCancellationRequested();
            var state = GetReadiness();
            if (state.WorldId != worldId)
            {
                throw new OperationCanceledException("The game world changed before execution.");
            }
            return state.IsReady;
        }

        while (true)
        {
            // Subscribe before reading so a concurrent transition cannot be missed.
            var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var subscription = _context.Subscribe<WorldReadyEvent>(notification =>
            {
                if (notification.WorldId == worldId)
                {
                    ready.TrySetResult();
                }
            });
            if (!IsReady())
            {
                await ready.Task.WaitAsync(token).ConfigureAwait(false);
            }

            var result = await _context.ThreadScheduler.RunAsync(() =>
            {
                // Fast travel can suspend the same world between notification and dispatch.
                if (!IsReady())
                {
                    return (Executed: false, Value: default(T));
                }
                return (Executed: true, Value: action());
            }, token).ConfigureAwait(false);
            if (result.Executed)
            {
                return result.Value!;
            }
        }
    }
}
