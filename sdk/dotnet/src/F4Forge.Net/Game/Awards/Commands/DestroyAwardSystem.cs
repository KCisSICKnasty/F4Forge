using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Awards.Commands;

/// <summary>Requests teardown of the shared awards provider for the whole game. True acknowledges the call.</summary>
public sealed record DestroyAwardSystem : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "game.awards.destroy";

    /// <inheritdoc />
    public object? Arguments => null;
}
