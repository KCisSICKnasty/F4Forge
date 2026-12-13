using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Queries;

/// <summary>Reads the current game difficulty.</summary>
public sealed record GetPlayerDifficulty : IQuery<DifficultyLevel>
{
    /// <inheritdoc />
    public string MethodName => "player.get_difficulty";

    /// <inheritdoc />
    public object? Arguments => null;
}
