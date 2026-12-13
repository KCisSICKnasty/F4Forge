using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Queries;

/// <summary>Reads the transient actor handle, or null if unavailable. This value is not a form ID.</summary>
public sealed record GetPlayerHandle : IQuery<uint?>
{
    /// <inheritdoc />
    public string MethodName => "player.get_handle";

    /// <inheritdoc />
    public object? Arguments => null;
}
