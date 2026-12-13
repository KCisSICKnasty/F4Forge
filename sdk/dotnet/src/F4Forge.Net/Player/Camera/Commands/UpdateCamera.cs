using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Runs one update of the player camera.</summary>
public sealed record UpdateCamera : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.update";

    /// <inheritdoc />
    public object? Arguments => null;
}
