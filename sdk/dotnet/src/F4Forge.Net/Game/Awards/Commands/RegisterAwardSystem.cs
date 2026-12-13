using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Awards.Commands;

/// <summary>Calls the shared provider's registration routine. True acknowledges the call.</summary>
public sealed record RegisterAwardSystem : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "game.awards.register";

    /// <inheritdoc />
    public object? Arguments => null;
}
