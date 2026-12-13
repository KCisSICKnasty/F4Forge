using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Enables or disables the player camera.</summary>
/// <param name="Enabled">Requested enabled state.</param>
public sealed record SetCameraEnabled(bool Enabled) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.set_enabled";

    /// <inheritdoc />
    public object Arguments => new { Enabled };
}
