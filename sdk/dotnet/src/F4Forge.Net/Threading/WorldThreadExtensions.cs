using F4Forge.Net.Game.World;

namespace F4Forge.Net.Threading;

/// <summary>Schedules synchronous work that needs a loaded game world.</summary>
public static class WorldThreadExtensions
{
    /// <summary>Runs an action when the world is ready. A world change cancels pending work.</summary>
    /// <param name="thread">The plugin's game thread facade.</param>
    /// <param name="action">Synchronous engine operation.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    /// <returns>The completion of the action.</returns>
    public static Task RunWhenReadyAsync(this GameThread thread, Action action, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(action);
        return thread.RunWhenReadyAsync(() =>
        {
            action();
            return true;
        }, cancellationToken);
    }

    /// <summary>Runs a function when the world is ready. A world change cancels pending work.</summary>
    /// <typeparam name="T">Copied result type.</typeparam>
    /// <param name="thread">The plugin's game thread facade.</param>
    /// <param name="action">Synchronous engine operation.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    /// <returns>The result or failure of the function.</returns>
    public static Task<T> RunWhenReadyAsync<T>(this GameThread thread, Func<T> action,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(thread);
        ArgumentNullException.ThrowIfNull(action);
        return new GameWorld(thread.Context).RunWhenReadyAsync(action, cancellationToken);
    }
}
