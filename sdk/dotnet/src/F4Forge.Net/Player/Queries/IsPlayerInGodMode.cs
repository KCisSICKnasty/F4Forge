using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Queries;

/// <summary>Reads the player's god mode flag.</summary>
public sealed record IsPlayerInGodMode : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.is_god_mode";

    /// <inheritdoc />
    public object? Arguments => null;
}
