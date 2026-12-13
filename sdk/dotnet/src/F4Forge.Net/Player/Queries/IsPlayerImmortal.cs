using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Queries;

/// <summary>Reads the player's immortality flag.</summary>
public sealed record IsPlayerImmortal : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.is_immortal";

    /// <inheritdoc />
    public object? Arguments => null;
}
