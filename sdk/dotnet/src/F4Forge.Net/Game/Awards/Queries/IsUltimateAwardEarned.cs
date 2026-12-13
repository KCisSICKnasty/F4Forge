using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Awards.Queries;

/// <summary>Reads the ultimate award status reported by the active provider.</summary>
public sealed record IsUltimateAwardEarned : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "game.awards.is_ultimate_earned";

    /// <inheritdoc />
    public object? Arguments => null;
}
