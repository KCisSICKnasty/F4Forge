using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Awards.Commands;

/// <summary>Calls the shared provider's initialization routine. True acknowledges the call.</summary>
public sealed record InitializeAwardSystem : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "game.awards.initialize";

    /// <inheritdoc />
    public object? Arguments => null;
}
