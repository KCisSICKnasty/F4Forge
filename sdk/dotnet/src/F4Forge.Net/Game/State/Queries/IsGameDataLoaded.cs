using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.State.Queries;

/// <summary>Reports whether game data is loaded.</summary>
public sealed record IsGameDataLoaded : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "game.state.is_data_loaded";

    /// <inheritdoc />
    public object? Arguments => null;
}
