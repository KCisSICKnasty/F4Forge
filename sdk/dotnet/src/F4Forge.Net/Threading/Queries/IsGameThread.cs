using F4Forge.Net.Operations;

namespace F4Forge.Net.Threading.Queries;

/// <summary>Checks whether the current thread is the game thread.</summary>
internal sealed record IsGameThread() : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "threading.is_game_thread";

    /// <inheritdoc />
    public object? Arguments => null;
}
