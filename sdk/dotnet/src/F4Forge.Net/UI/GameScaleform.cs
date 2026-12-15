using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.UI.Commands;
using F4Forge.Net.UI.Queries;

namespace F4Forge.Net.UI;

/// <summary>Accesses open Scaleform movies using copied values rather than native pointers.</summary>
public sealed class GameScaleform
{
    private readonly PluginContext _context;

    /// <summary>Creates a Scaleform service for the given plugin.</summary>
    /// <param name="context">The plugin context that owns movie requests.</param>
    public GameScaleform(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <summary>Reads a movie variable on the game thread.</summary>
    /// <typeparam name="T">Copied primitive or array result.</typeparam>
    /// <param name="menu">Engine menu name.</param>
    /// <param name="path">ActionScript variable path.</param>
    /// <param name="cancellationToken">Cancels queued work.</param>
    /// <returns>The copied value.</returns>
    public Task<T> ReadAsync<T>(string menu, string path, CancellationToken cancellationToken = default) =>
        _context.ThreadScheduler.RunAsync(() =>
            _context.Messages.Query(new ReadMovieVariable<T>(menu, path)), cancellationToken);

    /// <summary>Writes a movie variable on the game thread.</summary>
    /// <param name="menu">Engine menu name.</param>
    /// <param name="path">ActionScript variable path.</param>
    /// <param name="value">Copied primitive or array.</param>
    /// <param name="cancellationToken">Cancels queued work.</param>
    /// <returns>Completes after the write.</returns>
    public Task WriteAsync(string menu, string path, object? value, CancellationToken cancellationToken = default) =>
        _context.ThreadScheduler.RunAsync(() =>
        {
            _context.Messages.Execute(new WriteMovieVariable(menu, path, value));
        }, cancellationToken);

    /// <summary>Invokes a movie function on the game thread.</summary>
    /// <typeparam name="T">Copied result type, including nullable types for void functions.</typeparam>
    /// <param name="menu">Engine menu name.</param>
    /// <param name="path">ActionScript function path.</param>
    /// <param name="arguments">Copied primitive and array arguments.</param>
    /// <param name="cancellationToken">Cancels queued work.</param>
    /// <returns>The copied return value.</returns>
    public Task<T> InvokeAsync<T>(string menu, string path, object?[] arguments,
        CancellationToken cancellationToken = default) =>
        _context.ThreadScheduler.RunAsync(() =>
            _context.Messages.Execute(new InvokeMovieFunction<T>(menu, path, arguments)), cancellationToken);

    /// <summary>Invokes a movie function while discarding its return value.</summary>
    /// <param name="menu">Engine menu name.</param>
    /// <param name="path">ActionScript function path.</param>
    /// <param name="arguments">Copied primitive and array arguments.</param>
    /// <param name="cancellationToken">Cancels queued work.</param>
    /// <returns>Completes after invocation.</returns>
    public Task InvokeAsync(string menu, string path, object?[] arguments, CancellationToken cancellationToken = default) =>
        _context.ThreadScheduler.RunAsync(() =>
        {
            _context.Messages.Execute(new InvokeMovieAction(menu, path, arguments));
        }, cancellationToken);
}
