using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Refreshes rotation on the active third-person camera.</summary>
public sealed record UpdateCameraRotation : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.update_rotation";

    /// <inheritdoc />
    public object? Arguments => null;
}
